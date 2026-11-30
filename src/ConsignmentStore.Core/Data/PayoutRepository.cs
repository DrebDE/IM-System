using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>Runs parameterized SQL queries against the Payouts and PayoutLines tables.</summary>
public sealed class PayoutRepository
{
    private const string BaseSelectSql =
        "SELECT p.PayoutId, p.PaidAt, p.SellerId, s.FullName AS SellerName, p.TotalAmountCents, p.PaymentMethod, p.ReferenceOrNote, " +
        "(SELECT COUNT(*) FROM PayoutLines pl WHERE pl.PayoutId = p.PayoutId) AS SaleCount, " +
        "IFNULL((SELECT group_concat(ItemCode, ', ') FROM (" +
        "    SELECT i.ItemCode " +
        "    FROM PayoutLines pl " +
        "    JOIN Sales sa ON sa.SaleId = pl.SaleId " +
        "    JOIN Items i ON i.ItemId = sa.ItemId " +
        "    WHERE pl.PayoutId = p.PayoutId " +
        "    ORDER BY sa.SoldAt, sa.SaleId)), '') AS IncludedSales " +
        "FROM Payouts p " +
        "JOIN Sellers s ON s.SellerId = p.SellerId";

    public long InsertPayout(
        SqliteConnection connection,
        SqliteTransaction transaction,
        long sellerId,
        long totalCents,
        string paymentMethod,
        string? referenceOrNote,
        DateTimeOffset paidAt)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "INSERT INTO Payouts (SellerId, PaidAt, TotalAmountCents, PaymentMethod, ReferenceOrNote) " +
            "VALUES ($sellerId, $paidAt, $totalCents, $method, $note) " +
            "RETURNING PayoutId;";

        command.Parameters.AddWithValue("$sellerId", sellerId);
        command.Parameters.AddWithValue("$paidAt", DbTime.ToDb(paidAt));
        command.Parameters.AddWithValue("$totalCents", totalCents);
        command.Parameters.AddWithValue("$method", paymentMethod);
        command.Parameters.AddWithValue("$note", SqlHelpers.ToDbValue(referenceOrNote));

        return SqlHelpers.ReadLongScalar(command);
    }

    public void InsertLine(SqliteConnection connection, SqliteTransaction transaction, long payoutId, long saleId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT INTO PayoutLines (PayoutId, SaleId) VALUES ($payoutId, $saleId);";
        command.Parameters.AddWithValue("$payoutId", payoutId);
        command.Parameters.AddWithValue("$saleId", saleId);
        command.ExecuteNonQuery();
    }

    /// <summary>
    /// Verifies inside the payout transaction that every linked sale belongs to the selected seller,
    /// has a positive seller share, and that the seller shares add up to TotalAmountCents.
    /// </summary>
    public (long LineCount, long MatchingLineCount, long MatchingShareCents, long PayoutTotalCents) GetIntegrity(
        SqliteConnection connection,
        SqliteTransaction transaction,
        long payoutId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "SELECT " +
            "(SELECT COUNT(*) FROM PayoutLines WHERE PayoutId = $payoutId), " +
            "(SELECT COUNT(*) FROM PayoutLines pl " +
            "    JOIN Sales sa ON sa.SaleId = pl.SaleId " +
            "    JOIN Items i ON i.ItemId = sa.ItemId " +
            "    JOIN Payouts p ON p.PayoutId = pl.PayoutId " +
            "    WHERE pl.PayoutId = $payoutId AND i.SellerId = p.SellerId AND sa.SellerShareCents > 0), " +
            "(SELECT IFNULL(SUM(sa.SellerShareCents), 0) FROM PayoutLines pl " +
            "    JOIN Sales sa ON sa.SaleId = pl.SaleId " +
            "    JOIN Items i ON i.ItemId = sa.ItemId " +
            "    JOIN Payouts p ON p.PayoutId = pl.PayoutId " +
            "    WHERE pl.PayoutId = $payoutId AND i.SellerId = p.SellerId), " +
            "(SELECT TotalAmountCents FROM Payouts WHERE PayoutId = $payoutId);";

        command.Parameters.AddWithValue("$payoutId", payoutId);

        using SqliteDataReader reader = command.ExecuteReader();
        reader.Read();
        long lineCount = reader.GetInt64(0);
        long matchingCount = reader.GetInt64(1);
        long matchingShareCents = reader.GetInt64(2);
        long payoutTotalCents = reader.IsDBNull(3) ? 0 : reader.GetInt64(3);
        return (lineCount, matchingCount, matchingShareCents, payoutTotalCents);
    }

    public PayoutRecord? GetById(SqliteConnection connection, SqliteTransaction? transaction, long payoutId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = BaseSelectSql + " WHERE p.PayoutId = $id;";
        command.Parameters.AddWithValue("$id", payoutId);

        List<PayoutRecord> list = ReadPayoutsList(command);
        if (list.Count > 0)
        {
            return list[0];
        }

        return null;
    }

    public long Count(SqliteConnection connection, long? sellerId = null)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Payouts WHERE ($sellerId IS NULL OR SellerId = $sellerId);";
        command.Parameters.AddWithValue("$sellerId", SqlHelpers.ToDbValue(sellerId));
        return SqlHelpers.ReadLongScalar(command);
    }

    /// <summary>Returns payout history (newest first) using optional UTC date bounds and seller filter.</summary>
    public List<PayoutRecord> Search(SqliteConnection connection, string? fromUtc, string? toUtcExclusive, long? sellerId)
    {
        using SqliteCommand command = connection.CreateCommand();
        List<string> conditions = new List<string>();

        if (fromUtc != null)
        {
            conditions.Add("p.PaidAt >= $fromUtc");
            command.Parameters.AddWithValue("$fromUtc", fromUtc);
        }

        if (toUtcExclusive != null)
        {
            conditions.Add("p.PaidAt < $toUtc");
            command.Parameters.AddWithValue("$toUtc", toUtcExclusive);
        }

        if (sellerId.HasValue)
        {
            conditions.Add("p.SellerId = $sellerId");
            command.Parameters.AddWithValue("$sellerId", sellerId.Value);
        }

        string sql = BaseSelectSql;
        if (conditions.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        sql += " ORDER BY p.PaidAt DESC, p.PayoutId DESC;";
        command.CommandText = sql;

        return ReadPayoutsList(command);
    }

    /// <summary>Lists every seller who currently has an unpaid balance (including inactive sellers).</summary>
    public List<SellerBalance> GetSellerBalances(SqliteConnection connection)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT s.SellerId, s.FullName, s.IsActive, s.Phone, " +
            "COUNT(sa.SaleId) AS UnpaidSaleCount, " +
            "SUM(sa.SellerShareCents) AS UnpaidBalanceCents, " +
            "MIN(sa.SoldAt) AS OldestUnpaid " +
            "FROM Sales sa " +
            "JOIN Items i ON i.ItemId = sa.ItemId " +
            "JOIN Sellers s ON s.SellerId = i.SellerId " +
            "LEFT JOIN PayoutLines pl ON pl.SaleId = sa.SaleId " +
            "WHERE " + SaleRepository.UnpaidCondition + " " +
            "GROUP BY s.SellerId, s.FullName, s.IsActive, s.Phone " +
            "ORDER BY s.FullName COLLATE NOCASE, s.SellerId;";

        List<SellerBalance> results = new List<SellerBalance>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            SellerBalance balance = new SellerBalance();
            balance.SellerId = reader.GetInt64(0);
            balance.SellerName = reader.GetString(1);
            balance.IsActive = reader.GetInt64(2) == 1;
            balance.Phone = reader.IsDBNull(3) ? null : reader.GetString(3);
            balance.UnpaidSaleCount = reader.GetInt32(4);
            balance.UnpaidBalanceCents = reader.GetInt64(5);
            balance.OldestUnpaidSaleUtc = reader.IsDBNull(6) ? null : DbTime.FromDb(reader.GetString(6));
            results.Add(balance);
        }

        return results;
    }

    private static List<PayoutRecord> ReadPayoutsList(SqliteCommand command)
    {
        List<PayoutRecord> results = new List<PayoutRecord>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            PayoutRecord payout = new PayoutRecord();
            payout.PayoutId = reader.GetInt64(reader.GetOrdinal("PayoutId"));
            payout.PaidAtUtc = SqlHelpers.ReadUtcDateTime(reader, "PaidAt");
            payout.SellerId = reader.GetInt64(reader.GetOrdinal("SellerId"));
            payout.SellerName = reader.GetString(reader.GetOrdinal("SellerName"));
            payout.TotalAmountCents = reader.GetInt64(reader.GetOrdinal("TotalAmountCents"));
            payout.PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod"));
            payout.ReferenceOrNote = SqlHelpers.ReadNullableString(reader, "ReferenceOrNote");
            payout.SaleCount = reader.GetInt32(reader.GetOrdinal("SaleCount"));
            payout.IncludedSales = reader.GetString(reader.GetOrdinal("IncludedSales"));
            results.Add(payout);
        }

        return results;
    }
}
