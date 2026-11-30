using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>Data sent from the Sales screen when the user confirms a sale.</summary>
public sealed class SaleRequest
{
    public long ItemId { get; init; }
    public long SalePriceCents { get; init; }
    public int ExpectedCommissionBasisPoints { get; init; }
}

/// <summary>Business rules for recording consignment sales and viewing sales history.</summary>
public sealed class SaleService
{
    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly ItemRepository _items = new ItemRepository();
    private readonly SaleRepository _sales = new SaleRepository();

    public SaleService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    /// <summary>Calculates preview amounts using the item's commission rate.</summary>
    public static SaleAmounts Preview(Item item, long salePriceCents)
    {
        return SaleCalculator.Calculate(salePriceCents, item.CommissionBasisPoints);
    }

    /// <summary>
    /// Saves the sale and changes the item's status to Sold in ONE SQLite transaction.
    /// If any check or write fails, the transaction rolls back automatically so nothing partial is saved.
    /// </summary>
    public SaleRecord RecordSale(SaleRequest request)
    {
        using SqliteConnection connection = _db.OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

        // Step 1: Load the item inside the transaction and make sure it is still Available.
        Item? item = _items.GetById(connection, transaction, request.ItemId);
        if (item == null)
        {
            throw new SaleConflictException("The selected item no longer exists.");
        }

        if (item.Status != ItemStatus.Available)
        {
            if (item.Status == ItemStatus.Sold)
            {
                throw new SaleConflictException($"Item {item.ItemCode} has already been sold. No new sale was recorded.");
            }

            throw new SaleConflictException($"Item {item.ItemCode} is {item.Status} and cannot be sold.");
        }

        // Step 2: Check that the item's commission rate did not change after the preview was shown.
        if (item.CommissionBasisPoints != request.ExpectedCommissionBasisPoints)
        {
            throw new SaleConflictException(
                $"The commission rate for item {item.ItemCode} changed to {Money.FormatRate(item.CommissionBasisPoints)} after the preview was shown. Review the updated preview and confirm again.");
        }

        // Step 3: Calculate store commission and seller share in integer cents.
        SaleAmounts amounts = SaleCalculator.Calculate(request.SalePriceCents, item.CommissionBasisPoints);
        DateTimeOffset now = _clock.GetUtcNow();

        // Step 4: Insert the Sale record.
        long saleId;
        try
        {
            saleId = _sales.Insert(connection, transaction, item.ItemId, amounts, now);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new SaleConflictException($"Item {item.ItemCode} has already been sold. No new sale was recorded.");
        }

        // Step 5: Mark the Item as Sold inside the same transaction.
        int updatedItems = _items.ChangeStatusFromAvailable(connection, transaction, item.ItemId, ItemStatus.Sold, now);
        if (updatedItems != 1)
        {
            throw new SaleConflictException($"Item {item.ItemCode} is no longer available. No sale was recorded.");
        }

        // Step 6: Read back the saved sale and commit both writes together.
        SaleRecord? savedSale = _sales.GetById(connection, transaction, saleId);
        if (savedSale == null)
        {
            throw new InvalidOperationException("The sale could not be read back after saving.");
        }

        transaction.Commit();
        return savedSale;
    }

    /// <summary>Searches sales history by inclusive local calendar dates, seller, and item code/name.</summary>
    public List<SaleRecord> Search(SaleFilter filter)
    {
        string? fromUtc = null;
        string? toUtc = null;
        TimeZoneInfo zone = _clock.LocalTimeZone;

        if (filter.From.HasValue && filter.To.HasValue)
        {
            if (filter.To.Value < filter.From.Value)
            {
                throw new BusinessRuleException("The 'To' date must be on or after the 'From' date.");
            }

            (fromUtc, toUtc) = DbTime.ToUtcBounds(filter.From.Value, filter.To.Value, zone);
        }
        else if (filter.From.HasValue)
        {
            fromUtc = DbTime.ToUtcBounds(filter.From.Value, filter.From.Value, zone).FromUtc;
        }
        else if (filter.To.HasValue)
        {
            toUtc = DbTime.ToUtcBounds(filter.To.Value, filter.To.Value, zone).ToUtcExclusive;
        }

        using SqliteConnection connection = _db.OpenConnection();
        return _sales.Search(connection, fromUtc, toUtc, filter.SellerId, filter.ItemText);
    }

    public long CountSalesForItem(long itemId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _sales.CountForItem(connection, itemId);
    }

    public SaleRecord? GetSale(long saleId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _sales.GetById(connection, null, saleId);
    }
}
