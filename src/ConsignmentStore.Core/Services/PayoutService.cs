using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>Data sent from the Payouts screen when the user confirms a payout.</summary>
public sealed class PayoutRequest
{
    public long SellerId { get; init; }
    public IReadOnlyCollection<long> ExpectedSaleIds { get; init; } = Array.Empty<long>();
    public long ExpectedTotalCents { get; init; }
    public string PaymentMethod { get; init; } = string.Empty;
    public string? ReferenceOrNote { get; init; }
}

/// <summary>Business rules for viewing unpaid seller balances and recording payouts.</summary>
public sealed class PayoutService
{
    public const int MaxPaymentMethodLength = 40;
    public const int MaxReferenceLength = 500;

    public static readonly IReadOnlyList<string> PaymentMethods = new[]
    {
        "Cash", "Check", "Bank Transfer", "Zelle", "Venmo", "PayPal", "Store Credit", "Other",
    };

    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly SellerRepository _sellers = new SellerRepository();
    private readonly SaleRepository _sales = new SaleRepository();
    private readonly PayoutRepository _payouts = new PayoutRepository();

    public PayoutService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    /// <summary>Returns all sellers who have unpaid balances (including inactive sellers).</summary>
    public List<SellerBalance> GetSellersWithBalances()
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _payouts.GetSellerBalances(connection);
    }

    /// <summary>Builds a preview of all currently unpaid positive-share sales for one seller.</summary>
    public PayoutPreview GetPreview(long sellerId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return BuildPreview(connection, null, sellerId);
    }

    /// <summary>
    /// Records one payout covering every currently unpaid positive-share sale for the seller,
    /// inside ONE SQLite transaction.
    /// If the eligible sales changed since the preview, nothing is saved and the refreshed preview is returned.
    /// </summary>
    public PayoutRecord RecordPayout(PayoutRequest request)
    {
        // Step 1: Validate payment method and optional note.
        string method = (request.PaymentMethod ?? string.Empty).Trim();
        string? note = string.IsNullOrWhiteSpace(request.ReferenceOrNote) ? null : request.ReferenceOrNote.Trim();

        if (method.Length == 0)
        {
            throw new BusinessRuleException("Select a payment method.", nameof(PayoutRequest.PaymentMethod));
        }

        if (method.Length > MaxPaymentMethodLength)
        {
            throw new BusinessRuleException($"The payment method can be at most {MaxPaymentMethodLength} characters.", nameof(PayoutRequest.PaymentMethod));
        }

        if (note != null && note.Length > MaxReferenceLength)
        {
            throw new BusinessRuleException($"The reference or note can be at most {MaxReferenceLength} characters.", nameof(PayoutRequest.ReferenceOrNote));
        }

        using SqliteConnection connection = _db.OpenConnection();
        using SqliteTransaction transaction = connection.BeginTransaction(deferred: false);

        // Step 2: Re-load the seller's currently unpaid sales inside the transaction.
        PayoutPreview currentPreview = BuildPreview(connection, transaction, request.SellerId);
        if (!currentPreview.HasAmountDue && request.ExpectedSaleIds.Count == 0)
        {
            throw new BusinessRuleException($"{currentPreview.SellerName} has no unpaid sales. A payout must be greater than $0.00.");
        }

        // Step 3: Verify the eligible sales still match what the user confirmed.
        bool sameCount = currentPreview.SaleIds.Count == request.ExpectedSaleIds.Count;
        bool sameIds = sameCount && new HashSet<long>(currentPreview.SaleIds).SetEquals(request.ExpectedSaleIds);
        if (!sameIds || currentPreview.TotalCents != request.ExpectedTotalCents)
        {
            throw new PayoutPreviewChangedException(currentPreview);
        }

        if (currentPreview.TotalCents <= 0)
        {
            throw new BusinessRuleException("A payout must be greater than $0.00.");
        }

        // Step 4: Insert the Payout header and one PayoutLines row for each included sale.
        long payoutId;
        try
        {
            payoutId = _payouts.InsertPayout(
                connection,
                transaction,
                request.SellerId,
                currentPreview.TotalCents,
                method,
                note,
                _clock.GetUtcNow());

            foreach (long saleId in currentPreview.SaleIds)
            {
                _payouts.InsertLine(connection, transaction, payoutId, saleId);
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            transaction.Rollback();
            throw new PayoutPreviewChangedException(BuildPreview(connection, null, request.SellerId));
        }

        // Step 5: Verify inside the transaction that all linked sales belong to the seller and sum to TotalAmountCents.
        var integrity = _payouts.GetIntegrity(connection, transaction, payoutId);
        if (integrity.LineCount != currentPreview.SaleIds.Count
            || integrity.MatchingLineCount != integrity.LineCount
            || integrity.MatchingShareCents != integrity.PayoutTotalCents
            || integrity.PayoutTotalCents != currentPreview.TotalCents)
        {
            throw new InvalidOperationException(
                "Payout verification failed: the linked sales do not all belong to the seller or do not add up to the payout total. Nothing was saved.");
        }

        // Step 6: Read back the saved payout and commit the transaction.
        PayoutRecord? savedPayout = _payouts.GetById(connection, transaction, payoutId);
        if (savedPayout == null)
        {
            throw new InvalidOperationException("The payout could not be read back after saving.");
        }

        transaction.Commit();
        return savedPayout;
    }

    public List<PayoutRecord> GetPayoutHistory(long? sellerId = null)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _payouts.Search(connection, null, null, sellerId);
    }

    public List<SaleRecord> GetSalesForPayout(long payoutId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _sales.GetForPayout(connection, payoutId);
    }

    public long CountPayouts(long? sellerId = null)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _payouts.Count(connection, sellerId);
    }

    private PayoutPreview BuildPreview(SqliteConnection connection, SqliteTransaction? transaction, long sellerId)
    {
        Seller? seller = _sellers.GetById(connection, transaction, sellerId);
        if (seller == null)
        {
            throw new BusinessRuleException("The selected seller no longer exists.");
        }

        List<SaleRecord> unpaidSales = _sales.GetUnpaid(connection, transaction, sellerId);
        long totalCents = 0;
        foreach (SaleRecord sale in unpaidSales)
        {
            totalCents += sale.SellerShareCents;
        }

        return new PayoutPreview
        {
            SellerId = seller.SellerId,
            SellerName = seller.FullName,
            SellerIsActive = seller.IsActive,
            Sales = unpaidSales,
            TotalCents = totalCents,
        };
    }
}
