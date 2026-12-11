using System;
using System.Collections.Generic;
using Server.Commands;
using Server.Engines.PartySystem;
using Server.Multis;
using Server.Mobiles;
using Server.Accounting;
using Server.Collectibles;
using Server.Gumps;
using Server.Targeting;

namespace Server.Items
{
	public class CollectionLog : Item
	{
		public override string DefaultName { get { return "Collection Log"; } }

		[Constructable]
		public CollectionLog() : base( 0x2253 )
		{
			Weight = 1.0;
			LootType = LootType.Blessed;
			Hue = 0x47E;
		}

		public CollectionLog( Serial serial ) : base( serial )
		{
		}

		public override void OnDoubleClick( Mobile from )
		{
			if ( from == null )
				return;

			if ( !IsChildOf( from.Backpack ) && Parent != from )
			{
				from.SendMessage( "The Collection Log must be in your backpack to open." );
				return;
			}

			var account = from.Account as Account;
			if ( account == null )
			{
				from.SendMessage( "Your account could not be located." );
				return;
			}

			from.CloseGump( typeof( CollectionLogGump ) );
			from.SendGump( new CollectionLogGump( from, this, CollectionLogCatalog.Categories[0].ID ) );
		}

		public static void Initialize()
		{
			CommandSystem.Register( "Scan", AccessLevel.Player, OnScanCommand );
		}

		[Usage( "Scan" )]
		[Description( "Scan an item or the contents of a container, consuming one item for each new Collection Log find." )]
		private static void OnScanCommand( CommandEventArgs e )
		{
			BeginScanTarget( e.Mobile, e.Mobile.FindGump( typeof( CollectionLogGump ) ) as CollectionLogGump );
		}

		internal static void BeginScanTarget( Mobile from, CollectionLogGump gump )
		{
			from.SendMessage( "Select an item, container, or house decoration. Each new find permanently consumes the item or its whole installation." );
			from.Target = new ScanTarget( gump );
		}

		private class ScanTarget : Target
		{
			private readonly CollectionLogGump m_Gump;

			public ScanTarget( CollectionLogGump gump ) : base( 2, false, TargetFlags.None )
			{
				m_Gump = gump;
			}

			protected override void OnTarget( Mobile from, object targeted )
			{
				from.SendMessage( RecordFind( from, targeted as Item ) );
				if ( m_Gump != null )
					m_Gump.RefreshAfterScan( from );
			}
		}

		internal static string RecordFind( Mobile from, Item item )
		{
			if ( item == null || item.Deleted || !from.Alive || from.Map != item.Map ||
				!from.InRange( item.GetWorldLocation(), 2 ) || !from.InLOS( item ) || !from.CanSee( item ) )
				return "You cannot scan that target.";

			var account = from.Account as Account;
			if ( account == null )
				return "Your account could not be located.";

			var records = CollectionLogStorage.GetRecords( account );
			if ( item.Parent == null )
			{
				var part = item as AddonComponent;
				var storagePart = item as AddonContainerComponent;
				if ( part != null || storagePart != null || item is BaseAddon || item is BaseAddonContainer )
				{
					Item root = part != null ? (Item)part.Addon : storagePart != null ? storagePart.Addon : item;
					return RecordInstallation( from, account, records, item, root );
				}

				if ( !( item is Container ) )
				{
					var house = BaseHouse.FindHouseAt( item );
					if ( !CanScanHouse( from, house ) || item.IsSecure )
						return "You cannot scan that target.";
					if ( house.LockDowns != null && house.LockDowns.Contains( item ) )
						return RecordLockedDecoration( from, account, records, item, house );
					if ( !item.Movable || !item.IsAccessibleTo( from ) )
						return "You cannot scan that target.";
					return RecordItem( from, account, records, item );
				}
			}
			if ( !CanScanTarget( from, item ) )
				return "You cannot scan that target.";

			var container = item as Container;
			if ( container == null )
				return RecordItem( from, account, records, item );

			int before = records.Count;
			ScanContents( from, account, records, container );
			int count = records.Count - before;
			return string.Format( "Recorded {0} new {1} from this container.", count, count == 1 ? "find" : "finds" );
		}

		private static string RecordInstallation( Mobile from, Account account, Dictionary<int, DateTime?> records, Item target, Item root )
		{
			int id = root == null ? -1 : CollectionLogCatalog.ResolveInstallation( root );
			if ( id < 0 || root.Deleted || root.Parent != null )
				return "That installation is not tracked by the Collection Log.";

			var house = BaseHouse.FindHouseAt( root );
			if ( !CanScanHouse( from, house ) || BaseHouse.FindHouseAt( target ) != house ||
				house.Addons == null || !house.Addons.Contains( root ) || !root.IsAccessibleTo( from ) || root.IsSecure )
				return "You cannot scan that installation.";
			if ( records.ContainsKey( id ) )
				return "You have already collected that graphic.";
			if ( root.Items.Count > 0 )
				return "Empty the installation before scanning it.";

			root.Delete();
			if ( !root.Deleted )
				return "That installation could not be consumed.";
			house.Addons.Remove( root );
			CollectionLogStorage.SaveFind( account, records, id );
			return "Installation consumed and recorded in your Collection Log.";
		}

		private static string RecordLockedDecoration( Mobile from, Account account, Dictionary<int, DateTime?> records, Item item, BaseHouse house )
		{
			int id = CollectionLogCatalog.Resolve( item );
			if ( id < 0 )
				return "That item's graphic is not tracked by the Collection Log.";
			if ( records.ContainsKey( id ) )
				return "You have already collected that graphic.";
			if ( item.Items.Count > 0 )
				return "Empty the decoration before scanning it.";

			if ( item.Stackable && item.Amount > 1 )
			{
				item.Consume( 1 );
				CollectionLogStorage.SaveFind( account, records, id );
				return "Item consumed and recorded in your Collection Log.";
			}

			house.Release( from, item );
			string result = RecordItem( from, account, records, item );
			if ( !item.Deleted && !item.IsLockedDown )
				house.LockDown( from, item );
			return result;
		}

		private static bool CanScanHouse( Mobile from, BaseHouse house )
		{
			return house != null && house.IsActive && ( house.Owner == from || house.CheckAccount( from, house.Owner ) ||
				( house.CoOwners != null && house.CoOwners.Contains( from ) ) );
		}

		private static bool CanScanTarget( Mobile from, Item item )
		{
			if ( !item.IsAccessibleTo( from ) )
				return false;

			Item root = item;
			for ( Item part = item; part != null; part = part.Parent as Item )
			{
				root = part;
				var container = part as Container;
				if ( container != null && !CanScanContainer( from, container ) )
					return false;
			}

			if ( root.Parent is Mobile )
			{
				var pet = root.Parent as BaseCreature;
				if ( pet != null && pet.Controlled && pet.ControlMaster == from && root == pet.Backpack )
					return pet.CheckNonlocalLift( from, item );
				if ( root.Parent != from )
					return false;
				var bank = root as BankBox;
				return root == from.Backpack || ( bank != null && bank.Owner == from && bank.Opened ) ||
					( root == item && !( root is Container ) && root.Layer >= Layer.FirstValid && root.Layer <= Layer.LastUserValid );
			}

			if ( !( root is Container ) )
				return false;

			BaseHouse house = BaseHouse.FindHouseAt( root );
			if ( house != null && !CanScanHouse( from, house ) )
				return false;

			return true;
		}

		private static bool CanScanContainer( Mobile from, Container container )
		{
			var corpse = container as Corpse;
			if ( corpse != null )
				return ( !from.Blessed || corpse.Owner == from ) && corpse.CanLoot( from, corpse );

			var treasure = container as TreasureMapChest;
			if ( treasure != null && treasure.Owner != null && treasure.Owner != from )
			{
				Party party = Party.Get( treasure.Owner );
				if ( party == null || !party.Contains( from ) )
					return false;
			}

			var trapped = container as TrapableContainer;
			var strongBox = container as StrongBox;
			return ( trapped == null || !trapped.IsActive || !trapped.TrapOnOpen ) &&
				( strongBox == null || strongBox.Owner == from ) && ( container is DecayedCorpse || container.CheckContentDisplay( from ) ) &&
				container.CheckItemUse( from );
		}

		private static void ScanContents( Mobile from, Account account, Dictionary<int, DateTime?> records, Container container )
		{
			// Consuming a find changes the container's item list.
			foreach ( Item child in container.Items.ToArray() )
			{
				if ( child.Deleted || child.Parent != container || !from.CanSee( child ) || !child.IsAccessibleTo( from ) )
					continue;

				var nested = child as Container;
				if ( nested == null )
					RecordItem( from, account, records, child );
				else if ( CanScanContainer( from, nested ) )
					ScanContents( from, account, records, nested );
			}
		}

		private static string RecordItem( Mobile from, Account account, Dictionary<int, DateTime?> records, Item item )
		{
			int canonical = CollectionLogCatalog.Resolve( item );
			if ( canonical < 0 )
				return "That item's graphic is not tracked by the Collection Log.";
			if ( records.ContainsKey( canonical ) )
				return "You have already collected that graphic.";
			if ( item.Items.Count > 0 || !item.VerifyMove( from ) || !item.CheckLift( from ) || item.IsLockedDown || item.IsSecure )
				return "You cannot take that item.";

			if ( !from.OnDragLift( item ) || !item.OnDragLift( from ) || item.Deleted )
				return "You cannot take that item.";

			var corpse = item.RootParent as Corpse;
			if ( corpse != null && item.Stackable && item.Amount > 1 )
			{
				// Keep the remaining stack assigned to its original looter.
				if ( !corpse.Looters.Contains( from ) )
					corpse.Looters.Add( from );
				if ( from != corpse.Owner )
					from.RevealingAction();
			}
			else
				item.OnItemLifted( from, item );

			if ( item.Stackable && item.Amount > 1 )
				item.Consume( 1 );
			else
			{
				item.Delete();
				if ( !item.Deleted )
					return "That item could not be consumed.";
			}

			CollectionLogStorage.SaveFind( account, records, canonical );
			return "Item consumed and recorded in your Collection Log.";
		}

		public override void Serialize( GenericWriter writer )
		{
			base.Serialize( writer );
			writer.Write( (int) 0 );
		}

		public override void Deserialize( GenericReader reader )
		{
			base.Deserialize( reader );
			int version = reader.ReadInt();
		}
	}
}
