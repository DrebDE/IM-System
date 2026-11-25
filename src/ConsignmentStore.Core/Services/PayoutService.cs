using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>What the payout form showed the user when they confirmed the payout.</summary>
public sealed class PayoutRequest
{
    public long SellerId { get; init; }

    /// <summary>The sale IDs listed in the confirmed preview.</summary>
    public IReadOnlyCollection<long> ExpectedSaleIds { get; init; } = [];

    /// <summary>The total shown in the confirmed preview.</summary>
    public long ExpectedTotalCents { get; init; }

    public string PaymentMethod { get; init; } = string.Empty;
    public string? ReferenceOrNote { get; init; }
}

/// <summary>Recording payouts (money paid to sellers outside the application) and payout queries.</summary>
public sealed class PayoutService
{
    public const int MaxPaymentMethodLength = 40;
    public const int MaxReferenceLength = 500;

    public static readonly IReadOnlyList<string> PaymentMethods =
        ["Cash", "Check", "Bank Transfer", "Zelle", "Venmo", "PayPal", "Store Credit", "Other"];

    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly SellerRepository _sellers = new();
    private readonly SaleRepository _sales = new();
    private readonly PayoutRepository _payouts = new();

    public PayoutService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    /// <summary>Sellers with an unpaid balance, including inactive sellers.</summary>
    public List<SellerBalance> GetSellersWithBalances()
    {
        using var connection = _db.OpenConnection();
        return _payouts.GetSellerBalances(connection);
    }

    /// <summary>All currently unpaid sales with a positive seller share for the seller, and their total.</summary>
    public PayoutPreview GetPreview(long sellerId)
    {
        using var connection = _db.OpenConnection();
        return BuildPreview(connection, null, sellerId);
    }

    /// <summary>
    /// Records one payout covering every currently unpaid sale (positive seller share) for the seller.
    /// Runs in a single transaction: if the eligible sales differ from the confirmed preview, nothing is
    /// written and <see cref="PayoutPreviewChangedException"/> carries the refreshed preview. Before commit
    /// the payout is verified: every line belongs to the seller and the shares add up to the total.
    /// </summary>
    public PayoutRecord RecordPayout(PayoutRequest request)
    {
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

        if (note is { Length: > MaxReferenceLength })
        {
            throw new BusinessRuleException($"The reference or note can be at most {MaxReferenceLength} characters.", nameof(PayoutRequest.ReferenceOrNote));
        }

        using var connection = _db.OpenConnection();
        using var transaction = connection.BeginTransaction(deferred: false); // BEGIN IMMEDIATE: serializes writers.

        PayoutPreview current = BuildPreview(connection, transaction, request.SellerId);
        if (!current.HasAmountDue && request.ExpectedSaleIds.Count == 0)
        {
            throw new BusinessRuleException($"{current.SellerName} has no unpaid sales. A payout must be greater than $0.00.");
        }

        bool sameSales = current.SaleIds.Count == request.ExpectedSaleIds.Count
            && current.SaleIds.ToHashSet().SetEquals(request.ExpectedSaleIds);
        if (!sameSales || current.TotalCents != request.ExpectedTotalCents)
        {
            throw new PayoutPreviewChangedException(current);
        }

        if (current.TotalCents <= 0)
        {
            throw new BusinessRuleException("A payout must be greater than $0.00.");
        }

        long payoutId;
        try
        {
            payoutId = _payouts.InsertPayout(connection, transaction, request.SellerId, current.TotalCents, method, note, _clock.GetUtcNow());
            foreach (long saleId in current.SaleIds)
            {
                _payouts.InsertLine(connection, transaction, payoutId, saleId);
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            // UNIQUE(SaleId) or the seller-match trigger: a sale was paid concurrently. Undo everything,
            // then report the refreshed preview.
            transaction.Rollback();
            throw new PayoutPreviewChangedException(BuildPreview(connection, null, request.SellerId));
        }

        var integrity = _payouts.GetIntegrity(connection, transaction, payoutId);
        if (integrity.LineCount != current.SaleIds.Count
            || integrity.MatchingLineCount != integrity.LineCount
            || integrity.MatchingShareCents != integrity.PayoutTotalCents
            || integrity.PayoutTotalCents != current.TotalCents)
        {
            throw new InvalidOperationException(
                "Payout verification failed: the linked sales do not all belong to the seller or do not add up to the payout total. Nothing was saved.");
        }

        PayoutRecord saved = ReadPayout(connection, transaction, payoutId);
        transaction.Commit();
        return saved;
    }

    public List<PayoutRecord> GetPayoutHistory(long? sellerId = null)
    {
        using var connection = _db.OpenConnection();
        return _payouts.Search(connection, null, null, sellerId);
    }

    public List<SaleRecord> GetSalesForPayout(long payoutId)
    {
        using var connection = _db.OpenConnection();
        return _sales.GetForPayout(connection, payoutId);
    }

    public long CountPayouts(long? sellerId = null)
    {
        using var connection = _db.OpenConnection();
        return _payouts.Count(connection, sellerId);
    }

    private PayoutPreview BuildPreview(SqliteConnection connection, SqliteTransaction? transaction, long sellerId)
    {
        Seller seller = _sellers.GetById(connection, transaction, sellerId)
            ?? throw new BusinessRuleException("The selected seller no longer exists.");
        List<SaleRecord> unpaid = _sales.GetUnpaid(connection, transaction, sellerId);
        return new PayoutPreview
        {
            SellerId = seller.SellerId,
            SellerName = seller.FullName,
            SellerIsActive = seller.IsActive,
            Sales = unpaid,
            TotalCents = unpaid.Sum(s => s.SellerShareCents),
        };
    }

    private PayoutRecord ReadPayout(SqliteConnection connection, SqliteTransaction transaction, long payoutId) =>
        _payouts.GetById(connection, transaction, payoutId)
            ?? throw new InvalidOperationException("The payout could not be read back after saving.");
}
