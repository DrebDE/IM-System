using ConsignmentStore.Core.Domain;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>Small helpers for building parameterized commands and reading values.</summary>
internal static class SqlHelpers
{
    public static SqliteCommand Command(this SqliteConnection connection, string sql, SqliteTransaction? transaction = null)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;
        return command;
    }

    public static SqliteCommand With(this SqliteCommand command, string name, object? value)
    {
        command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    public static long ExecuteInt64(this SqliteCommand command)
    {
        object? result = command.ExecuteScalar();
        return result is null || result is DBNull ? 0 : Convert.ToInt64(result);
    }

    public static string? GetNullableString(this SqliteDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    public static long? GetNullableInt64(this SqliteDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt64(ordinal);
    }

    public static DateTime GetUtc(this SqliteDataReader reader, string column) =>
        DbTime.FromDb(reader.GetString(reader.GetOrdinal(column)));

    public static DateTime? GetNullableUtc(this SqliteDataReader reader, string column)
    {
        string? text = reader.GetNullableString(column);
        return text is null ? null : DbTime.FromDb(text);
    }

    /// <summary>Escapes LIKE wildcards; use with <c>ESCAPE '\'</c>.</summary>
    public static string LikeContains(string text) =>
        "%" + text.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    public static string DigitsOnly(string text) => new(text.Where(char.IsDigit).ToArray());

    /// <summary>SQL expression that strips common phone punctuation from a column.</summary>
    public static string StripPhoneSql(string column) =>
        $"REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(IFNULL({column}, ''), '-', ''), ' ', ''), '(', ''), ')', ''), '.', ''), '+', '')";

    public static bool IsUniqueConstraint(SqliteException ex) =>
        ex.SqliteErrorCode == 19 && (ex.SqliteExtendedErrorCode == 2067 || ex.SqliteExtendedErrorCode == 1555);
}
