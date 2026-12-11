using System;
using System.IO;
using System.Xml;

namespace Server.Collectibles
{
	public static class CollectionLogArtwork
	{
		public static readonly int Frame;
		public static readonly int MissingFrame;

		static CollectionLogArtwork()
		{
			var doc = new XmlDocument();
			doc.Load( Path.Combine( Core.BaseDirectory, "Data/System/CFG/CollectionLogArtwork.xml" ) );
			var frame = (XmlElement)doc.SelectSingleNode( "/collectionArtwork/frame" );
			Frame = ReadID( frame, "original" );
			MissingFrame = ReadID( frame, "missing" );
		}

		private static int ReadID( XmlElement element, string attribute )
		{
			if ( element == null || !element.HasAttribute( attribute ) )
				throw new InvalidDataException( "Missing Collection Log artwork setting: " + attribute );
			return Convert.ToUInt16( element.GetAttribute( attribute ), 16 );
		}
	}
}
