using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>SQL for the Payouts and PayoutLines tables and balance queries.</summary>
public sealed class PayoutRepository
{
    private const string SelectColumns = """
        SELECT p.PayoutId, p.PaidAt, p.SellerId, s.FullName AS SellerName, p.TotalAmountCents, p.PaymentMethod,
               p.ReferenceOrNote,
               (SELECT COUNT(*) FROM PayoutLines pl WHERE pl.PayoutId = p.PayoutId) AS SaleCount,
               IFNULL((SELECT group_concat(ItemCode, ', ') FROM (
                    SELECT i.ItemCode
                    FROM PayoutLines pl
                    JOIN Sales sa ON sa.SaleId = pl.SaleId
                    JOIN Items i ON i.ItemId = sa.ItemId
                    WHERE pl.PayoutId = p.PayoutId
                    ORDER BY sa.SoldAt, sa.SaleId)), '') AS IncludedSales
        FROM Payouts p
        JOIN Sellers s ON s.SellerId = p.SellerId
        """;

    public long InsertPayout(SqliteConnection connection, SqliteTransaction transaction, long sellerId, long totalCents,
        string paymentMethod, string? referenceOrNote, DateTimeOffset paidAt)
    {
        using var command = connection.Command("""
            INSERT INTO Payouts (SellerId, PaidAt, TotalAmountCents, PaymentMethod, ReferenceOrNote)
            VALUES ($seller, $paidAt, $total, $method, $note)
            RETURNING PayoutId;
            """, transaction)
            .With("$seller", sellerId)
            .With("$paidAt", DbTime.ToDb(paidAt))
            .With("$total", totalCents)
            .With("$method", paymentMethod)
            .With("$note", referenceOrNote);
        return command.ExecuteInt64();
    }

    public void InsertLine(SqliteConnection connection, SqliteTransaction transaction, long payoutId, long saleId)
    {
        using var command = connection.Command("INSERT INTO PayoutLines (PayoutId, SaleId) VALUES ($payout, $sale);", transaction)
            .With("$payout", payoutId)
            .With("$sale", saleId);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Returns (line count, number of lines whose sale belongs to the payout seller with a positive share,
    /// sum of those seller shares, payout total) - used to verify a payout before commit.
    /// </summary>
    public (long LineCount, long MatchingLineCount, long MatchingShareCents, long PayoutTotalCents) GetIntegrity(
        SqliteConnection connection, SqliteTransaction transaction, long payoutId)
    {
        using var command = connection.Command("""
            SELECT
                (SELECT COUNT(*) FROM PayoutLines WHERE PayoutId = $payout),
                (SELECT COUNT(*) FROM PayoutLines pl
                    JOIN Sales sa ON sa.SaleId = pl.SaleId
                    JOIN Items i ON i.ItemId = sa.ItemId
                    JOIN Payouts p ON p.PayoutId = pl.PayoutId
                    WHERE pl.PayoutId = $payout AND i.SellerId = p.SellerId AND sa.SellerShareCents > 0),
                (SELECT IFNULL(SUM(sa.SellerShareCents), 0) FROM PayoutLines pl
                    JOIN Sales sa ON sa.SaleId = pl.SaleId
                    JOIN Items i ON i.ItemId = sa.ItemId
                    JOIN Payouts p ON p.PayoutId = pl.PayoutId
                    WHERE pl.PayoutId = $payout AND i.SellerId = p.SellerId),
                (SELECT TotalAmountCents FROM Payouts WHERE PayoutId = $payout);
            """, transaction).With("$payout", payoutId);
        using var reader = command.ExecuteReader();
        reader.Read();
        return (reader.GetInt64(0), reader.GetInt64(1), reader.GetInt64(2), reader.IsDBNull(3) ? 0 : reader.GetInt64(3));
    }

    public PayoutRecord? GetById(SqliteConnection connection, SqliteTransaction? transaction, long payoutId)
    {
        using var command = connection.Command(SelectColumns + " WHERE p.PayoutId = $id;", transaction).With("$id", payoutId);
        var list = ReadAll(command);
        return list.Count > 0 ? list[0] : null;
    }

    public long Count(SqliteConnection connection, long? sellerId = null)
    {
        using var command = connection.Command("SELECT COUNT(*) FROM Payouts WHERE ($seller IS NULL OR SellerId = $seller);")
            .With("$seller", sellerId);
        return command.ExecuteInt64();
    }

    /// <summary>Payout history, newest first. Date bounds are UTC text [fromUtc, toUtcExclusive).</summary>
    public List<PayoutRecord> Search(SqliteConnection connection, string? fromUtc, string? toUtcExclusive, long? sellerId)
    {
        var where = new List<string>();
        using var command = connection.Command(string.Empty);
        if (fromUtc is not null)
        {
            where.Add("p.PaidAt >= $from");
            command.With("$from", fromUtc);
        }

        if (toUtcExclusive is not null)
        {
            where.Add("p.PaidAt < $to");
            command.With("$to", toUtcExclusive);
        }

        if (sellerId is { } id)
        {
            where.Add("p.SellerId = $seller");
            command.With("$seller", id);
        }

        command.CommandText = SelectColumns
            + (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty)
            + " ORDER BY p.PaidAt DESC, p.PayoutId DESC;";
        return ReadAll(command);
    }

    /// <summary>Sellers that are owed money (including inactive sellers), ordered by seller name.</summary>
    public List<SellerBalance> GetSellerBalances(SqliteConnection connection)
    {
        using var command = connection.Command($"""
            SELECT s.SellerId, s.FullName, s.IsActive, s.Phone,
                   COUNT(sa.SaleId) AS UnpaidSaleCount,
                   SUM(sa.SellerShareCents) AS UnpaidBalanceCents,
                   MIN(sa.SoldAt) AS OldestUnpaid
            FROM Sales sa
            JOIN Items i ON i.ItemId = sa.ItemId
            JOIN Sellers s ON s.SellerId = i.SellerId
            LEFT JOIN PayoutLines pl ON pl.SaleId = sa.SaleId
            WHERE {SaleRepository.UnpaidCondition}
            GROUP BY s.SellerId, s.FullName, s.IsActive, s.Phone
            ORDER BY s.FullName COLLATE NOCASE, s.SellerId;
            """);
        var result = new List<SellerBalance>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new SellerBalance
            {
                SellerId = reader.GetInt64(0),
                SellerName = reader.GetString(1),
                IsActive = reader.GetInt64(2) == 1,
                Phone = reader.IsDBNull(3) ? null : reader.GetString(3),
                UnpaidSaleCount = reader.GetInt32(4),
                UnpaidBalanceCents = reader.GetInt64(5),
                OldestUnpaidSaleUtc = reader.IsDBNull(6) ? null : DbTime.FromDb(reader.GetString(6)),
            });
        }

        return result;
    }

    private static List<PayoutRecord> ReadAll(SqliteCommand command)
    {
        var result = new List<PayoutRecord>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new PayoutRecord
            {
                PayoutId = reader.GetInt64(reader.GetOrdinal("PayoutId")),
                PaidAtUtc = reader.GetUtc("PaidAt"),
                SellerId = reader.GetInt64(reader.GetOrdinal("SellerId")),
                SellerName = reader.GetString(reader.GetOrdinal("SellerName")),
                TotalAmountCents = reader.GetInt64(reader.GetOrdinal("TotalAmountCents")),
                PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                ReferenceOrNote = reader.GetNullableString("ReferenceOrNote"),
                SaleCount = reader.GetInt32(reader.GetOrdinal("SaleCount")),
                IncludedSales = reader.GetString(reader.GetOrdinal("IncludedSales")),
            });
        }

        return result;
    }
}
