using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>Runs parameterized SQL queries against the Items table.</summary>
public sealed class ItemRepository
{
    private const string BaseSelectSql =
        "SELECT i.ItemId, i.ItemCode, i.Name, i.Category, i.Condition, i.SellerId, s.FullName AS SellerName, " +
        "s.IsActive AS SellerIsActive, i.AskingPriceCents, i.CommissionBasisPoints, i.Status, i.CreatedAt, " +
        "i.UpdatedAt, sa.SaleId, sa.SalePriceCents, sa.SoldAt " +
        "FROM Items i " +
        "JOIN Sellers s ON s.SellerId = i.SellerId " +
        "LEFT JOIN Sales sa ON sa.ItemId = i.ItemId";

    public long Insert(SqliteConnection connection, SqliteTransaction? transaction, ItemInput input, DateTimeOffset createdAt)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "INSERT INTO Items (SellerId, ItemCode, Name, Category, Condition, AskingPriceCents, CommissionBasisPoints, Status, CreatedAt) " +
            "VALUES ($sellerId, $code, $name, $category, $condition, $priceCents, $commissionBp, 'Available', $createdAt) " +
            "RETURNING ItemId;";

        command.Parameters.AddWithValue("$sellerId", input.SellerId);
        command.Parameters.AddWithValue("$code", input.ItemCode);
        command.Parameters.AddWithValue("$name", input.Name);
        command.Parameters.AddWithValue("$category", input.Category);
        command.Parameters.AddWithValue("$condition", input.Condition);
        command.Parameters.AddWithValue("$priceCents", input.AskingPriceCents);
        command.Parameters.AddWithValue("$commissionBp", input.CommissionBasisPoints);
        command.Parameters.AddWithValue("$createdAt", DbTime.ToDb(createdAt));

        return SqlHelpers.ReadLongScalar(command);
    }

    /// <summary>Updates an Available item. The seller column is never updated.</summary>
    public int UpdateAvailable(SqliteConnection connection, SqliteTransaction? transaction, long itemId, ItemInput input, DateTimeOffset updatedAt)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "UPDATE Items " +
            "SET ItemCode = $code, Name = $name, Category = $category, Condition = $condition, " +
            "    AskingPriceCents = $priceCents, CommissionBasisPoints = $commissionBp, UpdatedAt = $updatedAt " +
            "WHERE ItemId = $id AND Status = 'Available';";

        command.Parameters.AddWithValue("$id", itemId);
        command.Parameters.AddWithValue("$code", input.ItemCode);
        command.Parameters.AddWithValue("$name", input.Name);
        command.Parameters.AddWithValue("$category", input.Category);
        command.Parameters.AddWithValue("$condition", input.Condition);
        command.Parameters.AddWithValue("$priceCents", input.AskingPriceCents);
        command.Parameters.AddWithValue("$commissionBp", input.CommissionBasisPoints);
        command.Parameters.AddWithValue("$updatedAt", DbTime.ToDb(updatedAt));

        return command.ExecuteNonQuery();
    }

    /// <summary>Changes an Available item to Sold or Withdrawn. Returns 0 if it is no longer Available.</summary>
    public int ChangeStatusFromAvailable(SqliteConnection connection, SqliteTransaction? transaction, long itemId, ItemStatus newStatus, DateTimeOffset updatedAt)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "UPDATE Items SET Status = $status, UpdatedAt = $updatedAt " +
            "WHERE ItemId = $id AND Status = 'Available';";

        command.Parameters.AddWithValue("$id", itemId);
        command.Parameters.AddWithValue("$status", newStatus.ToString());
        command.Parameters.AddWithValue("$updatedAt", DbTime.ToDb(updatedAt));

        return command.ExecuteNonQuery();
    }

    public Item? GetById(SqliteConnection connection, SqliteTransaction? transaction, long itemId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = BaseSelectSql + " WHERE i.ItemId = $id;";
        command.Parameters.AddWithValue("$id", itemId);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapItem(reader);
        }

        return null;
    }

    /// <summary>Finds an item by exact code, ignoring uppercase/lowercase differences.</summary>
    public Item? GetByCode(SqliteConnection connection, SqliteTransaction? transaction, string itemCode)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = BaseSelectSql + " WHERE i.ItemCode = $code COLLATE NOCASE;";
        command.Parameters.AddWithValue("$code", itemCode.Trim());

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapItem(reader);
        }

        return null;
    }

    public bool CodeExists(SqliteConnection connection, SqliteTransaction? transaction, string itemCode, long? excludingItemId)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText =
            "SELECT COUNT(*) FROM Items " +
            "WHERE ItemCode = $code COLLATE NOCASE AND ($excludeId IS NULL OR ItemId <> $excludeId);";

        command.Parameters.AddWithValue("$code", itemCode.Trim());
        command.Parameters.AddWithValue("$excludeId", SqlHelpers.ToDbValue(excludingItemId));

        return SqlHelpers.ReadLongScalar(command) > 0;
    }

    public List<Item> Search(SqliteConnection connection, ItemFilter filter)
    {
        using SqliteCommand command = connection.CreateCommand();
        List<string> conditions = new List<string>();

        string text = (filter.SearchText ?? string.Empty).Trim();
        if (text.Length > 0)
        {
            conditions.Add("(i.ItemCode LIKE $like ESCAPE '\\' OR i.Name LIKE $like ESCAPE '\\')");
            command.Parameters.AddWithValue("$like", SqlHelpers.BuildContainsPattern(text));
        }

        if (filter.SellerId.HasValue)
        {
            conditions.Add("i.SellerId = $sellerId");
            command.Parameters.AddWithValue("$sellerId", filter.SellerId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            conditions.Add("i.Category = $category COLLATE NOCASE");
            command.Parameters.AddWithValue("$category", filter.Category.Trim());
        }

        if (filter.Status.HasValue)
        {
            conditions.Add("i.Status = $status");
            command.Parameters.AddWithValue("$status", filter.Status.Value.ToString());
        }

        string sql = BaseSelectSql;
        if (conditions.Count > 0)
        {
            sql += " WHERE " + string.Join(" AND ", conditions);
        }

        sql += " ORDER BY i.CreatedAt DESC, i.ItemId DESC;";
        command.CommandText = sql;

        List<Item> results = new List<Item>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapItem(reader));
        }

        return results;
    }

    public List<string> GetCategories(SqliteConnection connection)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT DISTINCT Category FROM Items ORDER BY Category COLLATE NOCASE;";

        List<string> categories = new List<string>();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            string category = reader.GetString(0);
            if (!categories.Contains(category, StringComparer.OrdinalIgnoreCase))
            {
                categories.Add(category);
            }
        }

        return categories;
    }

    public long CountByStatus(SqliteConnection connection, ItemStatus status)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Items WHERE Status = $status;";
        command.Parameters.AddWithValue("$status", status.ToString());
        return SqlHelpers.ReadLongScalar(command);
    }

    private static Item MapItem(SqliteDataReader reader)
    {
        Item item = new Item();
        item.ItemId = reader.GetInt64(reader.GetOrdinal("ItemId"));
        item.ItemCode = reader.GetString(reader.GetOrdinal("ItemCode"));
        item.Name = reader.GetString(reader.GetOrdinal("Name"));
        item.Category = reader.GetString(reader.GetOrdinal("Category"));
        item.Condition = reader.GetString(reader.GetOrdinal("Condition"));
        item.SellerId = reader.GetInt64(reader.GetOrdinal("SellerId"));
        item.SellerName = reader.GetString(reader.GetOrdinal("SellerName"));
        item.SellerIsActive = reader.GetInt64(reader.GetOrdinal("SellerIsActive")) == 1;
        item.AskingPriceCents = reader.GetInt64(reader.GetOrdinal("AskingPriceCents"));
        item.CommissionBasisPoints = reader.GetInt32(reader.GetOrdinal("CommissionBasisPoints"));
        item.Status = Enum.Parse<ItemStatus>(reader.GetString(reader.GetOrdinal("Status")));
        item.CreatedAtUtc = SqlHelpers.ReadUtcDateTime(reader, "CreatedAt");
        item.UpdatedAtUtc = SqlHelpers.ReadNullableUtcDateTime(reader, "UpdatedAt");
        item.SaleId = SqlHelpers.ReadNullableLong(reader, "SaleId");
        item.SalePriceCents = SqlHelpers.ReadNullableLong(reader, "SalePriceCents");
        item.SoldAtUtc = SqlHelpers.ReadNullableUtcDateTime(reader, "SoldAt");
        return item;
    }
}
