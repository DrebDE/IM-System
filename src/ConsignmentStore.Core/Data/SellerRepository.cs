using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>SQL for the Sellers table.</summary>
public sealed class SellerRepository
{
    private const string SelectColumns = """
        SELECT s.SellerId, s.FullName, s.Phone, s.Email, s.DefaultCommissionBasisPoints, s.IsActive, s.CreatedAt,
               IFNULL((SELECT SUM(sa.SellerShareCents)
                       FROM Sales sa
                       JOIN Items i ON i.ItemId = sa.ItemId
                       WHERE i.SellerId = s.SellerId
                         AND sa.SellerShareCents > 0
                         AND NOT EXISTS (SELECT 1 FROM PayoutLines pl WHERE pl.SaleId = sa.SaleId)), 0) AS UnpaidBalanceCents
        FROM Sellers s
        """;

    public long Insert(SqliteConnection connection, SqliteTransaction? transaction, SellerInput input, DateTimeOffset createdAt)
    {
        using var command = connection.Command("""
            INSERT INTO Sellers (FullName, Phone, Email, DefaultCommissionBasisPoints, IsActive, CreatedAt)
            VALUES ($name, $phone, $email, $bp, 1, $createdAt)
            RETURNING SellerId;
            """, transaction)
            .With("$name", input.FullName)
            .With("$phone", input.Phone)
            .With("$email", input.Email)
            .With("$bp", input.DefaultCommissionBasisPoints)
            .With("$createdAt", DbTime.ToDb(createdAt));
        return command.ExecuteInt64();
    }

    public int Update(SqliteConnection connection, SqliteTransaction? transaction, long sellerId, SellerInput input)
    {
        using var command = connection.Command("""
            UPDATE Sellers
            SET FullName = $name, Phone = $phone, Email = $email, DefaultCommissionBasisPoints = $bp
            WHERE SellerId = $id;
            """, transaction)
            .With("$id", sellerId)
            .With("$name", input.FullName)
            .With("$phone", input.Phone)
            .With("$email", input.Email)
            .With("$bp", input.DefaultCommissionBasisPoints);
        return command.ExecuteNonQuery();
    }

    public int SetActive(SqliteConnection connection, SqliteTransaction? transaction, long sellerId, bool isActive)
    {
        using var command = connection.Command("UPDATE Sellers SET IsActive = $active WHERE SellerId = $id;", transaction)
            .With("$id", sellerId)
            .With("$active", isActive ? 1 : 0);
        return command.ExecuteNonQuery();
    }

    public Seller? GetById(SqliteConnection connection, SqliteTransaction? transaction, long sellerId)
    {
        using var command = connection.Command(SelectColumns + " WHERE s.SellerId = $id;", transaction).With("$id", sellerId);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    /// <summary>Searches by name (contains) or phone (contains, ignoring punctuation).</summary>
    public List<Seller> Search(SqliteConnection connection, string? text, bool activeOnly)
    {
        var where = new List<string>();
        using var command = connection.Command(string.Empty);
        if (activeOnly)
        {
            where.Add("s.IsActive = 1");
        }

        string search = (text ?? string.Empty).Trim();
        if (search.Length > 0)
        {
            string digits = SqlHelpers.DigitsOnly(search);
            string clause = "(s.FullName LIKE $like ESCAPE '\\' OR IFNULL(s.Phone, '') LIKE $like ESCAPE '\\'";
            command.With("$like", SqlHelpers.LikeContains(search));
            if (digits.Length > 0)
            {
                clause += $" OR {SqlHelpers.StripPhoneSql("s.Phone")} LIKE $digits ESCAPE '\\'";
                command.With("$digits", SqlHelpers.LikeContains(digits));
            }

            where.Add(clause + ")");
        }

        command.CommandText = SelectColumns
            + (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty)
            + " ORDER BY s.IsActive DESC, s.FullName COLLATE NOCASE, s.SellerId;";

        var result = new List<Seller>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Map(reader));
        }

        return result;
    }

    private static Seller Map(SqliteDataReader r) => new()
    {
        SellerId = r.GetInt64(r.GetOrdinal("SellerId")),
        FullName = r.GetString(r.GetOrdinal("FullName")),
        Phone = r.GetNullableString("Phone"),
        Email = r.GetNullableString("Email"),
        DefaultCommissionBasisPoints = r.GetInt32(r.GetOrdinal("DefaultCommissionBasisPoints")),
        IsActive = r.GetInt64(r.GetOrdinal("IsActive")) == 1,
        CreatedAtUtc = r.GetUtc("CreatedAt"),
        UnpaidBalanceCents = r.GetInt64(r.GetOrdinal("UnpaidBalanceCents")),
    };
}
