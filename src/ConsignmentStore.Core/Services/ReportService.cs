using ConsignmentStore.Core.Data;
using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;

namespace ConsignmentStore.Core.Services;

/// <summary>Dashboard figures and reports. All amounts come from the values saved on each sale/payout.</summary>
public sealed class ReportService
{
    private readonly Database _db;
    private readonly TimeProvider _clock;
    private readonly ItemRepository _items = new();
    private readonly SaleRepository _sales = new();
    private readonly PayoutRepository _payouts = new();

    public ReportService(Database db, TimeProvider clock)
    {
        _db = db;
        _clock = clock;
    }

    public DateOnly Today => DbTime.LocalToday(_clock);

    public DashboardSummary GetDashboard(int recentSalesCount = 15)
    {
        DateOnly today = Today;
        var (fromUtc, toUtc) = DbTime.ToUtcBounds(today, today, _clock.LocalTimeZone);
        using var connection = _db.OpenConnection();
        var todayTotals = _sales.Totals(connection, fromUtc, toUtc);
        return new DashboardSummary
        {
            AvailableItemCount = (int)_items.CountByStatus(connection, ItemStatus.Available),
            ItemsSoldToday = todayTotals.Count,
            GrossSalesTodayCents = todayTotals.GrossCents,
            TotalOwedToSellersCents = _sales.TotalUnpaidCents(connection),
            SellersOwedCount = _payouts.GetSellerBalances(connection).Count,
            RecentSales = _sales.Search(connection, null, null, null, null, recentSalesCount),
        };
    }

    /// <summary>Sales summary for an inclusive range of local calendar dates.</summary>
    public SalesSummary GetSalesSummary(DateOnly from, DateOnly to)
    {
        EnsureRange(from, to);
        var (fromUtc, toUtc) = DbTime.ToUtcBounds(from, to, _clock.LocalTimeZone);
        using var connection = _db.OpenConnection();
        List<SaleRecord> sales = _sales.Search(connection, fromUtc, toUtc, null, null);
        sales.Reverse(); // chronological order for the report
        return new SalesSummary
        {
            From = from,
            To = to,
            SaleCount = sales.Count,
            GrossSalesCents = sales.Sum(s => s.SalePriceCents),
            StoreCommissionCents = sales.Sum(s => s.CommissionCents),
            SellerEarningsCents = sales.Sum(s => s.SellerShareCents),
            Sales = sales,
        };
    }

    /// <summary>Everything currently owed to sellers, by seller and by unpaid sale.</summary>
    public OutstandingBalancesReport GetOutstandingBalances()
    {
        using var connection = _db.OpenConnection();
        List<SellerBalance> sellers = _payouts.GetSellerBalances(connection);
        List<SaleRecord> unpaid = _sales.GetUnpaid(connection, null, null);
        return new OutstandingBalancesReport
        {
            Sellers = sellers,
            UnpaidSales = unpaid,
            TotalOwedCents = sellers.Sum(s => s.UnpaidBalanceCents),
        };
    }

    /// <summary>Payouts made within an inclusive range of local calendar dates.</summary>
    public PayoutHistoryReport GetPayoutHistory(DateOnly from, DateOnly to, long? sellerId = null)
    {
        EnsureRange(from, to);
        var (fromUtc, toUtc) = DbTime.ToUtcBounds(from, to, _clock.LocalTimeZone);
        using var connection = _db.OpenConnection();
        List<PayoutRecord> payouts = _payouts.Search(connection, fromUtc, toUtc, sellerId);
        return new PayoutHistoryReport
        {
            From = from,
            To = to,
            Payouts = payouts,
            TotalPaidCents = payouts.Sum(p => p.TotalAmountCents),
        };
    }

    public List<SaleRecord> GetSalesForPayout(long payoutId)
    {
        using var connection = _db.OpenConnection();
        return _sales.GetForPayout(connection, payoutId);
    }

    private static void EnsureRange(DateOnly from, DateOnly to)
    {
        if (to < from)
        {
            throw new BusinessRuleException("The 'To' date must be on or after the 'From' date.");
        }
    }
}
