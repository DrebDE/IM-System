using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore.Core.Services;

/// <summary>Builds dashboard KPIs and local-date reports using the saved sale and payout amounts.</summary>
public sealed class ReportService
{
    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly ItemRepository _items = new ItemRepository();
    private readonly SaleRepository _sales = new SaleRepository();
    private readonly PayoutRepository _payouts = new PayoutRepository();

    public ReportService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public DateOnly Today
    {
        get { return DbTime.LocalToday(_clock); }
    }

    public DashboardSummary GetDashboard(int recentSalesCount = 15)
    {
        DateOnly today = Today;
        (string fromUtc, string toUtc) = DbTime.ToUtcBounds(today, today, _clock.LocalTimeZone);

        using SqliteConnection connection = _db.OpenConnection();
        var todayTotals = _sales.Totals(connection, fromUtc, toUtc);
        int availableCount = (int)_items.CountByStatus(connection, ItemStatus.Available);
        long totalOwed = _sales.TotalUnpaidCents(connection);
        int sellersOwedCount = _payouts.GetSellerBalances(connection).Count;
        List<SaleRecord> recentSales = _sales.Search(connection, null, null, null, null, recentSalesCount);

        return new DashboardSummary
        {
            AvailableItemCount = availableCount,
            ItemsSoldToday = todayTotals.Count,
            GrossSalesTodayCents = todayTotals.GrossCents,
            TotalOwedToSellersCents = totalOwed,
            SellersOwedCount = sellersOwedCount,
            RecentSales = recentSales,
        };
    }

    /// <summary>Sales summary for an inclusive range of local calendar dates.</summary>
    public SalesSummary GetSalesSummary(DateOnly from, DateOnly to)
    {
        ValidateDateRange(from, to);
        (string fromUtc, string toUtc) = DbTime.ToUtcBounds(from, to, _clock.LocalTimeZone);

        using SqliteConnection connection = _db.OpenConnection();
        List<SaleRecord> sales = _sales.Search(connection, fromUtc, toUtc, null, null);
        sales.Reverse(); // Oldest first for report readability

        long grossCents = 0;
        long commissionCents = 0;
        long sellerEarningsCents = 0;
        foreach (SaleRecord sale in sales)
        {
            grossCents += sale.SalePriceCents;
            commissionCents += sale.CommissionCents;
            sellerEarningsCents += sale.SellerShareCents;
        }

        return new SalesSummary
        {
            From = from,
            To = to,
            SaleCount = sales.Count,
            GrossSalesCents = grossCents,
            StoreCommissionCents = commissionCents,
            SellerEarningsCents = sellerEarningsCents,
            Sales = sales,
        };
    }

    /// <summary>All current unpaid balances broken down by seller and by unpaid sale.</summary>
    public OutstandingBalancesReport GetOutstandingBalances()
    {
        using SqliteConnection connection = _db.OpenConnection();
        List<SellerBalance> sellers = _payouts.GetSellerBalances(connection);
        List<SaleRecord> unpaidSales = _sales.GetUnpaid(connection, null, null);

        long totalOwedCents = 0;
        foreach (SellerBalance seller in sellers)
        {
            totalOwedCents += seller.UnpaidBalanceCents;
        }

        return new OutstandingBalancesReport
        {
            Sellers = sellers,
            UnpaidSales = unpaidSales,
            TotalOwedCents = totalOwedCents,
        };
    }

    /// <summary>Payout history for an inclusive range of local calendar dates.</summary>
    public PayoutHistoryReport GetPayoutHistory(DateOnly from, DateOnly to, long? sellerId = null)
    {
        ValidateDateRange(from, to);
        (string fromUtc, string toUtc) = DbTime.ToUtcBounds(from, to, _clock.LocalTimeZone);

        using SqliteConnection connection = _db.OpenConnection();
        List<PayoutRecord> payouts = _payouts.Search(connection, fromUtc, toUtc, sellerId);

        long totalPaidCents = 0;
        foreach (PayoutRecord payout in payouts)
        {
            totalPaidCents += payout.TotalAmountCents;
        }

        return new PayoutHistoryReport
        {
            From = from,
            To = to,
            Payouts = payouts,
            TotalPaidCents = totalPaidCents,
        };
    }

    public List<SaleRecord> GetSalesForPayout(long payoutId)
    {
        using SqliteConnection connection = _db.OpenConnection();
        return _sales.GetForPayout(connection, payoutId);
    }

    private static void ValidateDateRange(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw new BusinessRuleException("The 'To' date must be on or after the 'From' date.");
        }
    }
}
