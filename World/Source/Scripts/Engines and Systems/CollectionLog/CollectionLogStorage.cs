using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Server.Accounting;

namespace Server.Collectibles
{
	public static class CollectionLogStorage
	{
		private const string TagName = "CollectionLog";
		internal const string DateFormat = "yyyy-MM-dd";

		public static Dictionary<int, DateTime?> GetRecords( Account account )
		{
			var records = new Dictionary<int, DateTime?>();
			string raw = account == null ? null : account.GetTag( TagName );
			if ( string.IsNullOrEmpty( raw ) )
				return records;

			foreach ( string piece in raw.Split( ',' ) )
			{
				string[] fields = piece.Split( '|' );
				int id;
				if ( !int.TryParse( fields[0], out id ) )
					continue;

				int canonical = CollectionLogCatalog.Resolve( id );
				if ( canonical >= 0 )
					id = canonical;

				DateTime date;
				DateTime? previous;
				bool known = records.TryGetValue( id, out previous );
				if ( fields.Length == 2 && DateTime.TryParseExact( fields[1], DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date ) )
				{
					if ( !previous.HasValue || date < previous.Value )
						records[id] = date;
				}
				else if ( !known )
					records[id] = null; // Legacy credit without a recorded date.
			}

			return records;
		}

		public static HashSet<int> GetCollected( Account account )
		{
			return new HashSet<int>( GetRecords( account ).Keys );
		}

		public static HashSet<int> GetCollected( Mobile mob )
		{
			return GetCollected( mob == null ? null : mob.Account as Account );
		}

		public static bool MarkCollected( Account account, int itemID )
		{
			int canonical = CollectionLogCatalog.Resolve( itemID );
			var records = GetRecords( account );
			if ( account == null || canonical < 0 || records.ContainsKey( canonical ) )
				return false;

			SaveFind( account, records, canonical );
			return true;
		}

		public static bool MarkCollected( Mobile mob, int itemID )
		{
			return MarkCollected( mob == null ? null : mob.Account as Account, itemID );
		}

		public static bool IsCollected( Account account, int itemID )
		{
			return GetRecords( account ).ContainsKey( CollectionLogCatalog.Resolve( itemID ) );
		}

		internal static void SaveFind( Account account, Dictionary<int, DateTime?> records, int canonical )
		{
			records.Add( canonical, DateTime.UtcNow.Date );
			account.SetTag( TagName, string.Join( ",", records.Select( record =>
				record.Key.ToString( CultureInfo.InvariantCulture ) + ( record.Value.HasValue
					? "|" + record.Value.Value.ToString( DateFormat, CultureInfo.InvariantCulture ) : "" ) ).ToArray() ) );
		}
	}
}
