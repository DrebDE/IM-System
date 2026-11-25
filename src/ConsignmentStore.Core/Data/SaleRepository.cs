using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>SQL for the Sales table and sale-centric queries.</summary>
public sealed class SaleRepository
{
    private const string SelectColumns = """
        SELECT sa.SaleId, sa.SoldAt, sa.ItemId, i.ItemCode, i.Name AS ItemName, i.SellerId, s.FullName AS SellerName,
               sa.SalePriceCents, sa.CommissionBasisPoints, sa.CommissionCents, sa.SellerShareCents, pl.PayoutId
        FROM Sales sa
        JOIN Items i ON i.ItemId = sa.ItemId
        JOIN Sellers s ON s.SellerId = i.SellerId
        LEFT JOIN PayoutLines pl ON pl.SaleId = sa.SaleId
        """;

    /// <summary>Unpaid = positive seller share and no payout line.</summary>
    public const string UnpaidCondition = "sa.SellerShareCents > 0 AND pl.SaleId IS NULL";

    public long Insert(SqliteConnection connection, SqliteTransaction transaction, long itemId, SaleAmounts amounts, DateTimeOffset soldAt)
    {
        using var command = connection.Command("""
            INSERT INTO Sales (ItemId, SoldAt, SalePriceCents, CommissionBasisPoints, CommissionCents, SellerShareCents)
            VALUES ($item, $soldAt, $price, $bp, $commission, $share)
            RETURNING SaleId;
            """, transaction)
            .With("$item", itemId)
            .With("$soldAt", DbTime.ToDb(soldAt))
            .With("$price", amounts.SalePriceCents)
            .With("$bp", amounts.CommissionBasisPoints)
            .With("$commission", amounts.CommissionCents)
            .With("$share", amounts.SellerShareCents);
        return command.ExecuteInt64();
    }

    public SaleRecord? GetById(SqliteConnection connection, SqliteTransaction? transaction, long saleId)
    {
        using var command = connection.Command(SelectColumns + " WHERE sa.SaleId = $id;", transaction).With("$id", saleId);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public long CountForItem(SqliteConnection connection, long itemId)
    {
        using var command = connection.Command("SELECT COUNT(*) FROM Sales WHERE ItemId = $item;").With("$item", itemId);
        return command.ExecuteInt64();
    }

    /// <summary>Sales history. Date bounds are UTC text [fromUtc, toUtcExclusive).</summary>
    public List<SaleRecord> Search(SqliteConnection connection, string? fromUtc, string? toUtcExclusive, long? sellerId, string? itemText, int? limit = null)
    {
        var where = new List<string>();
        using var command = connection.Command(string.Empty);
        if (fromUtc is not null)
        {
            where.Add("sa.SoldAt >= $from");
            command.With("$from", fromUtc);
        }

        if (toUtcExclusive is not null)
        {
            where.Add("sa.SoldAt < $to");
            command.With("$to", toUtcExclusive);
        }

        if (sellerId is { } id)
        {
            where.Add("i.SellerId = $seller");
            command.With("$seller", id);
        }

        string text = (itemText ?? string.Empty).Trim();
        if (text.Length > 0)
        {
            where.Add("(i.ItemCode LIKE $like ESCAPE '\\' OR i.Name LIKE $like ESCAPE '\\')");
            command.With("$like", SqlHelpers.LikeContains(text));
        }

        command.CommandText = SelectColumns
            + (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty)
            + " ORDER BY sa.SoldAt DESC, sa.SaleId DESC"
            + (limit is not null ? " LIMIT $limit" : string.Empty) + ";";
        if (limit is { } n)
        {
            command.With("$limit", n);
        }

        return ReadAll(command);
    }

    /// <summary>All unpaid sales with a positive seller share, optionally for one seller (oldest first).</summary>
    public List<SaleRecord> GetUnpaid(SqliteConnection connection, SqliteTransaction? transaction, long? sellerId)
    {
        using var command = connection.Command(
            SelectColumns + $" WHERE {UnpaidCondition}" + (sellerId is null ? string.Empty : " AND i.SellerId = $seller")
            + " ORDER BY s.FullName COLLATE NOCASE, i.SellerId, sa.SoldAt, sa.SaleId;", transaction);
        if (sellerId is { } id)
        {
            command.With("$seller", id);
        }

        return ReadAll(command);
    }

    public List<SaleRecord> GetForPayout(SqliteConnection connection, long payoutId)
    {
        using var command = connection.Command(SelectColumns + " WHERE pl.PayoutId = $payout ORDER BY sa.SoldAt, sa.SaleId;")
            .With("$payout", payoutId);
        return ReadAll(command);
    }

    /// <summary>Count and gross of sales in a UTC range.</summary>
    public (int Count, long GrossCents, long CommissionCents, long SellerShareCents) Totals(SqliteConnection connection, string fromUtc, string toUtcExclusive)
    {
        using var command = connection.Command("""
            SELECT COUNT(*), IFNULL(SUM(SalePriceCents), 0), IFNULL(SUM(CommissionCents), 0), IFNULL(SUM(SellerShareCents), 0)
            FROM Sales WHERE SoldAt >= $from AND SoldAt < $to;
            """)
            .With("$from", fromUtc)
            .With("$to", toUtcExclusive);
        using var reader = command.ExecuteReader();
        reader.Read();
        return (reader.GetInt32(0), reader.GetInt64(1), reader.GetInt64(2), reader.GetInt64(3));
    }

    public long TotalUnpaidCents(SqliteConnection connection, long? sellerId = null)
    {
        using var command = connection.Command($"""
            SELECT IFNULL(SUM(sa.SellerShareCents), 0)
            FROM Sales sa
            JOIN Items i ON i.ItemId = sa.ItemId
            LEFT JOIN PayoutLines pl ON pl.SaleId = sa.SaleId
            WHERE {UnpaidCondition} AND ($seller IS NULL OR i.SellerId = $seller);
            """).With("$seller", sellerId);
        return command.ExecuteInt64();
    }

    private static List<SaleRecord> ReadAll(SqliteCommand command)
    {
        var result = new List<SaleRecord>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Map(reader));
        }

        return result;
    }

    private static SaleRecord Map(SqliteDataReader r) => new()
    {
        SaleId = r.GetInt64(r.GetOrdinal("SaleId")),
        SoldAtUtc = r.GetUtc("SoldAt"),
        ItemId = r.GetInt64(r.GetOrdinal("ItemId")),
        ItemCode = r.GetString(r.GetOrdinal("ItemCode")),
        ItemName = r.GetString(r.GetOrdinal("ItemName")),
        SellerId = r.GetInt64(r.GetOrdinal("SellerId")),
        SellerName = r.GetString(r.GetOrdinal("SellerName")),
        SalePriceCents = r.GetInt64(r.GetOrdinal("SalePriceCents")),
        CommissionBasisPoints = r.GetInt32(r.GetOrdinal("CommissionBasisPoints")),
        CommissionCents = r.GetInt64(r.GetOrdinal("CommissionCents")),
        SellerShareCents = r.GetInt64(r.GetOrdinal("SellerShareCents")),
        PayoutId = r.GetNullableInt64("PayoutId"),
    };
}
