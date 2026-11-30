using ConsignmentStore.Core.Domain;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>
/// Simple, small helper methods used by the repository classes to read nullable columns
/// from SqliteDataReader and prepare safe LIKE search patterns.
/// </summary>
internal static class SqlHelpers
{
    /// <summary>Converts C# null to DBNull.Value so SQLite stores NULL cleanly.</summary>
    public static object ToDbValue(object? value)
    {
        if (value == null)
        {
            return DBNull.Value;
        }

        return value;
    }

    /// <summary>Reads an integer result from ExecuteScalar, returning 0 if NULL.</summary>
    public static long ReadLongScalar(SqliteCommand command)
    {
        object? result = command.ExecuteScalar();
        if (result == null || result == DBNull.Value)
        {
            return 0;
        }

        return Convert.ToInt64(result);
    }

    /// <summary>Reads a text column that may be NULL in SQLite.</summary>
    public static string? ReadNullableString(SqliteDataReader reader, string columnName)
    {
        int index = reader.GetOrdinal(columnName);
        if (reader.IsDBNull(index))
        {
            return null;
        }

        return reader.GetString(index);
    }

    /// <summary>Reads an integer column that may be NULL in SQLite.</summary>
    public static long? ReadNullableLong(SqliteDataReader reader, string columnName)
    {
        int index = reader.GetOrdinal(columnName);
        if (reader.IsDBNull(index))
        {
            return null;
        }

        return reader.GetInt64(index);
    }

    /// <summary>Reads a required UTC timestamp column and converts it to a DateTime (UTC).</summary>
    public static DateTime ReadUtcDateTime(SqliteDataReader reader, string columnName)
    {
        int index = reader.GetOrdinal(columnName);
        return DbTime.FromDb(reader.GetString(index));
    }

    /// <summary>Reads an optional UTC timestamp column.</summary>
    public static DateTime? ReadNullableUtcDateTime(SqliteDataReader reader, string columnName)
    {
        string? text = ReadNullableString(reader, columnName);
        if (text == null)
        {
            return null;
        }

        return DbTime.FromDb(text);
    }

    /// <summary>Wraps text with % wildcards for SQL LIKE and escapes special characters.</summary>
    public static string BuildContainsPattern(string text)
    {
        string escaped = text
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return "%" + escaped + "%";
    }

    /// <summary>Extracts only the digits from a phone search string (e.g. "(555) 123" -> "555123").</summary>
    public static string ExtractDigitsOnly(string text)
    {
        List<char> digits = new List<char>();
        foreach (char c in text)
        {
            if (char.IsDigit(c))
            {
                digits.Add(c);
            }
        }

        return new string(digits.ToArray());
    }

    /// <summary>SQL expression that removes dashes, spaces, parentheses, dots, and plus signs from a phone column.</summary>
    public static string StripPhonePunctuationSql(string columnName)
    {
        return "REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(IFNULL(" + columnName + ", ''), '-', ''), ' ', ''), '(', ''), ')', ''), '.', ''), '+', '')";
    }

    /// <summary>Returns true if a SqliteException was caused by a UNIQUE or PRIMARY KEY constraint.</summary>
    public static bool IsUniqueConstraintError(SqliteException ex)
    {
        return ex.SqliteErrorCode == 19
            && (ex.SqliteExtendedErrorCode == 2067 || ex.SqliteExtendedErrorCode == 1555);
    }
}
