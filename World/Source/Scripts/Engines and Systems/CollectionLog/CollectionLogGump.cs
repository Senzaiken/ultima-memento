using System.Collections.Generic;
using System.Linq;
using Server.Collectibles;
using Server.Items;
using Server.Network;
using Server.Utilities;

namespace Server.Gumps
{
	public class CollectionLogGump : Gump
	{
		public enum ItemFilter { All, Missing, Collected }

		private const int ScanButton = 1;
		private const int FilterButton = 10;
		private const int CategoryButton = 100;
		private const int CardArt = 2620;
		private const int CategoryColumns = 4;
		private const int GridColumns = 12;
		private const int GridRows = 5;
		private const int CellSize = 72;

		private readonly CollectionLog m_Log;
		private readonly CollectionCategory m_Category;
		private readonly ItemFilter m_Filter;
		private readonly HashSet<int> m_Collected;

		public CollectionLogGump( Mobile from, CollectionLog log, int categoryID, ItemFilter filter = ItemFilter.All ) : base( 50, 50 )
		{
			m_Log = log;
			m_Category = CollectionLogCatalog.FindCategory( categoryID ) ?? CollectionLogCatalog.Categories[0];
			m_Filter = filter;
			m_Collected = CollectionLogStorage.GetCollected( from );

			var categories = CollectionLogCatalog.Categories.Where( c => c.Entries.Count > 0 ).ToList();
			int filtersY = 52 + 34 * ( ( categories.Count + CategoryColumns - 1 ) / CategoryColumns );
			int gridY = filtersY + 40;
			int footerY = gridY + GridRows * CellSize + 6;

			AddPage( 0 );
			AddBackground( 0, 0, 900, footerY + 40, CardArt );
			AddText( 18, 16, 160, "Collection Log", true );
			int total = CollectionLogCatalog.TotalCount;
			int count = categories.Sum( c => c.Entries.Count( e => m_Collected.Contains( e.ItemID ) ) );
			AddText( 180, 16, 400, string.Format( "{0} / {1} collected ({2}%)", count, total, Percent( count, total ) ), false );
			AddButton( 766, 14, 4005, 4006, ScanButton, GumpButtonType.Reply, 0 );
			AddText( 802, 16, 82, "Scan Item", false );

			for ( int i = 0; i < categories.Count; ++i )
			{
				var category = categories[i];
				int found = category.Entries.Count( e => m_Collected.Contains( e.ItemID ) );
				int x = 18 + ( i % CategoryColumns ) * 216;
				int y = 46 + ( i / CategoryColumns ) * 34;
				bool selected = category == m_Category;
				AddCard( x, y, 212, category.Name, CategoryButton + category.ID, selected, 45 );
				AddText( x + 167, y + 5, 44, Percent( found, category.Entries.Count ) + "%", selected );
			}

			AddText( 18, filtersY + 5, 260, m_Category.Name, true );
			foreach ( ItemFilter option in System.Enum.GetValues( typeof( ItemFilter ) ) )
				AddCard( 548 + (int) option * 112, filtersY, 108, option.ToString(), FilterButton + (int) option, option == filter, 0 );

			var entries = m_Category.Entries.Where( MatchesFilter ).ToList();
			var starts = MasterDetailGumpUtilities.GetShelfPageStarts( entries, GridColumns, GridRows, GetSpan );
			for ( int page = 0; page < starts.Count; ++page )
			{
				AddPage( page + 1 );
				MasterDetailGumpUtilities.AddShelfGrid( entries, starts, page, 18, gridY, GridColumns, GridRows, CellSize, CellSize, GetSpan, DrawCell );
				if ( entries.Count == 0 )
					AddText( 24, gridY + 8, 500, "No items match this filter.", false );
				AddText( 18, footerY, 200, entries.Count + ( entries.Count == 1 ? " item" : " items" ), false );
				if ( starts.Count > 1 )
				{
					if ( page > 0 )
						AddButton( 708, footerY, 4014, 4015, 0, GumpButtonType.Page, page );
					AddText( 752, footerY, 88, string.Format( "{0} / {1}", page + 1, starts.Count ), false );
					if ( page + 1 < starts.Count )
						AddButton( 848, footerY, 4005, 4006, 0, GumpButtonType.Page, page + 2 );
				}
			}
		}

		private static int Percent( int count, int total )
		{
			return total == 0 ? 0 : 100 * count / total;
		}

		private bool MatchesFilter( CollectionEntry entry )
		{
			return m_Filter == ItemFilter.All || m_Collected.Contains( entry.ItemID ) == ( m_Filter == ItemFilter.Collected );
		}

		private void AddText( int x, int y, int width, string text, bool selected )
		{
			TextDefinition.AddHtmlText( this, x, y, width, 22, text, selected ? HtmlColors.WHITE : HtmlColors.LIGHT_GREEN );
		}

		private void AddCard( int x, int y, int width, string name, int button, bool selected, int rightInset )
		{
			GumpUtilities.AddClickableCard( this, x, y, width, 30, CardArt, button, selected );
			AddImage( x + 6, y + 8, selected ? 2448 : 2447 );
			AddText( x + 24, y + 5, width - 24 - rightInset, name, selected );
		}

		private static GridSpan GetSpan( CollectionEntry entry )
		{
			var bounds = CollectionLogCatalog.GetCompositeBounds( entry );
			return MasterDetailGumpUtilities.GetSpan( bounds.Width, bounds.Height, CellSize, CellSize, 8 );
		}

		private void DrawCell( CollectionEntry entry, int x, int y, int width, int height )
		{
			bool found = m_Collected.Contains( entry.ItemID );
			AddBackground( x, y, width - 4, height - 4, CardArt );
			string tooltip = entry.Name + ( found ? " (collected)" : " (missing)" );
			AddTooltip( tooltip );
			DrawComposite( entry, x, y, width - 4, height - 4, found ? entry.Hue : 0x3E9, tooltip );
		}

		private void DrawComposite( CollectionEntry entry, int cellX, int cellY, int w, int h, int hue, string tooltip )
		{
			var composite = CollectionLogCatalog.GetCompositeBounds( entry );

			int cellCenterX = cellX + w / 2;
			int cellCenterY = cellY + h / 2;
			int compositeCenterX = composite.X + composite.Width / 2;
			int compositeCenterY = composite.Y + composite.Height / 2;

			int offsetX = cellCenterX - compositeCenterX;
			int offsetY = cellCenterY - compositeCenterY;

			foreach ( var tile in entry.RenderTiles() )
			{
				int sdx = CollectionLogCatalog.ScreenDX( tile.DX, tile.DY );
				int sdy = CollectionLogCatalog.ScreenDY( tile.DX, tile.DY );

				AddItem( offsetX + sdx, offsetY + sdy, tile.ItemID, hue );
				AddTooltip( tooltip );
			}
		}

		public override void OnResponse( NetState sender, RelayInfo info )
		{
			if ( sender == null || sender.Mobile == null || info == null || m_Log == null || m_Log.Deleted )
				return;

			var from = sender.Mobile;
			int id = info.ButtonID;
			if ( id == ScanButton )
				m_Log.BeginScanTarget( from, m_Category.ID, m_Filter );
			else if ( id >= CategoryButton && CollectionLogCatalog.FindCategory( id - CategoryButton ) != null )
				from.SendGump( new CollectionLogGump( from, m_Log, id - CategoryButton, m_Filter ) );
			else if ( id >= FilterButton && id <= FilterButton + (int) ItemFilter.Collected )
				from.SendGump( new CollectionLogGump( from, m_Log, m_Category.ID, (ItemFilter)( id - FilterButton ) ) );
		}
	}
}
