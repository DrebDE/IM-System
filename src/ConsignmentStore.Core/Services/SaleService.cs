using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>What the sales form showed the user when they confirmed the sale.</summary>
public sealed class SaleRequest
{
    public long ItemId { get; init; }
    public long SalePriceCents { get; init; }

    /// <summary>The item commission rate shown in the preview. The sale is rejected if the item's rate has changed since.</summary>
    public int ExpectedCommissionBasisPoints { get; init; }
}

/// <summary>Recording sales and querying sales history.</summary>
public sealed class SaleService
{
    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly ItemRepository _items = new();
    private readonly SaleRepository _sales = new();

    public SaleService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    /// <summary>Calculates the preview for selling an item at the given price using the item's own rate.</summary>
    public static SaleAmounts Preview(Item item, long salePriceCents) =>
        SaleCalculator.Calculate(salePriceCents, item.CommissionBasisPoints);

    /// <summary>
    /// Saves the sale and marks the item Sold in one transaction. Rejects the request if the item is
    /// no longer Available (prevents duplicate sales from double-clicks or stale forms) or if its
    /// commission rate changed after the preview was shown.
    /// </summary>
    public SaleRecord RecordSale(SaleRequest request)
    {
        using var connection = _db.OpenConnection();
        using var transaction = connection.BeginTransaction(deferred: false); // BEGIN IMMEDIATE: serializes writers.

        Item item = _items.GetById(connection, transaction, request.ItemId)
            ?? throw new SaleConflictException("The selected item no longer exists.");

        if (item.Status != ItemStatus.Available)
        {
            throw new SaleConflictException(item.Status == ItemStatus.Sold
                ? $"Item {item.ItemCode} has already been sold. No new sale was recorded."
                : $"Item {item.ItemCode} is {item.Status} and cannot be sold.");
        }

        if (item.CommissionBasisPoints != request.ExpectedCommissionBasisPoints)
        {
            throw new SaleConflictException(
                $"The commission rate for item {item.ItemCode} changed to {Money.FormatRate(item.CommissionBasisPoints)} after the preview was shown. Review the updated preview and confirm again.");
        }

        SaleAmounts amounts = SaleCalculator.Calculate(request.SalePriceCents, item.CommissionBasisPoints);
        DateTimeOffset now = _clock.GetUtcNow();
        long saleId;
        try
        {
            saleId = _sales.Insert(connection, transaction, item.ItemId, amounts, now);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            // UNIQUE(ItemId) or the availability trigger: the item was sold concurrently.
            throw new SaleConflictException($"Item {item.ItemCode} has already been sold. No new sale was recorded.");
        }

        if (_items.ChangeStatusFromAvailable(connection, transaction, item.ItemId, ItemStatus.Sold, now) != 1)
        {
            throw new SaleConflictException($"Item {item.ItemCode} is no longer available. No sale was recorded.");
        }

        SaleRecord saved = _sales.GetById(connection, transaction, saleId)
            ?? throw new InvalidOperationException("The sale could not be read back after saving.");
        transaction.Commit();
        return saved;
    }

    /// <summary>Sales history filtered by inclusive local dates, seller and item code/name.</summary>
    public List<SaleRecord> Search(SaleFilter filter)
    {
        string? fromUtc = null;
        string? toUtc = null;
        TimeZoneInfo zone = _clock.LocalTimeZone;
        if (filter.From is { } from && filter.To is { } to)
        {
            if (to < from)
            {
                throw new BusinessRuleException("The 'To' date must be on or after the 'From' date.");
            }

            (fromUtc, toUtc) = DbTime.ToUtcBounds(from, to, zone);
        }
        else if (filter.From is { } onlyFrom)
        {
            fromUtc = DbTime.ToUtcBounds(onlyFrom, onlyFrom, zone).FromUtc;
        }
        else if (filter.To is { } onlyTo)
        {
            toUtc = DbTime.ToUtcBounds(onlyTo, onlyTo, zone).ToUtcExclusive;
        }

        using var connection = _db.OpenConnection();
        return _sales.Search(connection, fromUtc, toUtc, filter.SellerId, filter.ItemText);
    }

    public long CountSalesForItem(long itemId)
    {
        using var connection = _db.OpenConnection();
        return _sales.CountForItem(connection, itemId);
    }

    public SaleRecord? GetSale(long saleId)
    {
        using var connection = _db.OpenConnection();
        return _sales.GetById(connection, null, saleId);
    }
}
