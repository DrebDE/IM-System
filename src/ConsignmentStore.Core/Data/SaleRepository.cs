using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>Runs parameterized SQL queries against the Sales table.</summary>
public sealed class SaleRepository
{
    private const string BaseSelectSql =
        "SELECT sa.SaleId, sa.SoldAt, sa.ItemId, i.ItemCode, i.Name AS ItemName, i.SellerId, s.FullName AS SellerName, " +
        "sa.SalePriceCents, sa.CommissionBasisPoints, sa.CommissionCents, sa.SellerShareCents, pl.PayoutId " +
        "FROM Sales sa " +
        "JOIN Items i ON i.ItemId = sa.ItemId " +
        "JOIN Sellers s ON s.SellerId = i.SellerId " +
        "LEFT JOIN PayoutLines pl ON pl.SaleId = sa.SaleId";

    /// <summary>A sale is unpaid when its seller share is greater than 0 and no PayoutLines row exists for it.</summary>
    public const string UnpaidCondition = "sa.SellerShareCents > 0 AND pl.SaleId IS NULL";

    public long Insert(SqliteConnection connection, SqliteTransaction transaction, long itemId, SaleAmounts amounts, DateTimeOffset soldAt)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "INSERT INTO Sales (ItemId, SoldAt, SalePriceCents, CommissionBasisPoints, CommissionCents, SellerShareCents) " +
            "VALUES ($itemId, $soldAt, $salePriceCents, $commissionBp, $commissionCents, $sellerShareCents) " +
            "RETURNING SaleId;";

        command.Parameters.AddWithValue("$itemId", itemId);
        command.Parameters.AddWithValue("$soldAt", DbTime.ToDb(soldAt));
        command.Parameters.AddWithValue("$salePriceCents", amounts.SalePriceCents);
        command.Parameters.AddWithValue("$commissionBp", amounts.CommissionBasisPoints);
        command.Parameters.AddWithValue("$commissionCents", amounts.CommissionCents);
        command.Parameters.AddWithValue("$sellerShareCents", amounts.SellerShareCents);

        return SqlHelpers.ReadLongScalar(command);
    }

    public SaleRecord? GetById(SqliteConnection connection, SqliteTransaction? transaction, long saleId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = BaseSelectSql + " WHERE sa.SaleId = $id;";
        command.Parameters.AddWithValue("$id", saleId);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapSale(reader);
        }

        return null;
    }

    public long CountForItem(SqliteConnection connection, long itemId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Sales WHERE ItemId = $itemId;";
        command.Parameters.AddWithValue("$itemId", itemId);
        return SqlHelpers.ReadLongScalar(command);
    }

    /// <summary>Searches sales history using optional UTC date bounds, seller, item code/name, and row limit.</summary>
    public List<SaleRecord> Search(SqliteConnection connection, string? fromUtc, string? toUtcExclusive, long? sellerId, string? itemText, int? limit = null)
    {
        using SqliteCommand command = connection.CreateCommand();
        List<string> conditions = new List<string>();

        if (fromUtc != null)
        {
            conditions.Add("sa.SoldAt >= $fromUtc");
            command.Parameters.AddWithValue("$fromUtc", fromUtc);
        }

        if (toUtcExclusive != null)
        {
            conditions.Add("sa.SoldAt < $toUtc");
            command.Parameters.AddWithValue("$toUtc", toUtcExclusive);
        }

        if (sellerId.HasValue)
        {
            conditions.Add("i.SellerId = $sellerId");
            command.Parameters.AddWithValue("$sellerId", sellerId.Value);
        }

        string text = (itemText ?? string.Empty).Trim();
        if (text.Length > 0)
        {
            conditions.Add("(i.ItemCode LIKE $like ESCAPE '\\' OR i.Name LIKE $like ESCAPE '\\')");
            command.Parameters.AddWithValue("$like", SqlHelpers.BuildContainsPattern(text));
        }

        string sql = BaseSelectSql;
        if (conditions.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        sql += " ORDER BY sa.SoldAt DESC, sa.SaleId DESC";

        if (limit.HasValue)
        {
            sql += " LIMIT $limit";
            command.Parameters.AddWithValue("$limit", limit.Value);
        }

        sql += ";";
        command.CommandText = sql;

        return ReadSalesList(command);
    }

    /// <summary>Returns unpaid sales with a positive seller share, oldest first.</summary>
    public List<SaleRecord> GetUnpaid(SqliteConnection connection, SqliteTransaction? transaction, long? sellerId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;

        string sql = BaseSelectSql + " WHERE " + UnpaidCondition;
        if (sellerId.HasValue)
        {
            sql += " AND i.SellerId = $sellerId";
            command.Parameters.AddWithValue("$sellerId", sellerId.Value);
        }

        sql += " ORDER BY s.FullName COLLATE NOCASE, i.SellerId, sa.SoldAt, sa.SaleId;";
        command.CommandText = sql;

        return ReadSalesList(command);
    }

    /// <summary>Returns all sales linked to one payout.</summary>
    public List<SaleRecord> GetForPayout(SqliteConnection connection, long payoutId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = BaseSelectSql + " WHERE pl.PayoutId = $payoutId ORDER BY sa.SoldAt, sa.SaleId;";
        command.Parameters.AddWithValue("$payoutId", payoutId);
        return ReadSalesList(command);
    }

    /// <summary>Returns sale count, gross sales, commission, and seller share totals for a UTC time window.</summary>
    public (int Count, long GrossCents, long CommissionCents, long SellerShareCents) Totals(SqliteConnection connection, string fromUtc, string toUtcExclusive)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*), IFNULL(SUM(SalePriceCents), 0), IFNULL(SUM(CommissionCents), 0), IFNULL(SUM(SellerShareCents), 0) " +
            "FROM Sales WHERE SoldAt >= $fromUtc AND SoldAt < $toUtc;";

        command.Parameters.AddWithValue("$fromUtc", fromUtc);
        command.Parameters.AddWithValue("$toUtc", toUtcExclusive);

        using SqliteDataReader reader = command.ExecuteReader();
        reader.Read();
        int count = reader.GetInt32(0);
        long gross = reader.GetInt64(1);
        long commission = reader.GetInt64(2);
        long sellerShare = reader.GetInt64(3);
        return (count, gross, commission, sellerShare);
    }

    /// <summary>Returns the sum of unpaid positive seller shares (for all sellers or one seller).</summary>
    public long TotalUnpaidCents(SqliteConnection connection, long? sellerId = null)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT IFNULL(SUM(sa.SellerShareCents), 0) " +
            "FROM Sales sa " +
            "JOIN Items i ON i.ItemId = sa.ItemId " +
            "LEFT JOIN PayoutLines pl ON pl.SaleId = sa.SaleId " +
            "WHERE " + UnpaidCondition + " AND ($sellerId IS NULL OR i.SellerId = $sellerId);";

        command.Parameters.AddWithValue("$sellerId", SqlHelpers.ToDbValue(sellerId));
        return SqlHelpers.ReadLongScalar(command);
    }

    private static List<SaleRecord> ReadSalesList(SqliteCommand command)
    {
        List<SaleRecord> results = new List<SaleRecord>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapSale(reader));
        }

        return results;
    }

    private static SaleRecord MapSale(SqliteDataReader reader)
    {
        SaleRecord sale = new SaleRecord();
        sale.SaleId = reader.GetInt64(reader.GetOrdinal("SaleId"));
        sale.SoldAtUtc = SqlHelpers.ReadUtcDateTime(reader, "SoldAt");
        sale.ItemId = reader.GetInt64(reader.GetOrdinal("ItemId"));
        sale.ItemCode = reader.GetString(reader.GetOrdinal("ItemCode"));
        sale.ItemName = reader.GetString(reader.GetOrdinal("ItemName"));
        sale.SellerId = reader.GetInt64(reader.GetOrdinal("SellerId"));
        sale.SellerName = reader.GetString(reader.GetOrdinal("SellerName"));
        sale.SalePriceCents = reader.GetInt64(reader.GetOrdinal("SalePriceCents"));
        sale.CommissionBasisPoints = reader.GetInt32(reader.GetOrdinal("CommissionBasisPoints"));
        sale.CommissionCents = reader.GetInt64(reader.GetOrdinal("CommissionCents"));
        sale.SellerShareCents = reader.GetInt64(reader.GetOrdinal("SellerShareCents"));
        sale.PayoutId = SqlHelpers.ReadNullableLong(reader, "PayoutId");
        return sale;
    }
}
