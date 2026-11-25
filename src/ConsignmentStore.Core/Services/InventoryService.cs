using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>Listing, editing and withdrawing inventory items.</summary>
public sealed class InventoryService
{
    public const int MaxCodeLength = 40;
    public const int MaxNameLength = 120;
    public const int MaxCategoryLength = 60;
    public const int MaxConditionLength = 40;

    public static readonly IReadOnlyList<string> StandardConditions = ["New", "Like New", "Very Good", "Good", "Fair", "Poor"];

    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly ItemRepository _items = new();
    private readonly SellerRepository _sellers = new();

    public InventoryService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public List<Item> Search(ItemFilter filter)
    {
        using var connection = _db.OpenConnection();
        return _items.Search(connection, filter);
    }

    public List<Item> GetAvailableItems(string? searchText = null) =>
        Search(new ItemFilter { SearchText = searchText, Status = ItemStatus.Available });

    public List<string> GetCategories()
    {
        using var connection = _db.OpenConnection();
        return _items.GetCategories(connection);
    }

    public Item GetItem(long itemId)
    {
        using var connection = _db.OpenConnection();
        return _items.GetById(connection, null, itemId)
            ?? throw new BusinessRuleException("The selected item no longer exists.");
    }

    public Item? FindByCode(string itemCode)
    {
        if (string.IsNullOrWhiteSpace(itemCode))
        {
            return null;
        }

        using var connection = _db.OpenConnection();
        return _items.GetByCode(connection, null, itemCode);
    }

    /// <summary>The commission rate to prefill for a new listing: the seller's current default.</summary>
    public int GetDefaultRateForSeller(long sellerId)
    {
        using var connection = _db.OpenConnection();
        Seller seller = _sellers.GetById(connection, null, sellerId)
            ?? throw new BusinessRuleException("The selected seller no longer exists.");
        return seller.DefaultCommissionBasisPoints;
    }

    /// <summary>Lists a new item. The seller must exist and be active; the item code must be unique (any letter case).</summary>
    public long AddItem(ItemInput input)
    {
        ItemInput clean = Validate(input);
        using var connection = _db.OpenConnection();
        using var transaction = connection.BeginTransaction();

        Seller seller = _sellers.GetById(connection, transaction, clean.SellerId)
            ?? throw new BusinessRuleException("Select a seller for this item.", nameof(ItemInput.SellerId));
        if (!seller.IsActive)
        {
            throw new BusinessRuleException($"{seller.FullName} is inactive and cannot receive new listings. Reactivate the seller first.",
                nameof(ItemInput.SellerId));
        }

        EnsureCodeIsFree(connection, transaction, clean.ItemCode, null);
        long itemId;
        try
        {
            itemId = _items.Insert(connection, transaction, clean, _clock.GetUtcNow());
        }
        catch (SqliteException ex) when (SqlHelpers.IsUniqueConstraint(ex))
        {
            throw DuplicateCode(clean.ItemCode);
        }

        transaction.Commit();
        return itemId;
    }

    /// <summary>
    /// Edits an Available item (code, name, category, condition, asking price, commission rate).
    /// The seller is fixed after listing; sold and withdrawn items cannot be edited.
    /// </summary>
    public void UpdateItem(long itemId, ItemInput input)
    {
        using var connection = _db.OpenConnection();
        using var transaction = connection.BeginTransaction();

        Item existing = _items.GetById(connection, transaction, itemId)
            ?? throw new BusinessRuleException("The selected item no longer exists.");
        if (existing.Status != ItemStatus.Available)
        {
            throw new BusinessRuleException($"Item {existing.ItemCode} is {existing.Status} and can no longer be edited.");
        }

        if (input.SellerId != 0 && input.SellerId != existing.SellerId)
        {
            throw new BusinessRuleException("The seller of a listed item cannot be changed.", nameof(ItemInput.SellerId));
        }

        input.SellerId = existing.SellerId;
        ItemInput clean = Validate(input);
        EnsureCodeIsFree(connection, transaction, clean.ItemCode, itemId);
        try
        {
            if (_items.UpdateAvailable(connection, transaction, itemId, clean, _clock.GetUtcNow()) != 1)
            {
                throw new BusinessRuleException($"Item {existing.ItemCode} is no longer available and cannot be edited.");
            }
        }
        catch (SqliteException ex) when (SqlHelpers.IsUniqueConstraint(ex))
        {
            throw DuplicateCode(clean.ItemCode);
        }

        transaction.Commit();
    }

    /// <summary>Withdraws an Available item (it can no longer be sold). History is preserved.</summary>
    public void WithdrawItem(long itemId)
    {
        using var connection = _db.OpenConnection();
        using var transaction = connection.BeginTransaction();
        Item existing = _items.GetById(connection, transaction, itemId)
            ?? throw new BusinessRuleException("The selected item no longer exists.");
        if (existing.Status != ItemStatus.Available
            || _items.ChangeStatusFromAvailable(connection, transaction, itemId, ItemStatus.Withdrawn, _clock.GetUtcNow()) != 1)
        {
            throw new BusinessRuleException($"Item {existing.ItemCode} is {existing.Status} and cannot be withdrawn.");
        }

        transaction.Commit();
    }

    public static ItemInput Validate(ItemInput input)
    {
        string code = (input.ItemCode ?? string.Empty).Trim();
        string name = (input.Name ?? string.Empty).Trim();
        string category = (input.Category ?? string.Empty).Trim();
        string condition = (input.Condition ?? string.Empty).Trim();

        if (code.Length == 0)
        {
            throw new BusinessRuleException("Enter an item code.", nameof(ItemInput.ItemCode));
        }

        if (code.Length > MaxCodeLength)
        {
            throw new BusinessRuleException($"The item code can be at most {MaxCodeLength} characters.", nameof(ItemInput.ItemCode));
        }

        if (input.SellerId <= 0)
        {
            throw new BusinessRuleException("Select a seller for this item.", nameof(ItemInput.SellerId));
        }

        if (name.Length == 0)
        {
            throw new BusinessRuleException("Enter the item name.", nameof(ItemInput.Name));
        }

        if (name.Length > MaxNameLength)
        {
            throw new BusinessRuleException($"The item name can be at most {MaxNameLength} characters.", nameof(ItemInput.Name));
        }

        if (category.Length == 0)
        {
            throw new BusinessRuleException("Enter a category.", nameof(ItemInput.Category));
        }

        if (category.Length > MaxCategoryLength)
        {
            throw new BusinessRuleException($"The category can be at most {MaxCategoryLength} characters.", nameof(ItemInput.Category));
        }

        if (condition.Length == 0)
        {
            throw new BusinessRuleException("Enter the item condition.", nameof(ItemInput.Condition));
        }

        if (condition.Length > MaxConditionLength)
        {
            throw new BusinessRuleException($"The condition can be at most {MaxConditionLength} characters.", nameof(ItemInput.Condition));
        }

        if (!Money.IsValidPriceCents(input.AskingPriceCents))
        {
            throw new BusinessRuleException(
                $"The asking price must be greater than $0.00 and no more than {Money.Format(Money.MaxPriceCents)}.", nameof(ItemInput.AskingPriceCents));
        }

        if (!Money.IsValidBasisPoints(input.CommissionBasisPoints))
        {
            throw new BusinessRuleException("The commission rate must be between 0% and 100%.", nameof(ItemInput.CommissionBasisPoints));
        }

        return new ItemInput
        {
            ItemCode = code,
            SellerId = input.SellerId,
            Name = name,
            Category = category,
            Condition = condition,
            AskingPriceCents = input.AskingPriceCents,
            CommissionBasisPoints = input.CommissionBasisPoints,
        };
    }

    private void EnsureCodeIsFree(SqliteConnection connection, SqliteTransaction transaction, string code, long? excludingItemId)
    {
        if (_items.CodeExists(connection, transaction, code, excludingItemId))
        {
            throw DuplicateCode(code);
        }
    }

    private static BusinessRuleException DuplicateCode(string code) =>
        new($"Item code '{code}' is already in use (item codes are not case-sensitive). Enter a different code.", nameof(ItemInput.ItemCode));
}
