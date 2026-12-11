using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Server;
using Server.Engines.Plants;
using Server.Items;

namespace Server.Collectibles
{
	public enum SizeBucket { Small, Medium, Large }

	public class TileComponent
	{
		public int ItemID { get; private set; }
		public int PixelX { get; private set; }
		public int PixelY { get; private set; }

		public TileComponent( int itemID, int dx, int dy )
		{
			ItemID = itemID;
			PixelX = dx;
			PixelY = dy;
		}
	}

	public class CollectionEntry
	{
		public int ItemID { get; private set; }
		public string Name { get; private set; }
		public int Hue { get; private set; }
		internal Type[] InstallationTypes { get; set; }
		internal Predicate<Item> AcceptsItem { get; set; }
		public int[] Aliases { get; private set; }
		public Rectangle2D PreviewBounds { get; private set; }
		public TileComponent[] DisplayTiles { get; private set; }

		public CollectionEntry( int itemID, string name ) : this( itemID, name, 0, null, null ) { }

		public CollectionEntry( int itemID, string name, int[] aliases ) : this( itemID, name, 0, aliases, null ) { }

		public CollectionEntry( int itemID, string name, int[] aliases, TileComponent[] displayTiles ) : this( itemID, name, 0, aliases, displayTiles ) { }

		public CollectionEntry( int itemID, string name, int hue, int[] aliases, TileComponent[] displayTiles )
		{
			ItemID = itemID;
			Name = name;
			Hue = hue;
			Aliases = aliases ?? new int[0];
			DisplayTiles = displayTiles ?? new[] { new TileComponent( itemID, 0, 0 ) };
			PreviewBounds = CollectionLogCatalog.GetCompositeBounds( this );
		}

		public bool Matches( int scannedID )
		{
			if ( scannedID == ItemID )
				return true;

			for ( int i = 0; i < Aliases.Length; i++ )
			{
				if ( Aliases[i] == scannedID )
					return true;
			}

			return false;
		}

	}

	public class CollectionCategory
	{
		public int ID { get; private set; }
		public string Name { get; private set; }
		public ReadOnlyCollection<CollectionEntry> Entries { get; private set; }

		public CollectionCategory( int id, string name, List<CollectionEntry> entries )
		{
			ID = id;
			Name = name;
			Entries = entries.AsReadOnly();
		}
	}

	public static class CollectionLogCatalog
	{

		private static int[] A( params int[] ids ) { return ids; }
		private static TileComponent T( int itemID, int dx, int dy ) { return new TileComponent( itemID, dx, dy ); }
		private static TileComponent[] D( params TileComponent[] tiles ) { return tiles; }

		public static readonly ReadOnlyCollection<CollectionCategory> Categories = new List<CollectionCategory>
		{
			new CollectionCategory( 1, "Wall Art", new List<CollectionEntry>
			{
				new CollectionEntry( 0x0EAA, "Tapestry I",   A( 0x0EAB ), D( T( 0x0EAA, 0, 0 ), T( 0x0EAB, 22, 22 ) ) ),
				new CollectionEntry( 0x0EAC, "Tapestry II",  A( 0x0EAD, 0x0EAE, 0x0EAF ), D( T( 0x0EAC, 0, 0 ), T( 0x0EAD, 22, 22 ) ) ),
				new CollectionEntry( 0x0FD6, "Tapestry III", A( 0x0FD5, 0x0FD7, 0x0FD8 ), D( T( 0x0FD5, 0, 0 ), T( 0x0FD6, 44, 17 ) ) ),
				new CollectionEntry( 0x0FDA, "Tapestry IV",  A( 0x0FD9, 0x0FDB, 0x0FDC ), D( T( 0x0FD9, 0, 0 ), T( 0x0FDA, 22, 27 ) ) )
				{
					InstallationTypes = new[] {
						typeof( LightFlowerTapestryEastDeed ), typeof( LightFlowerTapestryEastAddon ),
						typeof( LightFlowerTapestrySouthDeed ), typeof( LightFlowerTapestrySouthAddon )
					}
				},
				new CollectionEntry( 0x0FDE, "Tapestry V",   A( 0x0FDD, 0x0FDF, 0x0FE0 ), D( T( 0x0FDD, 0, 0 ), T( 0x0FDE, 22, 25 ) ) )
				{
					InstallationTypes = new[] {
						typeof( DarkFlowerTapestryEastDeed ), typeof( DarkFlowerTapestryEastAddon ),
						typeof( DarkFlowerTapestrySouthDeed ), typeof( DarkFlowerTapestrySouthAddon )
					}
				},
				new CollectionEntry( 0x0FE2, "Tapestry VI",  A( 0x0FE1, 0x0FE3, 0x0FE4 ), D( T( 0x0FE1, 0, 0 ), T( 0x0FE2, 22, 21 ) ) ),
				new CollectionEntry( 0x0EA0, "Large Painting", A( 0x03E8 ) ),

				new CollectionEntry( 0x0E9F, "Woman Portrait", A( 0x0EC8, 0x0EE7, 0x0EC9, 0x0DDF, 0x03E9, 0x0E5A ) ),

				new CollectionEntry( 0x0EA2, "Man Portrait", A( 0x0EA1, 0x0EA3, 0x0EA4 ) ),

				new CollectionEntry( 0x0EA6, "Lady Portrait", A( 0x0EA5, 0x0EA7, 0x0EA8, 0x03EA, 0x03EB, 0x03EC, 0x03ED, 0x0DE0, 0x0E11, 0x0E54, 0x0E55 ) ),
				new CollectionEntry( 0x2A5D, "Disturbing Portrait",    A( 0x2A5E, 0x2A5F, 0x2A60, 0x2A61, 0x2A62, 0x2A63, 0x2A64 ) )
				{
					InstallationTypes = new[] {
						typeof( AwesomeDisturbingPortraitDeed ), typeof( AwesomeDisturbingPortraitAddon ),
						typeof( DisturbingPortraitDeed ), typeof( DisturbingPortraitAddon )
					}
				},
				new CollectionEntry( 0x2A65, "Unsettling Portrait",    A( 0x2A66, 0x2A67, 0x2A68 ) )
				{
					InstallationTypes = new[] {
						typeof( UnsettlingPortraitDeed ), typeof( UnsettlingPortraitAddon )
					}
				},
				new CollectionEntry( 0x2A69, "Creepy Portrait",        A( 0x2A6A, 0x2A6B, 0x2A6C, 0x2A6D, 0x2A6E, 0x2A6F, 0x2A70 ) )
				{
					InstallationTypes = new[] {
						typeof( CreepyPortraitDeed ), typeof( CreepyPortraitAddon )
					}
				},
				new CollectionEntry( 0x03E7, "Ruined Painting", A( 0x0C2C ) ),
				new CollectionEntry( 0x1709, "Virtue Tapestry (Chalice)", A( 0x170A ) ),
				new CollectionEntry( 0x172F, "Virtue Tapestry (Scales) 1", A( 0x1730 ) ),
				new CollectionEntry( 0x175B, "Virtue Tapestry (Hand)", A( 0x175C ) ),
				new CollectionEntry( 0x1770, "Virtue Tapestry (Scales) 2", A( 0x1795 ) ),
				new CollectionEntry( 0x1791, "Virtue Tapestry (Heart)", A( 0x1792 ) ),
				new CollectionEntry( 0x1793, "Virtue Tapestry (Crook)", A( 0x1794 ) ),
				new CollectionEntry( 0x17B7, "Virtue Tapestry (Eye)", A( 0x17B8 ) ),
				new CollectionEntry( 0x17B9, "Virtue Tapestry (Sword)", A( 0x17BA ) ),
				new CollectionEntry( 0x234E, "Tapestry of Sosaria", A( 0x234F ) ),
				new CollectionEntry( 0x240D, "Relic Painting 2", A( 0x240E ) ),
				new CollectionEntry( 0x240F, "Relic Painting 3", A( 0x2410 ) ),
				new CollectionEntry( 0x2411, "Relic Painting 4", A( 0x2412 ) ),
				new CollectionEntry( 0x2413, "Relic Painting 5", A( 0x2414 ) ),
				new CollectionEntry( 0x2415, "Relic Painting 6", A( 0x2416 ) ),
				new CollectionEntry( 0x2417, "Relic Painting 7", A( 0x2418 ) ),
				new CollectionEntry( 0x2886, "Wall Painting", A( 0x2887 ) ),
				new CollectionEntry( 0x2A99, "Framed Portrait" ),
				new CollectionEntry( 0x2D6F, "Tapestry 1", A( 0x2D70 ) ),
				new CollectionEntry( 0x2D71, "Tapestry 2", A( 0x2D72 ) ),
				new CollectionEntry( 0x2FF2, "Colorful Tapestry 1", A( 0x2FF3 ) ),
				new CollectionEntry( 0x3308, "Relic Painting 8", A( 0x3E0C ) ),
				new CollectionEntry( 0x3309, "Relic Painting 9", A( 0x3E0D ) ),
				new CollectionEntry( 0x330A, "Relic Painting 10", A( 0x3E0E ) ),
				new CollectionEntry( 0x330B, "Relic Painting 11", A( 0x3E0F ) ),
				new CollectionEntry( 0x330C, "Relic Painting 12", A( 0x3E10 ) ),
				new CollectionEntry( 0x330D, "Relic Painting 13", A( 0x3E11 ) ),
				new CollectionEntry( 0x330E, "Relic Painting 14", A( 0x3E12 ) ),
				new CollectionEntry( 0x330F, "Relic Painting 15", A( 0x3E13 ) ),
				new CollectionEntry( 0x3310, "Relic Painting 16", A( 0x3E14 ) ),
				new CollectionEntry( 0x3311, "Relic Painting 17", A( 0x3E15 ) ),
				new CollectionEntry( 0x3312, "Relic Painting 18", A( 0x3E16 ) ),
				new CollectionEntry( 0x3313, "Relic Painting 19", A( 0x3E17 ) ),
				new CollectionEntry( 0x3314, "Relic Painting 20", A( 0x3E18 ) ),
				new CollectionEntry( 0x3315, "Relic Painting 21", A( 0x3E19 ) ),
				new CollectionEntry( 0x3316, "Relic Painting 22", A( 0x3E1A ) ),
				new CollectionEntry( 0x3317, "Relic Painting 23", A( 0x3E1B ) ),
				new CollectionEntry( 0x3318, "Relic Painting 24", A( 0x3E1C ) ),
				new CollectionEntry( 0x3319, "Relic Painting 25", A( 0x3E1D ) ),
				new CollectionEntry( 0x331A, "Relic Painting 26", A( 0x3E1E ) ),
				new CollectionEntry( 0x331B, "Relic Painting 27", A( 0x3E1F ) ),
				new CollectionEntry( 0x331C, "Relic Painting 28", A( 0x3E22 ) ),
				new CollectionEntry( 0x331D, "Relic Painting 29", A( 0x3E23 ) ),
				new CollectionEntry( 0x331E, "Relic Painting 30", A( 0x3E24 ) ),
				new CollectionEntry( 0x331F, "Relic Painting 31", A( 0x3E25 ) ),
				new CollectionEntry( 0x3320, "Relic Painting 32", A( 0x3E26 ) ),
				new CollectionEntry( 0x3321, "Relic Painting 33", A( 0x3DEC ) ),
				new CollectionEntry( 0x3322, "Relic Painting 34", A( 0x3DED ) ),
				new CollectionEntry( 0x3323, "Relic Painting 35", A( 0x3DEE ) ),
				new CollectionEntry( 0x3324, "Relic Painting 36", A( 0x3DEF ) ),
				new CollectionEntry( 0x3325, "Relic Painting 37", A( 0x3DF0 ) ),
				new CollectionEntry( 0x3326, "Relic Painting 38", A( 0x3DF1 ) ),
				new CollectionEntry( 0x3327, "Relic Painting 39", A( 0x3DF2 ) ),
				new CollectionEntry( 0x3328, "Relic Painting 40", A( 0x3DF3 ) ),
				new CollectionEntry( 0x3329, "Relic Painting 41", A( 0x3DF4 ) ),
				new CollectionEntry( 0x332A, "Relic Painting 42", A( 0x3DF5 ) ),
				new CollectionEntry( 0x332B, "Relic Painting 43", A( 0x3DF6 ) ),
				new CollectionEntry( 0x332C, "Relic Painting 44", A( 0x3DF7 ) ),
				new CollectionEntry( 0x332D, "Relic Painting 45", A( 0x3DF8 ) ),
				new CollectionEntry( 0x332E, "Relic Painting 46", A( 0x3DF9 ) ),
				new CollectionEntry( 0x332F, "Relic Painting 47", A( 0x3DFA ) ),
				new CollectionEntry( 0x3E20, "Relic Painting 48", A( 0x3E21 ) ),
				new CollectionEntry( 0x3F1D, "Small Painting" ),
				new CollectionEntry( 0x403D, "Framed Painting", A( 0x403E ) ),
				new CollectionEntry( 0x42B6, "Wax Painting" ),
				new CollectionEntry( 0x42C4, "Colorful Tapestry 2" ),
				new CollectionEntry( 0x42C9, "Odyssey Banner", A( 0x42CA ) ),
				new CollectionEntry( 0x42CB, "Banner 1", A( 0x42CC ) ),
				new CollectionEntry( 0x42CD, "Banner 2", A( 0x42CE ) ),
				new CollectionEntry( 0x4699, "Ruined Tapestry", A( 0x469A ) ),
				new CollectionEntry( 0x49A0, "Tapestry 3", A( 0x49B4 ) ),
				new CollectionEntry( 0x49A1, "Tapestry 4", A( 0x49B9 ) ),
				new CollectionEntry( 0x49A2, "Tapestry 5", A( 0x49BF ) ),
				new CollectionEntry( 0x49A3, "Tapestry 6", A( 0x49C0 ) ),
				new CollectionEntry( 0x49A7, "Tapestry 7", A( 0x49BA ) ),
				new CollectionEntry( 0x49A8, "Tapestry 8", A( 0x49B5 ) ),
				new CollectionEntry( 0x49B2, "Tapestry 9", A( 0x49BE ) ),
				new CollectionEntry( 0x49B3, "Valor Tapestry", A( 0x49BB ) ),
				new CollectionEntry( 0x52FE, "Mangar Poster", A( 0x52FF ) ),
				new CollectionEntry( 0x532B, "Ornate Painting 1", A( 0x532C ) ),
				new CollectionEntry( 0x532D, "Ornate Painting 2", A( 0x532E ) ),
				new CollectionEntry( 0x532F, "Ornate Painting 3", A( 0x5330 ) ),
				new CollectionEntry( 0x5331, "Ornate Painting 4", A( 0x5332 ) ),
				new CollectionEntry( 0x5333, "Ornate Painting 5", A( 0x5334 ) ),
				new CollectionEntry( 0x5335, "Ornate Painting 6", A( 0x5336 ) ),
				new CollectionEntry( 0x5337, "Ornate Painting 7", A( 0x5338 ) ),
				new CollectionEntry( 0x5339, "Ornate Painting 8", A( 0x533A ) ),
				new CollectionEntry( 0x533B, "Ornate Painting 9", A( 0x533C ) ),
				new CollectionEntry( 0x533D, "Ornate Painting 10", A( 0x533E ) ),
				new CollectionEntry( 0x533F, "Ornate Painting 11", A( 0x5340 ) ),
				new CollectionEntry( 0x5341, "Ornate Painting 12", A( 0x5342 ) ),
				new CollectionEntry( 0x5343, "Ornate Painting 13", A( 0x5344 ) ),
				new CollectionEntry( 0x5345, "Ornate Painting 14", A( 0x5346 ) ),
				new CollectionEntry( 0x5347, "Ornate Painting 15", A( 0x5348 ) ),
				new CollectionEntry( 0x5349, "Ornate Painting 16", A( 0x534A ) ),
				new CollectionEntry( 0x5377, "Relic Painting 49", A( 0x5378 ) ),
				new CollectionEntry( 0x5379, "Relic Painting 50", A( 0x537A ) ),
				new CollectionEntry( 0x537B, "Relic Painting 51", A( 0x537C ) ),
				new CollectionEntry( 0x537D, "Relic Painting 52", A( 0x537E ) ),
				new CollectionEntry( 0x537F, "Relic Painting 53", A( 0x5380 ) ),
				new CollectionEntry( 0x5381, "Relic Painting 54", A( 0x5382 ) ),
				new CollectionEntry( 0x5383, "Relic Painting 55", A( 0x5384 ) ),
				new CollectionEntry( 0x5385, "Relic Painting 56", A( 0x5386 ) ),
				new CollectionEntry( 0x5387, "Relic Painting 57", A( 0x5388 ) ),
				new CollectionEntry( 0x5389, "Relic Painting 58", A( 0x538A ) ),
				new CollectionEntry( 0x538B, "Relic Painting 59", A( 0x538C ) ),
				new CollectionEntry( 0x538D, "Relic Painting 60", A( 0x538E ) ),
				new CollectionEntry( 0x538F, "Relic Painting 61", A( 0x5390 ) ),
			} ),

			new CollectionCategory( 3, "Statues", new List<CollectionEntry>
			{
				new CollectionEntry( 0x1224, "Statue of a Woman",       A( 0x139A ) ),
				new CollectionEntry( 0x1227, "Statue of a Man",         A( 0x139C ) ),

				new CollectionEntry( 0x1226, "Statue of an Angel", A( 0x139B, 0x207C ) ),
				new CollectionEntry( 0x1228, "Statue of a Pegasus",     A( 0x139D ) ),
				new CollectionEntry( 0x1225, "Statue of a Figure (SE)" ),
				new CollectionEntry( 0x12CA, "Bust of a Man",           A( 0x12CB ) ),
				new CollectionEntry( 0x42BB, "Statue of a Gargoyle" ),
				new CollectionEntry( 0x42BC, "Bust of a Demon" ),
				new CollectionEntry( 0x42C0, "Statue of a Demon (sm)",  A( 0x42C1 ) ),
				new CollectionEntry( 0x42C2, "Statue of an Odd Creature" ),
				new CollectionEntry( 0x42C5, "Statue of a Demon (lg)" ),

				new CollectionEntry( 0x40BC, "Statue of a Medusa", A( 0x3F3D ) ),
				new CollectionEntry( 0x48A8, "Statue of a Dragon Head", A( 0x48A9 ) ),
				new CollectionEntry( 0x4578, "Statue of a Seahorse",    A( 0x4579 ) ),
				new CollectionEntry( 0x457A, "Statue of a Mermaid",     A( 0x457B ) ),
				new CollectionEntry( 0x457C, "Statue of a Gryphon",     A( 0x457D ) ),
				new CollectionEntry( 0x3F19, "Statue of a God",         A( 0x3F1A ) ),
				new CollectionEntry( 0x3F1B, "Statue of a Knight",      A( 0x3F1C ) ),
				new CollectionEntry( 0x4688, "Statue of a Cat",         A( 0x4689 ) ),

				new CollectionEntry( 0x3142, "Statue of a Reclining Lion", A( 0x3141, 0x3143, 0x3144 ) ),

				new CollectionEntry( 0x3182, "Statue of a Seated Lion", A( 0x314B ) ),
				new CollectionEntry( 0x31C1, "Statue of a Rearing Pegasus", A( 0x31C2 ) ),
				new CollectionEntry( 0x31C7, "Statue of a Knight with Shield",  A( 0x31C8 ) ),
				new CollectionEntry( 0x31CB, "Statue of an Explorer",     A( 0x31CC ) ),
				new CollectionEntry( 0x31CD, "Statue of a Wizard",        A( 0x31CE ) ),
				new CollectionEntry( 0x31CF, "Statue of a Spearman",      A( 0x31D0 ) ),
				new CollectionEntry( 0x31D1, "Statue of a Priest",        A( 0x31D2 ) ),
				new CollectionEntry( 0x31D3, "Statue of a King",          A( 0x31D4 ) ),
				new CollectionEntry( 0x31FC, "Bronze Statue of a God",     A( 0x31FD ) ),
				new CollectionEntry( 0x31FE, "Statue of a Guard",         A( 0x31FF ) ),
				new CollectionEntry( 0x320B, "Statue of an Elf I",        A( 0x3219 ) ),
				new CollectionEntry( 0x320C, "Statue of an Elf II",       A( 0x3212 ) ),
				new CollectionEntry( 0x321F, "Statue of an Elf III",      A( 0x3225 ) ),
				new CollectionEntry( 0x322B, "Statue of an Elf IV",       A( 0x3235 ) ),
				new CollectionEntry( 0x1947, "Statue of Budah",           A( 0x1948 ) ),
				new CollectionEntry( 0x2419, "Small Sculpture" ),
				new CollectionEntry( 0x241A, "Small Tower Sculpture" ),
				new CollectionEntry( 0x241B, "Tall Sculpture" ),
				new CollectionEntry( 0x2848, "Player Sculpture",          A( 0x2849 ) ),
			} ),

			new CollectionCategory( 4, "Wall Trophies", new List<CollectionEntry>
			{
				new CollectionEntry( 0x156C, "Decorative Shield I",    A( 0x156D ) ),
				new CollectionEntry( 0x156E, "Decorative Shield II",   A( 0x156F ) ),
				new CollectionEntry( 0x1570, "Decorative Shield III",  A( 0x1571 ) ),
				new CollectionEntry( 0x1572, "Decorative Shield IV",   A( 0x1573 ) ),
				new CollectionEntry( 0x1574, "Decorative Shield V",    A( 0x1575 ) ),
				new CollectionEntry( 0x1576, "Decorative Shield VI",   A( 0x1577 ) ),
				new CollectionEntry( 0x1578, "Decorative Shield VII",  A( 0x1579 ) ),
				new CollectionEntry( 0x157A, "Decorative Shield VIII", A( 0x157B ) ),
				new CollectionEntry( 0x157C, "Decorative Shield IX",   A( 0x157D ) ),
				new CollectionEntry( 0x157E, "Decorative Shield X",    A( 0x157F ) ),
				new CollectionEntry( 0x1580, "Decorative Shield XI",   A( 0x1581 ) ),
				new CollectionEntry( 0x1582, "Shield with Swords I",   A( 0x1583, 0x1634, 0x1635 ) ),
				new CollectionEntry( 0x1584, "Shield with Swords II",  A( 0x1585, 0x1636, 0x1637 ) ),

				new CollectionEntry( 0x155C, "Wall Bow",      A( 0x155D, 0x155E, 0x155F ) ),
				new CollectionEntry( 0x1560, "Wall Axe",      A( 0x1561, 0x1562, 0x1563 ) ),
				new CollectionEntry( 0x1564, "Wall Sword",    A( 0x1565, 0x1566, 0x1567 ), D( T( 0x1564, 0, 0 ), T( 0x1565, 22, 11 ) ) ),
				new CollectionEntry( 0x1568, "Wall Double Axe", A( 0x1569, 0x156A, 0x156B ), D( T( 0x1568, 0, 0 ), T( 0x1569, 22, 7 ) ) ),

				new CollectionEntry( 0x2A71, "Mounted Pixie (Green)",  A( 0x2A72 ) )
				{
					InstallationTypes = new[] {
						typeof( MountedPixieGreenDeed ), typeof( MountedPixieGreenAddon )
					}
				},
				new CollectionEntry( 0x2A73, "Mounted Pixie (Orange)", A( 0x2A74 ) )
				{
					InstallationTypes = new[] {
						typeof( MountedPixieOrangeDeed ), typeof( MountedPixieOrangeAddon )
					}
				},
				new CollectionEntry( 0x2A75, "Mounted Pixie (Blue)",   A( 0x2A76 ) )
				{
					InstallationTypes = new[] {
						typeof( MountedPixieBlueDeed ), typeof( MountedPixieBlueAddon )
					}
				},
				new CollectionEntry( 0x2A77, "Mounted Pixie (Lime)",   A( 0x2A78 ) )
				{
					InstallationTypes = new[] {
						typeof( MountedPixieLimeDeed ), typeof( MountedPixieLimeAddon )
					}
				},
				new CollectionEntry( 0x2A79, "Mounted Pixie (White)",  A( 0x2A7A ) )
				{
					InstallationTypes = new[] {
						typeof( MountedPixieWhiteDeed ), typeof( MountedPixieWhiteAddon )
					}
				},
				new CollectionEntry( 0x2A7B, "Haunted Mirror",         A( 0x2A7D ) )
				{
					InstallationTypes = new[] {
						typeof( HaunterMirrorDeed ), typeof( HaunterMirrorAddon )
					}
				},
			} ),

			new CollectionCategory( 6, "Decorations", new List<CollectionEntry>
			{
				new CollectionEntry( 0x3F21, "Broken Armoire",        A( 0x0C12, 0x0C13 ), D( T( 0x0C12, 0, 0 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BrokenArmoireDeed ), typeof( BrokenArmoireAddon )
					}
				},
				new CollectionEntry( 0x3F1E, "Broken Bed",            A( 0x1894, 0x1895, 0x1896, 0x1897, 0x1898, 0x1899, 0x189A, 0x189B ), D( T( 0x1895, 0, 0 ), T( 0x1894, -22, 36 ), T( 0x1897, 22, 41 ), T( 0x1896, -2, 77 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BrokenBedDeed ), typeof( BrokenBedAddon )
					}
				},
				new CollectionEntry( 0x3F22, "Broken Bookcase",       A( 0x0C14, 0x0C15 ), D( T( 0x0C14, 0, 0 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BrokenBookcaseDeed ), typeof( BrokenBookcaseAddon )
					}
				},
				new CollectionEntry( 0x3F23, "Broken Chest of Drawers", A( 0x0C24, 0x0C25 ), D( T( 0x0C24, 0, 0 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BrokenChestOfDrawersDeed ), typeof( BrokenChestOfDrawersAddon )
					}
				},
				new CollectionEntry( 0x3F26, "Broken Covered Chair",  A( 0x0C17, 0x0C18 ), D( T( 0x0C17, 0, 0 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BrokenCoveredChairDeed ), typeof( BrokenCoveredChairAddon )
					}
				},
				new CollectionEntry( 0x3F20, "Broken Vanity",         A( 0x0C20, 0x0C21, 0x0C22, 0x0C23 ), D( T( 0x0C21, 0, 0 ), T( 0x0C20, -22, 0 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BrokenVanityDeed ), typeof( BrokenVanityAddon )
					}
				},
				new CollectionEntry( 0x3F24, "Broken Fallen / Standing Chair", A( 0x0C1B, 0x0C1C, 0x0C1D, 0x0C1E ), D( T( 0x0C1B, 0, 0 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BrokenFallenChairDeed ), typeof( BrokenFallenChairAddon ),
						typeof( StandingBrokenChairDeed ), typeof( StandingBrokenChairAddon )
					}
				},
				new CollectionEntry( 0x0C19, "Broken Chair (sitting)",       A( 0x0C1A ) ),
				new CollectionEntry( 0x295C, "Futon",               A( 0x295D, 0x295E, 0x295F ) ),
				new CollectionEntry( 0x2A58, "Bone Throne",            A( 0x2A59 ) )
				{
					InstallationTypes = new[] {
						typeof( BoneThroneDeed ), typeof( BoneThroneAddon )
					}
				},
				new CollectionEntry( 0x2A9B, "Sacrificial Altar",      A( 0x2A9A, 0x2A9C, 0x2A9D ), D( T( 0x2A9B, 0, 0 ), T( 0x2A9A, 23, 32 ) ) )
				{
					InstallationTypes = new[] {
						typeof( SacrificialAltarDeed ), typeof( SacrificialAltarAddon )
					}
				},

				new CollectionEntry( 0x0E2E, "Crystal Ball" ),
				new CollectionEntry( 0x1F19, "Magical Crystal" ),
				new CollectionEntry( 0x1EB6, "Empty Tool Kit",       A( 0x1EB7 ) ),
				new CollectionEntry( 0x1BFC, "Crossbow Bolts" ),

				new CollectionEntry( 0x1F18, "Evil Idol Skull" ),
				new CollectionEntry( 0x2204, "Skull Pole" ),
				new CollectionEntry( 0x1D94, "Wall of Blood",       A( 0x1D95 ) ),
				new CollectionEntry( 0x224E, "Demon Skull",         A( 0x224F, 0x2250, 0x2251 ) ),
				new CollectionEntry( 0x0E21, "Tattered Ancient Mummy Wrapping" ),
				new CollectionEntry( 0x10D7, "Web",                 A( 0x10D8, 0x10DD ) ),

				new CollectionEntry( 0x0913, "Dirt Patch" ),
				new CollectionEntry( 0x3486, "Pier",                A( 0x348B, 0x03AE ) ),
				new CollectionEntry( 0x1778, "Small Rock" ),
				new CollectionEntry( 0x1363, "Stone" ),
				new CollectionEntry( 0x1367, "Stones" ),
				new CollectionEntry( 0x136D, "Stone Pile" ),

				new CollectionEntry( 0x6548, "Shrine of Skulls" ),
				new CollectionEntry( 0x1858, "Skull with Candle", A( 0x1853, 0x1854, 0x1855, 0x1856, 0x1857, 0x1859, 0x185A ) ),
				new CollectionEntry( 0x052D, "Gothic Candelabra", A( 0x052E, 0x1CC0, 0x1CC1, 0x1CC2, 0x1CC3, 0x1CC4, 0x1CC5 ) ),
				new CollectionEntry( 0x0C10, "Broken Chair (fallen)", A( 0x0C11 ) ),
				new CollectionEntry( 0x0428, "Gruesome Standard", A( 0x0429 ) ),
				new CollectionEntry( 0x0A27, "Table Candelabra", A( 0x0B1D, 0x0B1E, 0x0B1F ) ),
				new CollectionEntry( 0x0A29, "Standing Candelabra", A( 0x0B26, 0x0B27, 0x0B28 ) ),
				new CollectionEntry( 0x0A18, "Winter Beacon", A( 0x0A15, 0x0A16, 0x0A17 ) ) { AcceptsItem = item => item is Artifact_ArcticBeacon },
				new CollectionEntry( 0x0B24, "Gothic Lamp Post", A( 0x0B25 ) ),
				new CollectionEntry( 0x0C16, "Damaged Books" ),
				new CollectionEntry( 0x0C1F, "Broken Clock" ),
				new CollectionEntry( 0x0E1A, "Checkers", A( 0x0FA4 ) ),
				new CollectionEntry( 0x040A, "Horse Barding" ),
				new CollectionEntry( 0x0077, "Stone Column" ),
				new CollectionEntry( 0x0196, "Sandstone Column", A( 0x0194, 0x0195 ) ),
				new CollectionEntry( 0x0224, "Skull of Baron Almric", A( 0x0225 ) ) { AcceptsItem = item => item is SkullOfBaronAlmric },
				new CollectionEntry( 0x0897, "Salvaged Anchor", A( 0x0898, 0x14F7, 0x14F9 ) ),
			} ),

			new CollectionCategory( 8, "Containers & Vessels", new List<CollectionEntry>
			{
				new CollectionEntry( 0x0FAE, "Closed Barrel" ),
				new CollectionEntry( 0x1EB5, "Unfinished Barrel" ),
				new CollectionEntry( 0x0E77, "Water Barrel",  A( 0x154D ) ),
				new CollectionEntry( 0x14E0, "Bucket",        A( 0x2004 ) ),
				new CollectionEntry( 0x0E83, "Water Tub",     A( 0x0E7B ) ),
				new CollectionEntry( 0x1519, "Huge Water Tub", A( 0x1534 ) ),

				new CollectionEntry( 0x3420, "Boxed Evil Decor (bone table shown)", A( 0x3425 ), D( T( 0x2A5C, 0, 0 ) ) )
				{
					InstallationTypes = new[] {
						typeof( BoneTableDeed ), typeof( BoneTableAddon ),
						typeof( BoneCouchDeed ), typeof( BoneCouchAddon ),
						typeof( BedOfNailsDeed ), typeof( BedOfNailsAddon ),
						typeof( ESpikeColumnDeed ), typeof( ESpikeColumnAddon ),
						typeof( ESpikePostEastDeed ), typeof( ESpikePostEastAddon ),
						typeof( ESpikePostSouthDeed ), typeof( ESpikePostSouthAddon ),
						typeof( EObsidianPillarDeed ), typeof( EObsidianPillarAddon ),
						typeof( EObsidianRockDeed ), typeof( EObsidianRockAddon ),
						typeof( EShadowAltarDeed ), typeof( EShadowAltarAddon ),
						typeof( EShadowBannerDeed ), typeof( EShadowBannerAddon ),
						typeof( EShadowFirePitDeed ), typeof( EShadowFirePitAddon ),
						typeof( EShadowFirePitCrossDeed ), typeof( EShadowFirePitCrossAddon ),
						typeof( EShadowPillarDeed ), typeof( EShadowPillarAddon )
					}
				},
				new CollectionEntry( 0x0B47, "Artifact Large Vase" ),
				new CollectionEntry( 0x0B48, "Artifact Vase" ),
				new CollectionEntry( 0x1003, "Spittoon" ),

				new CollectionEntry( 0x1005, "Empty Jar (group)", A( 0x0E44, 0x0E45, 0x0E46, 0x0E47 ) ),
				new CollectionEntry( 0x1006, "Full Jar (group)",  A( 0x0E4A, 0x0E4B ) ),
				new CollectionEntry( 0x1007, "Half-Empty Jar (group)", A( 0x0E4C, 0x0E4D, 0x0E4E, 0x0E4F ) ),

				new CollectionEntry( 0x657B, "Candle in a Bottle", A( 0x657C, 0x657D ) ),
				new CollectionEntry( 0x657E, "Fireflies", A( 0x657F, 0x6580, 0x6581, 0x6582 ) ),
				new CollectionEntry( 0x6583, "Bottled Flowers I" ),
				new CollectionEntry( 0x6584, "Bottled Flowers II" ),
				new CollectionEntry( 0x6585, "Bottled Flowers III" ),
				new CollectionEntry( 0x6586, "Bottled Flowers IV" ),
				new CollectionEntry( 0x6587, "Skull in a Jar" ),
				new CollectionEntry( 0x0B46, "Vase" ),
				new CollectionEntry( 0x0B45, "Large Vase" ),
				new CollectionEntry( 0x44EF, "Stone Planter" ),
				new CollectionEntry( 0x2828, "Crystalline Flask" ),
				new CollectionEntry( 0x099B, "Bottle of Liquor", A( 0x099C, 0x099D, 0x099E ) ),
				new CollectionEntry( 0x09B3, "Gold Goblet", A( 0x09BF ) ),
				new CollectionEntry( 0x0E23, "Bloody Water" ) { AcceptsItem = item => !( item is BloodyPentagramDeed ) },
				new CollectionEntry( 0x0E25, "Amber Bottle", A( 0x0EFD ) ),
				new CollectionEntry( 0x0E26, "Green Square Bottle", A( 0x0EFE ) ),
				new CollectionEntry( 0x0E28, "Violet Round Bottle", A( 0x0F00 ) ),
				new CollectionEntry( 0x0E29, "Teal Bottle", A( 0x0F01 ) ),
				new CollectionEntry( 0x0E2A, "Violet Flask", A( 0x0F02 ) ),
				new CollectionEntry( 0x0E2B, "Tall Green Bottle", A( 0x0F03, 0x318E ) ),
				new CollectionEntry( 0x0E2C, "Small Glass Bottle", A( 0x0F04, 0x4515 ) ),
			} ),

			new CollectionCategory( 9, "Pagan Reagents", new List<CollectionEntry>
			{
				new CollectionEntry( 0x0F79, "Blackmoor" ),
				new CollectionEntry( 0x0F7C, "Bloodspawn" ),
				new CollectionEntry( 0x0F7F, "Brimstone" ),
				new CollectionEntry( 0x4077, "Dragon's Blood I" ),
				new CollectionEntry( 0x0F82, "Dragon's Blood II" ),
				new CollectionEntry( 0x0F87, "Eye of Newt" ),
				new CollectionEntry( 0x18E1, "Garlic",        A( 0x18E2 ) ),
				new CollectionEntry( 0x18E3, "Garlic Bulb",   A( 0x18E4 ) ),
				new CollectionEntry( 0x18E9, "Ginseng",       A( 0x18EA ) ),
				new CollectionEntry( 0x18EB, "Ginseng Root",  A( 0x18EC ) ),
				new CollectionEntry( 0x18DF, "Mandrake",      A( 0x18E0 ) ),
				new CollectionEntry( 0x18DD, "Mandrake Root", A( 0x18DE ) ),
				new CollectionEntry( 0x18E5, "Nightshade",    A( 0x18E6, 0x18E7 ) ),
				new CollectionEntry( 0x0F89, "Obsidian" ),
				new CollectionEntry( 0x0F8B, "Pumice" ),
				new CollectionEntry( 0x0F91, "Wyrm's Heart" ),
			} ),

			new CollectionCategory( 10, "Flowers & Plants", GetFlowers() ),

			new CollectionCategory( 11, "Cards", new List<CollectionEntry>
			{
				new CollectionEntry( 0x12A5, "Fan of Tarot Cards", A( 0x12A6 ) ),
				new CollectionEntry( 0x12A7, "Spread of Tarot Cards", A( 0x12A8 ) ),
				new CollectionEntry( 0x12A9, "Hand of Tarot Cards", A( 0x12AA ) ),
				new CollectionEntry( 0x12AB, "Deck of Tarot",       A( 0x12AC ) ),

				new CollectionEntry( 0x0E15, "Playing Cards I", A( 0x0E19 ) ),
				new CollectionEntry( 0x0E16, "Playing Cards II", A( 0x0E18 ) ),
				new CollectionEntry( 0x0E17, "Single Playing Card" ),
				new CollectionEntry( 0x0FA2, "Playing Cards Deck",  A( 0x0FA3 ) ),
			} ),
		}.AsReadOnly();

		private static List<CollectionEntry> GetFlowers()
		{
			var flowers = new List<CollectionEntry>
			{
				new CollectionEntry( 0x18D9, "Wild Flower",     A( 0x18DA ) ),
				new CollectionEntry( 0x234B, "Rose of Trinsic", A( 0x234C, 0x234D ) ),
			};
			foreach ( PlantType type in Enum.GetValues( typeof( PlantType ) ) )
			{
				if ( type == PlantType.HopsSouth )
					continue;

				var info = PlantTypeInfo.GetInfo( type );
				if ( type == PlantType.HopsEast )
				{
					flowers.Add( new CollectionEntry( info.ItemID, "Hops", A( PlantTypeInfo.GetInfo( PlantType.HopsSouth ).ItemID ) ) );
					continue;
				}
				string name = System.Text.RegularExpressions.Regex.Replace( type.ToString(), "([a-z])([A-Z])", "$1 $2" );
				flowers.Add( new CollectionEntry( info.ItemID, name ) );
			}
			return flowers;
		}

		public static void Initialize()
		{
			// Prepare catalog artwork during shard startup, before the first player opens the log.
			TotalCount = Categories.Sum( category => category.Entries.Count );
		}

		internal static int ResolveInstallation( Item item )
		{
			int id;
			return InstallationIDs.TryGetValue( item.GetType(), out id ) ? id : -1;
		}

		public static int Resolve( Item item )
		{
			int installation = ResolveInstallation( item );
			if ( installation >= 0 )
				return installation;

			CollectionEntry entry;
			if ( !Graphics.TryGetValue( item.ItemID, out entry ) || ( entry.AcceptsItem != null && !entry.AcceptsItem( item ) ) )
				return -1;
			return entry.ItemID;
		}

		private static readonly Dictionary<int, CollectionEntry> Graphics = new Dictionary<int, CollectionEntry>();
		private static readonly Dictionary<Type, int> InstallationIDs = new Dictionary<Type, int>();

		static CollectionLogCatalog()
		{
			var categoryIDs = new HashSet<int>();
			foreach ( var category in Categories )
			{
				if ( category.ID <= 0 || !categoryIDs.Add( category.ID ) )
					throw new InvalidOperationException( "Invalid or duplicate Collection Log category ID for " + category.Name );

				foreach ( var entry in category.Entries )
				{
					RegisterGraphic( entry.ItemID, entry );
					foreach ( int alternate in entry.Aliases )
						RegisterGraphic( alternate, entry );
					if ( entry.InstallationTypes != null )
					{
						foreach ( Type type in entry.InstallationTypes )
						{
							if ( InstallationIDs.ContainsKey( type ) )
								throw new InvalidOperationException( "Duplicate Collection Log installation " + type.Name + " on " + entry.Name );
							InstallationIDs.Add( type, entry.ItemID );
						}
					}
				}
			}
		}

		private static void RegisterGraphic( int graphic, CollectionEntry entry )
		{
			CollectionEntry existing;
			if ( Graphics.TryGetValue( graphic, out existing ) )
				throw new InvalidOperationException( string.Format( "Collection Log graphic 0x{0:X4} occurs on {1} and {2}.", graphic, existing.Name, entry.Name ) );
			Graphics.Add( graphic, entry );
		}

		public static int Resolve( int scannedID )
		{
			CollectionEntry entry;
			return Graphics.TryGetValue( scannedID, out entry ) ? entry.ItemID : -1;
		}

		public static bool ContainsItemID( int itemID )
		{
			return Resolve( itemID ) >= 0;
		}

		public static IEnumerable<int> AllCanonicalIDs()
		{
			return Categories.SelectMany( c => c.Entries ).Select( e => e.ItemID );
		}

		public static int TotalCount { get; private set; }

		public static CollectionCategory FindCategory( int id )
		{
			return Categories.FirstOrDefault( c => c.ID == id );
		}

		// --- composite bounds + bucket classification ---

		// Multipart previews use top-left pixel positions relative to the first sprite.
		// For each world tile, project (22 * (x-y), 22 * (x+y)), then subtract
		// half its art.mul sprite width and its full height to align the ground anchors.
		// Returns the bounding box (in art-space coords) needed to draw all tiles centered around (0,0).
		public static Rectangle2D GetCompositeBounds( CollectionEntry entry )
		{
			int? minX = null, minY = null, maxX = null, maxY = null;

			foreach ( var tile in entry.DisplayTiles )
			{
				if ( tile.ItemID <= 0 || tile.ItemID >= ItemBounds.Table.Length )
					continue;

				var b = ItemBounds.Table[tile.ItemID];
				int sdx = tile.PixelX;
				int sdy = tile.PixelY;

				int tMinX = b.X + sdx;
				int tMinY = b.Y + sdy;
				int tMaxX = tMinX + b.Width;
				int tMaxY = tMinY + b.Height;

				if ( minX == null || tMinX < minX ) minX = tMinX;
				if ( minY == null || tMinY < minY ) minY = tMinY;
				if ( maxX == null || tMaxX > maxX ) maxX = tMaxX;
				if ( maxY == null || tMaxY > maxY ) maxY = tMaxY;
			}

			if ( minX == null )
				return new Rectangle2D( 0, 0, 44, 44 );

			return new Rectangle2D( minX.Value, minY.Value, maxX.Value - minX.Value, maxY.Value - minY.Value );
		}

		// Size buckets use the longest dimension of the assembled artwork.
		public const int SMALL_MAX = 50;
		public const int MEDIUM_MAX = 100;

		public static SizeBucket ClassifyBucket( CollectionEntry entry )
		{
			var b = entry.PreviewBounds;
			int max = Math.Max( b.Width, b.Height );

			if ( max <= SMALL_MAX )  return SizeBucket.Small;
			if ( max <= MEDIUM_MAX ) return SizeBucket.Medium;
			return SizeBucket.Large;
		}

		public static IEnumerable<CollectionEntry> EntriesInBucket( CollectionCategory cat, SizeBucket bucket )
		{
			return cat.Entries.Where( e => ClassifyBucket( e ) == bucket );
		}
	}
}
