using System;
using System.Data;
using System.Data.SQLite;

namespace dnevnik.Utils
{
	public static class DataReaderExtensions
	{
		public static int GetInt32(this IDataRecord reader, string columnName)
		{
			var ordinal = reader.GetOrdinal(columnName);
			if (reader.IsDBNull(ordinal))
				return 0;
			
			// SQLite returns Int64 for INTEGER columns, so we need to handle the conversion
			var value = reader.GetValue(ordinal);
			if (value is long longValue)
				return (int)longValue;
			if (value is int intValue)
				return intValue;
			
			return Convert.ToInt32(value);
		}

		public static long GetInt64(this IDataRecord reader, string columnName)
		{
			var ordinal = reader.GetOrdinal(columnName);
			if (reader.IsDBNull(ordinal))
				return 0;
			
			var value = reader.GetValue(ordinal);
			if (value is long longValue)
				return longValue;
			if (value is int intValue)
				return intValue;
			
			return Convert.ToInt64(value);
		}

		public static string GetString(this IDataRecord reader, string columnName)
		{
			var ordinal = reader.GetOrdinal(columnName);
			return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
		}

		public static double GetDouble(this IDataRecord reader, string columnName)
		{
			var ordinal = reader.GetOrdinal(columnName);
			return reader.IsDBNull(ordinal) ? 0.0 : reader.GetDouble(ordinal);
		}

		public static bool IsDBNull(this IDataRecord reader, string columnName)
		{
			var ordinal = reader.GetOrdinal(columnName);
			return reader.IsDBNull(ordinal);
		}
	}
}
