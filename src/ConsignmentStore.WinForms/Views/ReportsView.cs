using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>Reports screen: Sales Summary, Outstanding Balances, and Payout History (inclusive local dates).</summary>
public partial class ReportsView : UserControl, IAppView
{
    private AppServices? _services;
    private OutstandingBalancesReport? _lastBalances;
    private bool _isBinding;

    public ReportsView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridSalesReport);
        GridHelper.ConfigureReadOnly(gridBalancesSellers);
        GridHelper.ConfigureReadOnly(gridBalancesSales);
        GridHelper.ConfigureReadOnly(gridPayoutReport);
        GridHelper.ConfigureReadOnly(gridPayoutIncludedSales);
    }

    internal string SalesTotalsText { get { return lblSalesTotalsText.Text; } }
    internal int SalesReportRowCount { get { return GridHelper.RowCount(gridSalesReport); } }
    internal bool SalesReportEmptyVisible { get { return lblNoSalesReport.Visible; } }
    internal string BalancesTotalsText { get { return lblBalancesTotals.Text; } }
    internal int BalancesSellerCount { get { return GridHelper.RowCount(gridBalancesSellers); } }
    internal int BalancesUnpaidSaleCount { get { return GridHelper.RowCount(gridBalancesSales); } }
    internal string PayoutTotalsText { get { return lblPayoutTotalsText.Text; } }
    internal int PayoutReportRowCount { get { return GridHelper.RowCount(gridPayoutReport); } }
    internal int PayoutIncludedSaleCount { get { return GridHelper.RowCount(gridPayoutIncludedSales); } }
    internal bool PayoutReportEmptyVisible { get { return lblNoPayoutReport.Visible; } }

    public void Initialize(AppServices services)
    {
        _services = services;
        DateOnly today = services.Reports.Today;
        DateOnly thirtyDaysAgo = today.AddDays(-30);

        dtpSalesFrom.Value = thirtyDaysAgo.ToDateTime(TimeOnly.MinValue);
        dtpSalesTo.Value = today.ToDateTime(TimeOnly.MinValue);
        dtpPayoutFrom.Value = thirtyDaysAgo.ToDateTime(TimeOnly.MinValue);
        dtpPayoutTo.Value = today.ToDateTime(TimeOnly.MinValue);
    }

    public void RefreshView()
    {
        if (_services == null)
        {
            return;
        }

        ReloadPayoutSellerFilter();
        RunSalesSummary();
        LoadOutstandingBalances();
        RunPayoutHistory();
    }

    internal void RunSalesSummaryForTest(DateOnly from, DateOnly to)
    {
        tabReports.SelectedTab = tabSalesSummary;
        dtpSalesFrom.Value = from.ToDateTime(TimeOnly.MinValue);
        dtpSalesTo.Value = to.ToDateTime(TimeOnly.MinValue);
        RunSalesSummary();
    }

    internal void RunPayoutHistoryForTest(DateOnly from, DateOnly to, long? sellerId = null)
    {
        tabReports.SelectedTab = tabPayoutHistory;
        dtpPayoutFrom.Value = from.ToDateTime(TimeOnly.MinValue);
        dtpPayoutTo.Value = to.ToDateTime(TimeOnly.MinValue);
        SelectPayoutSellerOption(sellerId);
        RunPayoutHistory();
    }

    private void RunSalesSummary()
    {
        if (_services == null)
        {
            return;
        }

        DateOnly from = DateOnly.FromDateTime(dtpSalesFrom.Value);
        DateOnly to = DateOnly.FromDateTime(dtpSalesTo.Value);

        try
        {
            SalesSummary summary = _services.Reports.GetSalesSummary(from, to);
            lblSalesTotalsText.Text =
                $"Period: {summary.From:yyyy-MM-dd} to {summary.To:yyyy-MM-dd}  |  " +
                $"Sales: {summary.SaleCount}  |  " +
                $"Gross Sales: {Money.Format(summary.GrossSalesCents)}  |  " +
                $"Store Commission: {Money.Format(summary.StoreCommissionCents)}  |  " +
                $"Seller Earnings: {Money.Format(summary.SellerEarningsCents)}";

            GridHelper.Bind(gridSalesReport, summary.Sales, s => s.SaleId);
            bool hasResults = summary.Sales.Count > 0;
            lblNoSalesReport.Text = $"No sales were recorded between {from:yyyy-MM-dd} and {to:yyyy-MM-dd}.";
            lblNoSalesReport.Visible = !hasResults;
            if (!hasResults)
            {
                lblNoSalesReport.BringToFront();
            }
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message, "Invalid Date Range");
        }
    }

    private void LoadOutstandingBalances()
    {
        if (_services == null)
        {
            return;
        }

        _isBinding = true;
        try
        {
            _lastBalances = _services.Reports.GetOutstandingBalances();
            lblBalancesTotals.Text =
                $"Total Owed to Sellers: {Money.Format(_lastBalances.TotalOwedCents)}  " +
                $"({_lastBalances.Sellers.Count} seller(s), {_lastBalances.UnpaidSales.Count} unpaid sale(s))";

            GridHelper.Bind(gridBalancesSellers, _lastBalances.Sellers, b => b.SellerId);
            bool hasSellers = _lastBalances.Sellers.Count > 0;
            lblNoBalancesSellers.Visible = !hasSellers;
            if (!hasSellers)
            {
                lblNoBalancesSellers.BringToFront();
            }
        }
        finally
        {
            _isBinding = false;
        }

        BindUnpaidSalesBreakdown();
    }

    private void BindUnpaidSalesBreakdown()
    {
        if (_lastBalances == null)
        {
            return;
        }

        List<SaleRecord> unpaid = new List<SaleRecord>(_lastBalances.UnpaidSales);
        SellerBalance? selectedSeller = GridHelper.Selected<SellerBalance>(gridBalancesSellers);

        if (chkFilterUnpaidBySeller.Checked && selectedSeller != null)
        {
            List<SaleRecord> filtered = new List<SaleRecord>();
            foreach (SaleRecord sale in unpaid)
            {
                if (sale.SellerId == selectedSeller.SellerId)
                {
                    filtered.Add(sale);
                }
            }

            unpaid = filtered;
            grpBalancesBySale.Text = $"Breakdown by Unpaid Sale - {selectedSeller.SellerName} ({unpaid.Count})";
        }
        else
        {
            grpBalancesBySale.Text = $"Breakdown by Unpaid Sale - All Sellers ({unpaid.Count})";
        }

        GridHelper.Bind(gridBalancesSales, unpaid, s => s.SaleId);
        bool hasSales = unpaid.Count > 0;
        lblNoBalancesSales.Visible = !hasSales;
        if (!hasSales)
        {
            lblNoBalancesSales.BringToFront();
        }
    }

    private void ReloadPayoutSellerFilter()
    {
        if (_services == null)
        {
            return;
        }

        long? selectedSellerId = (cmbPayoutSeller.SelectedItem as FilterOption<long?>)?.Value;
        cmbPayoutSeller.Items.Clear();
        cmbPayoutSeller.Items.Add(new FilterOption<long?>("All Sellers", null));
        foreach (Seller seller in _services.Sellers.Search())
        {
            cmbPayoutSeller.Items.Add(new FilterOption<long?>(seller.DisplayText, seller.SellerId));
        }

        SelectPayoutSellerOption(selectedSellerId);
    }

    private void SelectPayoutSellerOption(long? sellerId)
    {
        for (int i = 0; i < cmbPayoutSeller.Items.Count; i++)
        {
            if (cmbPayoutSeller.Items[i] is FilterOption<long?> opt && opt.Value == sellerId)
            {
                cmbPayoutSeller.SelectedIndex = i;
                return;
            }
        }

        if (cmbPayoutSeller.Items.Count > 0)
        {
            cmbPayoutSeller.SelectedIndex = 0;
        }
    }

    private void RunPayoutHistory()
    {
        if (_services == null)
        {
            return;
        }

        DateOnly from = DateOnly.FromDateTime(dtpPayoutFrom.Value);
        DateOnly to = DateOnly.FromDateTime(dtpPayoutTo.Value);
        long? sellerId = (cmbPayoutSeller.SelectedItem as FilterOption<long?>)?.Value;

        try
        {
            _isBinding = true;
            try
            {
                PayoutHistoryReport report = _services.Reports.GetPayoutHistory(from, to, sellerId);
                lblPayoutTotalsText.Text =
                    $"Period: {report.From:yyyy-MM-dd} to {report.To:yyyy-MM-dd}  |  " +
                    $"Payouts: {report.Payouts.Count}  |  " +
                    $"Total Paid: {Money.Format(report.TotalPaidCents)}";

                GridHelper.Bind(gridPayoutReport, report.Payouts, p => p.PayoutId);
                bool hasResults = report.Payouts.Count > 0;
                lblNoPayoutReport.Text = $"No payouts were recorded between {from:yyyy-MM-dd} and {to:yyyy-MM-dd}.";
                lblNoPayoutReport.Visible = !hasResults;
                if (!hasResults)
                {
                    lblNoPayoutReport.BringToFront();
                }
            }
            finally
            {
                _isBinding = false;
            }

            LoadSelectedPayoutIncludedSales();
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message, "Invalid Date Range");
        }
    }

    private void LoadSelectedPayoutIncludedSales()
    {
        if (_services == null)
        {
            return;
        }

        PayoutRecord? selected = GridHelper.Selected<PayoutRecord>(gridPayoutReport);
        if (selected == null)
        {
            grpPayoutIncludedSales.Text = "Included Sales for Selected Payout";
            GridHelper.Bind(gridPayoutIncludedSales, Array.Empty<SaleRecord>());
            lblNoPayoutIncluded.Visible = true;
            lblNoPayoutIncluded.BringToFront();
            return;
        }

        List<SaleRecord> sales = _services.Reports.GetSalesForPayout(selected.PayoutId);
        grpPayoutIncludedSales.Text = $"Included Sales for Payout #{selected.PayoutId} - {selected.SellerName} ({Money.Format(selected.TotalAmountCents)})";
        GridHelper.Bind(gridPayoutIncludedSales, sales, s => s.SaleId);

        bool hasSales = sales.Count > 0;
        lblNoPayoutIncluded.Visible = !hasSales;
        if (!hasSales)
        {
            lblNoPayoutIncluded.BringToFront();
        }
    }

    private void SetSalesDateRange(DateOnly from, DateOnly to)
    {
        dtpSalesFrom.Value = from.ToDateTime(TimeOnly.MinValue);
        dtpSalesTo.Value = to.ToDateTime(TimeOnly.MinValue);
        RunSalesSummary();
    }

    private void BtnRunSalesReport_Click(object? sender, EventArgs e) { RunSalesSummary(); }

    private void BtnSalesToday_Click(object? sender, EventArgs e)
    {
        if (_services == null) return;
        DateOnly today = _services.Reports.Today;
        SetSalesDateRange(today, today);
    }

    private void BtnSales7Days_Click(object? sender, EventArgs e)
    {
        if (_services == null) return;
        DateOnly today = _services.Reports.Today;
        SetSalesDateRange(today.AddDays(-6), today);
    }

    private void BtnSalesThisMonth_Click(object? sender, EventArgs e)
    {
        if (_services == null) return;
        DateOnly today = _services.Reports.Today;
        SetSalesDateRange(new DateOnly(today.Year, today.Month, 1), today);
    }

    private void BtnSales30Days_Click(object? sender, EventArgs e)
    {
        if (_services == null) return;
        DateOnly today = _services.Reports.Today;
        SetSalesDateRange(today.AddDays(-29), today);
    }

    private void ChkFilterUnpaidBySeller_CheckedChanged(object? sender, EventArgs e) { BindUnpaidSalesBreakdown(); }
    private void BtnRefreshBalances_Click(object? sender, EventArgs e) { LoadOutstandingBalances(); }

    private void GridBalancesSellers_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding && chkFilterUnpaidBySeller.Checked)
        {
            BindUnpaidSalesBreakdown();
        }
    }

    private void BtnRunPayoutReport_Click(object? sender, EventArgs e) { RunPayoutHistory(); }

    private void GridPayoutReport_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
        {
            LoadSelectedPayoutIncludedSales();
        }
    }

    private void TabReports_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_services != null && tabReports.SelectedTab == tabBalances)
        {
            LoadOutstandingBalances();
        }
    }
}
