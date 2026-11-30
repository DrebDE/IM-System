using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>Runs parameterized SQL queries against the Sellers table.</summary>
public sealed class SellerRepository
{
    private const string BaseSelectSql =
        "SELECT s.SellerId, s.FullName, s.Phone, s.Email, s.DefaultCommissionBasisPoints, s.IsActive, s.CreatedAt, " +
        "IFNULL((SELECT SUM(sa.SellerShareCents) " +
        "        FROM Sales sa " +
        "        JOIN Items i ON i.ItemId = sa.ItemId " +
        "        WHERE i.SellerId = s.SellerId " +
        "          AND sa.SellerShareCents > 0 " +
        "          AND NOT EXISTS (SELECT 1 FROM PayoutLines pl WHERE pl.SaleId = sa.SaleId)), 0) AS UnpaidBalanceCents " +
        "FROM Sellers s";

    public long Insert(SqliteConnection connection, SqliteTransaction? transaction, SellerInput input, DateTimeOffset createdAt)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "INSERT INTO Sellers (FullName, Phone, Email, DefaultCommissionBasisPoints, IsActive, CreatedAt) " +
            "VALUES ($name, $phone, $email, $commissionBp, 1, $createdAt) " +
            "RETURNING SellerId;";

        command.Parameters.AddWithValue("$name", input.FullName);
        command.Parameters.AddWithValue("$phone", SqlHelpers.ToDbValue(input.Phone));
        command.Parameters.AddWithValue("$email", SqlHelpers.ToDbValue(input.Email));
        command.Parameters.AddWithValue("$commissionBp", input.DefaultCommissionBasisPoints);
        command.Parameters.AddWithValue("$createdAt", DbTime.ToDb(createdAt));

        return SqlHelpers.ReadLongScalar(command);
    }

    public int Update(SqliteConnection connection, SqliteTransaction? transaction, long sellerId, SellerInput input)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "UPDATE Sellers " +
            "SET FullName = $name, Phone = $phone, Email = $email, DefaultCommissionBasisPoints = $commissionBp " +
            "WHERE SellerId = $id;";

        command.Parameters.AddWithValue("$id", sellerId);
        command.Parameters.AddWithValue("$name", input.FullName);
        command.Parameters.AddWithValue("$phone", SqlHelpers.ToDbValue(input.Phone));
        command.Parameters.AddWithValue("$email", SqlHelpers.ToDbValue(input.Email));
        command.Parameters.AddWithValue("$commissionBp", input.DefaultCommissionBasisPoints);

        return command.ExecuteNonQuery();
    }

    public int SetActive(SqliteConnection connection, SqliteTransaction? transaction, long sellerId, bool isActive)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "UPDATE Sellers SET IsActive = $active WHERE SellerId = $id;";

        command.Parameters.AddWithValue("$id", sellerId);
        command.Parameters.AddWithValue("$active", isActive ? 1 : 0);

        return command.ExecuteNonQuery();
    }

    public Seller? GetById(SqliteConnection connection, SqliteTransaction? transaction, long sellerId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = BaseSelectSql + " WHERE s.SellerId = $id;";
        command.Parameters.AddWithValue("$id", sellerId);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapSeller(reader);
        }

        return null;
    }

    /// <summary>Searches sellers by name or phone number (ignoring phone punctuation).</summary>
    public List<Seller> Search(SqliteConnection connection, string? searchText, bool activeOnly)
    {
        using SqliteCommand command = connection.CreateCommand();
        List<string> conditions = new List<string>();

        if (activeOnly)
        {
            conditions.Add("s.IsActive = 1");
        }

        string text = (searchText ?? string.Empty).Trim();
        if (text.Length > 0)
        {
            string digits = SqlHelpers.ExtractDigitsOnly(text);
            command.Parameters.AddWithValue("$like", SqlHelpers.BuildContainsPattern(text));

            if (digits.Length > 0)
            {
                string strippedPhoneSql = SqlHelpers.StripPhonePunctuationSql("s.Phone");
                conditions.Add("(s.FullName LIKE $like ESCAPE '\\' OR IFNULL(s.Phone, '') LIKE $like ESCAPE '\\' OR " + strippedPhoneSql + " LIKE $digits ESCAPE '\\')");
                command.Parameters.AddWithValue("$digits", SqlHelpers.BuildContainsPattern(digits));
            }
            else
            {
                conditions.Add("(s.FullName LIKE $like ESCAPE '\\' OR IFNULL(s.Phone, '') LIKE $like ESCAPE '\\')");
            }
        }

        string sql = BaseSelectSql;
        if (conditions.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        sql += " ORDER BY s.IsActive DESC, s.FullName COLLATE NOCASE, s.SellerId;";
        command.CommandText = sql;

        List<Seller> results = new List<Seller>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapSeller(reader));
        }

        return results;
    }

    private static Seller MapSeller(SqliteDataReader reader)
    {
        Seller seller = new Seller();
        seller.SellerId = reader.GetInt64(reader.GetOrdinal("SellerId"));
        seller.FullName = reader.GetString(reader.GetOrdinal("FullName"));
        seller.Phone = SqlHelpers.ReadNullableString(reader, "Phone");
        seller.Email = SqlHelpers.ReadNullableString(reader, "Email");
        seller.DefaultCommissionBasisPoints = reader.GetInt32(reader.GetOrdinal("DefaultCommissionBasisPoints"));
        seller.IsActive = reader.GetInt64(reader.GetOrdinal("IsActive")) == 1;
        seller.CreatedAtUtc = SqlHelpers.ReadUtcDateTime(reader, "CreatedAt");
        seller.UnpaidBalanceCents = reader.GetInt64(reader.GetOrdinal("UnpaidBalanceCents"));
        return seller;
    }
}
