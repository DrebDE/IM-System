using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Data;

/// <summary>SQL for the Items table.</summary>
public sealed class ItemRepository
{
    private const string SelectColumns = """
        SELECT i.ItemId, i.ItemCode, i.Name, i.Category, i.Condition, i.SellerId, s.FullName AS SellerName,
               s.IsActive AS SellerIsActive, i.AskingPriceCents, i.CommissionBasisPoints, i.Status, i.CreatedAt,
               i.UpdatedAt, sa.SaleId, sa.SalePriceCents, sa.SoldAt
        FROM Items i
        JOIN Sellers s ON s.SellerId = i.SellerId
        LEFT JOIN Sales sa ON sa.ItemId = i.ItemId
        """;

    public long Insert(SqliteConnection connection, SqliteTransaction? transaction, ItemInput input, DateTimeOffset createdAt)
    {
        using var command = connection.Command("""
            INSERT INTO Items (SellerId, ItemCode, Name, Category, Condition, AskingPriceCents, CommissionBasisPoints, Status, CreatedAt)
            VALUES ($seller, $code, $name, $category, $condition, $price, $bp, 'Available', $createdAt)
            RETURNING ItemId;
            """, transaction)
            .With("$seller", input.SellerId)
            .With("$code", input.ItemCode)
            .With("$name", input.Name)
            .With("$category", input.Category)
            .With("$condition", input.Condition)
            .With("$price", input.AskingPriceCents)
            .With("$bp", input.CommissionBasisPoints)
            .With("$createdAt", DbTime.ToDb(createdAt));
        return command.ExecuteInt64();
    }

    /// <summary>Updates editable fields of an item that is still Available. The seller is never changed.</summary>
    public int UpdateAvailable(SqliteConnection connection, SqliteTransaction? transaction, long itemId, ItemInput input, DateTimeOffset updatedAt)
    {
        using var command = connection.Command("""
            UPDATE Items
            SET ItemCode = $code, Name = $name, Category = $category, Condition = $condition,
                AskingPriceCents = $price, CommissionBasisPoints = $bp, UpdatedAt = $updatedAt
            WHERE ItemId = $id AND Status = 'Available';
            """, transaction)
            .With("$id", itemId)
            .With("$code", input.ItemCode)
            .With("$name", input.Name)
            .With("$category", input.Category)
            .With("$condition", input.Condition)
            .With("$price", input.AskingPriceCents)
            .With("$bp", input.CommissionBasisPoints)
            .With("$updatedAt", DbTime.ToDb(updatedAt));
        return command.ExecuteNonQuery();
    }

    /// <summary>Moves an Available item to a new status. Returns 0 if the item was no longer Available.</summary>
    public int ChangeStatusFromAvailable(SqliteConnection connection, SqliteTransaction? transaction, long itemId, ItemStatus newStatus, DateTimeOffset updatedAt)
    {
        using var command = connection.Command("""
            UPDATE Items SET Status = $status, UpdatedAt = $updatedAt
            WHERE ItemId = $id AND Status = 'Available';
            """, transaction)
            .With("$id", itemId)
            .With("$status", newStatus.ToString())
            .With("$updatedAt", DbTime.ToDb(updatedAt));
        return command.ExecuteNonQuery();
    }

    public Item? GetById(SqliteConnection connection, SqliteTransaction? transaction, long itemId)
    {
        using var command = connection.Command(SelectColumns + " WHERE i.ItemId = $id;", transaction).With("$id", itemId);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    /// <summary>Finds an item by code, ignoring letter case and surrounding spaces.</summary>
    public Item? GetByCode(SqliteConnection connection, SqliteTransaction? transaction, string itemCode)
    {
        using var command = connection.Command(SelectColumns + " WHERE i.ItemCode = $code COLLATE NOCASE;", transaction)
            .With("$code", itemCode.Trim());
        using var reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public bool CodeExists(SqliteConnection connection, SqliteTransaction? transaction, string itemCode, long? excludingItemId)
    {
        using var command = connection.Command(
            "SELECT COUNT(*) FROM Items WHERE ItemCode = $code COLLATE NOCASE AND ($exclude IS NULL OR ItemId <> $exclude);", transaction)
            .With("$code", itemCode.Trim())
            .With("$exclude", excludingItemId);
        return command.ExecuteInt64() > 0;
    }

    public List<Item> Search(SqliteConnection connection, ItemFilter filter)
    {
        var where = new List<string>();
        using var command = connection.Command(string.Empty);

        string text = (filter.SearchText ?? string.Empty).Trim();
        if (text.Length > 0)
        {
            where.Add("(i.ItemCode LIKE $like ESCAPE '\\' OR i.Name LIKE $like ESCAPE '\\')");
            command.With("$like", SqlHelpers.LikeContains(text));
        }

        if (filter.SellerId is { } sellerId)
        {
            where.Add("i.SellerId = $seller");
            command.With("$seller", sellerId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            where.Add("i.Category = $category COLLATE NOCASE");
            command.With("$category", filter.Category.Trim());
        }

        if (filter.Status is { } status)
        {
            where.Add("i.Status = $status");
            command.With("$status", status.ToString());
        }

        command.CommandText = SelectColumns
            + (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : string.Empty)
            + " ORDER BY i.CreatedAt DESC, i.ItemId DESC;";

        var result = new List<Item>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Map(reader));
        }

        return result;
    }

    public List<string> GetCategories(SqliteConnection connection)
    {
        using var command = connection.Command("SELECT DISTINCT Category FROM Items ORDER BY Category COLLATE NOCASE;");
        using var reader = command.ExecuteReader();
        var result = new List<string>();
        while (reader.Read())
        {
            string category = reader.GetString(0);
            if (!result.Contains(category, StringComparer.OrdinalIgnoreCase))
            {
                result.Add(category);
            }
        }

        return result;
    }

    public long CountByStatus(SqliteConnection connection, ItemStatus status)
    {
        using var command = connection.Command("SELECT COUNT(*) FROM Items WHERE Status = $status;").With("$status", status.ToString());
        return command.ExecuteInt64();
    }

    private static Item Map(SqliteDataReader r) => new()
    {
        ItemId = r.GetInt64(r.GetOrdinal("ItemId")),
        ItemCode = r.GetString(r.GetOrdinal("ItemCode")),
        Name = r.GetString(r.GetOrdinal("Name")),
        Category = r.GetString(r.GetOrdinal("Category")),
        Condition = r.GetString(r.GetOrdinal("Condition")),
        SellerId = r.GetInt64(r.GetOrdinal("SellerId")),
        SellerName = r.GetString(r.GetOrdinal("SellerName")),
        SellerIsActive = r.GetInt64(r.GetOrdinal("SellerIsActive")) == 1,
        AskingPriceCents = r.GetInt64(r.GetOrdinal("AskingPriceCents")),
        CommissionBasisPoints = r.GetInt32(r.GetOrdinal("CommissionBasisPoints")),
        Status = Enum.Parse<ItemStatus>(r.GetString(r.GetOrdinal("Status"))),
        CreatedAtUtc = r.GetUtc("CreatedAt"),
        UpdatedAtUtc = r.GetNullableUtc("UpdatedAt"),
        SaleId = r.GetNullableInt64("SaleId"),
        SalePriceCents = r.GetNullableInt64("SalePriceCents"),
        SoldAtUtc = r.GetNullableUtc("SoldAt"),
    };
}
