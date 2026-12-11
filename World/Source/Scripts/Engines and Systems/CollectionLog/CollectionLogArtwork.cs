using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Server.Collectibles
{
	public static class CollectionLogArtwork
	{
		public static readonly int Frame;
		public static readonly int MissingFrame;
		private static readonly Dictionary<int, int> MissingStatics = new Dictionary<int, int>();

		static CollectionLogArtwork()
		{
			var doc = new XmlDocument();
			doc.Load( Path.Combine( Core.BaseDirectory, "Data/System/CFG/CollectionLogArtwork.xml" ) );
			var frame = (XmlElement)doc.SelectSingleNode( "/collectionArtwork/frame" );
			Frame = ReadID( frame, "original" );
			MissingFrame = ReadID( frame, "missing" );

			var destinations = new HashSet<int>();
			foreach ( XmlElement sprite in doc.SelectNodes( "/collectionArtwork/static" ) )
			{
				int original = ReadID( sprite, "original" );
				int missing = ReadID( sprite, "missing" );
				if ( MissingStatics.ContainsKey( original ) || !destinations.Add( missing ) )
					throw new InvalidDataException( "Duplicate Collection Log artwork assignment: " + sprite.OuterXml );
				MissingStatics.Add( original, missing );
			}
		}

		private static int ReadID( XmlElement element, string attribute )
		{
			if ( element == null || !element.HasAttribute( attribute ) )
				throw new InvalidDataException( "Missing Collection Log artwork setting: " + attribute );
			return Convert.ToUInt16( element.GetAttribute( attribute ), 16 );
		}

		public static bool TryGetMissingArt( int original, out int missing )
		{
			return MissingStatics.TryGetValue( original, out missing );
		}
	}
}
