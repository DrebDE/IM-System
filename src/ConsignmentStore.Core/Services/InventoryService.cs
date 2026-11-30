using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>Business rules for listing, editing, searching, and withdrawing inventory items.</summary>
public sealed class InventoryService
{
    public const int MaxCodeLength = 40;
    public const int MaxNameLength = 120;
    public const int MaxCategoryLength = 60;
    public const int MaxConditionLength = 40;

    public static readonly IReadOnlyList<string> StandardConditions = new[]
    {
        "New", "Like New", "Very Good", "Good", "Fair", "Poor",
    };

    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly ItemRepository _items = new ItemRepository();
    private readonly SellerRepository _sellers = new SellerRepository();

    public InventoryService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public List<Item> Search(ItemFilter filter)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _items.Search(connection, filter);
    }

    public List<Item> GetAvailableItems(string? searchText = null)
    {
        ItemFilter filter = new ItemFilter();
        filter.SearchText = searchText;
        filter.Status = ItemStatus.Available;
        return Search(filter);
    }

    public List<string> GetCategories()
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _items.GetCategories(connection);
    }

    public Item GetItem(long itemId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        Item? item = _items.GetById(connection, null, itemId);
        if (item == null)
        {
            throw new BusinessRuleException("The selected item no longer exists.");
        }

        return item;
    }

    public Item? FindByCode(string itemCode)
    {
        if (string.IsNullOrWhiteSpace(itemCode))
        {
            return null;
        }

        using SqliteConnection connection = _db.OpenConnection();
        return _items.GetByCode(connection, null, itemCode);
    }

    /// <summary>Gets the seller's default commission rate to prefill a new listing.</summary>
    public int GetDefaultRateForSeller(long sellerId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        Seller? seller = _sellers.GetById(connection, null, sellerId);
        if (seller == null)
        {
            throw new BusinessRuleException("The selected seller no longer exists.");
        }

        return seller.DefaultCommissionBasisPoints;
    }

    /// <summary>Adds a new Available item. Seller must be active and ItemCode must be unique (case-insensitive).</summary>
    public long AddItem(ItemInput input)
    {
        ItemInput clean = Validate(input);

        using SqliteConnection connection = _db.OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

        // Step 1: Verify the seller exists and is active.
        Seller? seller = _sellers.GetById(connection, transaction, clean.SellerId);
        if (seller == null)
        {
            throw new BusinessRuleException("Select a seller for this item.", nameof(ItemInput.SellerId));
        }

        if (!seller.IsActive)
        {
            throw new BusinessRuleException(
                $"{seller.FullName} is inactive and cannot receive new listings. Reactivate the seller first.",
                nameof(ItemInput.SellerId));
        }

        // Step 2: Check that no other item already uses this ItemCode.
        if (_items.CodeExists(connection, transaction, clean.ItemCode, null))
        {
            throw DuplicateCodeException(clean.ItemCode);
        }

        // Step 3: Insert the new item and commit.
        long itemId;
        try
        {
            itemId = _items.Insert(connection, transaction, clean, _clock.GetUtcNow());
        }
        catch (SqliteException ex) when (SqlHelpers.IsUniqueConstraintError(ex))
        {
            throw DuplicateCodeException(clean.ItemCode);
        }

        transaction.Commit();
        return itemId;
    }

    /// <summary>Edits an Available item. Seller stays fixed and Sold/Withdrawn items cannot be edited.</summary>
    public void UpdateItem(long itemId, ItemInput input)
    {
        using SqliteConnection connection = _db.OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

        Item? existing = _items.GetById(connection, transaction, itemId);
        if (existing == null)
        {
            throw new BusinessRuleException("The selected item no longer exists.");
        }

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

        if (_items.CodeExists(connection, transaction, clean.ItemCode, itemId))
        {
            throw DuplicateCodeException(clean.ItemCode);
        }

        try
        {
            int rowsUpdated = _items.UpdateAvailable(connection, transaction, itemId, clean, _clock.GetUtcNow());
            if (rowsUpdated != 1)
            {
                throw new BusinessRuleException($"Item {existing.ItemCode} is no longer available and cannot be edited.");
            }
        }
        catch (SqliteException ex) when (SqlHelpers.IsUniqueConstraintError(ex))
        {
            throw DuplicateCodeException(clean.ItemCode);
        }

        transaction.Commit();
    }

    /// <summary>Marks an Available item as Withdrawn so it cannot be sold while keeping its record.</summary>
    public void WithdrawItem(long itemId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

        Item? existing = _items.GetById(connection, transaction, itemId);
        if (existing == null)
        {
            throw new BusinessRuleException("The selected item no longer exists.");
        }

        if (existing.Status != ItemStatus.Available)
        {
            throw new BusinessRuleException($"Item {existing.ItemCode} is {existing.Status} and cannot be withdrawn.");
        }

        int rowsUpdated = _items.ChangeStatusFromAvailable(connection, transaction, itemId, ItemStatus.Withdrawn, _clock.GetUtcNow());
        if (rowsUpdated != 1)
        {
            throw new BusinessRuleException($"Item {existing.ItemCode} is no longer available and cannot be withdrawn.");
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
                $"The asking price must be greater than $0.00 and no more than {Money.Format(Money.MaxPriceCents)}.",
                nameof(ItemInput.AskingPriceCents));
        }

        if (!Money.IsValidBasisPoints(input.CommissionBasisPoints))
        {
            throw new BusinessRuleException("The commission rate must be between 0% and 100%.", nameof(ItemInput.CommissionBasisPoints));
        }

        ItemInput clean = new ItemInput();
        clean.ItemCode = code;
        clean.SellerId = input.SellerId;
        clean.Name = name;
        clean.Category = category;
        clean.Condition = condition;
        clean.AskingPriceCents = input.AskingPriceCents;
        clean.CommissionBasisPoints = input.CommissionBasisPoints;
        return clean;
    }

    private static BusinessRuleException DuplicateCodeException(string code)
    {
        return new BusinessRuleException(
            $"Item code '{code}' is already in use (item codes are not case-sensitive). Enter a different code.",
            nameof(ItemInput.ItemCode));
    }
}
