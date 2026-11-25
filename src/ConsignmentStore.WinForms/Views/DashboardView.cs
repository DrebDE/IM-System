using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>Store overview showing today's KPIs, total owed to sellers, quick navigation, and recent sales.</summary>
public partial class DashboardView : UserControl, IAppView
{
    private AppServices? _services;

    public DashboardView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridRecentSales);
    }

    internal event EventHandler<UI.NavigateEventArgs>? NavigateRequested;

    internal string AvailableCountText => lblAvailableValue.Text;
    internal string ItemsSoldTodayText => lblSoldTodayValue.Text;
    internal string GrossSalesTodayText => lblGrossTodayValue.Text;
    internal string TotalOwedText => lblOwedValue.Text;
    internal int RecentSalesRowCount => GridHelper.RowCount(gridRecentSales);

    public void Initialize(AppServices services)
    {
        _services = services;
    }

    public void RefreshView()
    {
        if (_services is null)
        {
            return;
        }

        DashboardSummary summary = _services.Reports.GetDashboard();
        lblAvailableValue.Text = summary.AvailableItemCount.ToString("N0", Money.UsCulture);
        lblSoldTodayValue.Text = summary.ItemsSoldToday.ToString("N0", Money.UsCulture);
        lblGrossTodayValue.Text = Money.Format(summary.GrossSalesTodayCents);
        lblOwedValue.Text = Money.Format(summary.TotalOwedToSellersCents);
        lblOwedSub.Text = summary.SellersOwedCount == 1
            ? "1 seller with unpaid balance"
            : $"{summary.SellersOwedCount} sellers with unpaid balance";
        lblSoldTodaySub.Text = $"Local date: {_services.Reports.Today:yyyy-MM-dd}";

        GridHelper.Bind(gridRecentSales, summary.RecentSales, s => s.SaleId);
        bool hasSales = summary.RecentSales.Count > 0;
        lblNoRecentSales.Visible = !hasSales;
        if (!hasSales)
        {
            lblNoRecentSales.BringToFront();
        }
    }

    private void BtnGoSellers_Click(object? sender, EventArgs e) => NavigateRequested?.Invoke(this, new UI.NavigateEventArgs(ViewKeys.Sellers));
    private void BtnGoInventory_Click(object? sender, EventArgs e) => NavigateRequested?.Invoke(this, new UI.NavigateEventArgs(ViewKeys.Inventory));
    private void BtnGoSales_Click(object? sender, EventArgs e) => NavigateRequested?.Invoke(this, new UI.NavigateEventArgs(ViewKeys.Sales));
    private void BtnGoPayouts_Click(object? sender, EventArgs e) => NavigateRequested?.Invoke(this, new UI.NavigateEventArgs(ViewKeys.Payouts));
    private void BtnGoReports_Click(object? sender, EventArgs e) => NavigateRequested?.Invoke(this, new UI.NavigateEventArgs(ViewKeys.Reports));
    private void BtnRefresh_Click(object? sender, EventArgs e) => RefreshView();
}
