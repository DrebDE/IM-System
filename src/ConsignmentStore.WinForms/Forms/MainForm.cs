using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;
using ConsignmentStore.WinForms.Views;

namespace ConsignmentStore.WinForms.Forms;

/// <summary>Main application window hosting consistent navigation and all six functional screens.</summary>
public partial class MainForm : Form
{
    private static readonly Color SidebarDefaultColor = Color.FromArgb(30, 41, 59);
    private static readonly Color SidebarActiveColor = Color.FromArgb(37, 99, 235);

    private readonly AppServices? _services;
    private readonly bool _isCustomDatabase;
    private readonly Dictionary<string, UserControl> _views = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Button> _navButtons = new(StringComparer.Ordinal);
    private string _currentViewKey = ViewKeys.Dashboard;

    /// <summary>Parameterless constructor for Windows Forms Designer compatibility.</summary>
    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(AppServices services, bool isCustomDatabase = false)
        : this()
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));
        _isCustomDatabase = isCustomDatabase;

        _navButtons[ViewKeys.Dashboard] = btnNavDashboard;
        _navButtons[ViewKeys.Sellers] = btnNavSellers;
        _navButtons[ViewKeys.Inventory] = btnNavInventory;
        _navButtons[ViewKeys.Sales] = btnNavSales;
        _navButtons[ViewKeys.Payouts] = btnNavPayouts;
        _navButtons[ViewKeys.Reports] = btnNavReports;

        if (isCustomDatabase)
        {
            Text = $"Consignment Store Sales and Payout System - [{Path.GetFileName(services.Database.DatabasePath)}]";
            lblDbBadge.Visible = true;
            lblDbBadge.Text = $"Custom / Demo DB: {Path.GetFileName(services.Database.DatabasePath)}";
            PositionDbBadge();
        }

        lblStatusDb.Text = $"Database: {Path.GetFileName(services.Database.DatabasePath)}"
            + (isCustomDatabase ? " (Custom)" : " (Local AppData)");

        pnlHeader.Resize += (_, _) => PositionDbBadge();

        InitializeViews();
        NavigateTo(ViewKeys.Dashboard);
    }

    internal string CurrentViewKey => _currentViewKey;
    internal DashboardView DashboardView => (DashboardView)_views[ViewKeys.Dashboard];
    internal SellersView SellersView => (SellersView)_views[ViewKeys.Sellers];
    internal InventoryView InventoryView => (InventoryView)_views[ViewKeys.Inventory];
    internal SalesView SalesView => (SalesView)_views[ViewKeys.Sales];
    internal PayoutsView PayoutsView => (PayoutsView)_views[ViewKeys.Payouts];
    internal ReportsView ReportsView => (ReportsView)_views[ViewKeys.Reports];

    public void NavigateTo(string viewKey, long? itemId = null)
    {
        if (!_views.TryGetValue(viewKey, out UserControl? view))
        {
            return;
        }

        _currentViewKey = viewKey;
        lblScreenTitle.Text = viewKey;

        foreach (var (key, control) in _views)
        {
            control.Visible = key == viewKey;
        }

        view.BringToFront();

        foreach (var (key, button) in _navButtons)
        {
            bool active = key == viewKey;
            button.BackColor = active ? SidebarActiveColor : SidebarDefaultColor;
            button.Font = new Font("Segoe UI", 10F, active ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
        }

        if (view is IAppView appView)
        {
            appView.RefreshView();
        }

        if (viewKey == ViewKeys.Sales && itemId is { } targetItemId && view is SalesView salesView)
        {
            salesView.PreselectItem(targetItemId);
        }

        SetStatus($"Viewing {viewKey}.");
    }

    public void RefreshCurrentView()
    {
        if (_views.TryGetValue(_currentViewKey, out UserControl? view) && view is IAppView appView)
        {
            appView.RefreshView();
            SetStatus($"{_currentViewKey} refreshed at {DateTime.Now:h:mm:ss tt}.");
        }
    }

    private void InitializeViews()
    {
        if (_services is null)
        {
            return;
        }

        var dashboard = new DashboardView();
        var sellers = new SellersView();
        var inventory = new InventoryView();
        var sales = new SalesView();
        var payouts = new PayoutsView();
        var reports = new ReportsView();

        dashboard.NavigateRequested += OnNavigateRequested;
        inventory.NavigateRequested += OnNavigateRequested;
        sellers.DataChanged += (_, msg) => SetStatus(msg);
        inventory.DataChanged += (_, msg) => SetStatus(msg);
        sales.DataChanged += (_, msg) => SetStatus(msg);
        payouts.DataChanged += (_, msg) => SetStatus(msg);

        RegisterView(ViewKeys.Dashboard, dashboard);
        RegisterView(ViewKeys.Sellers, sellers);
        RegisterView(ViewKeys.Inventory, inventory);
        RegisterView(ViewKeys.Sales, sales);
        RegisterView(ViewKeys.Payouts, payouts);
        RegisterView(ViewKeys.Reports, reports);
    }

    private void RegisterView(string key, UserControl view)
    {
        view.Dock = DockStyle.Fill;
        view.Visible = false;
        if (_services is not null && view is IAppView appView)
        {
            appView.Initialize(_services);
        }

        pnlContent.Controls.Add(view);
        _views[key] = view;
    }

    private void OnNavigateRequested(object? sender, UI.NavigateEventArgs e)
    {
        NavigateTo(e.ViewKey, e.ItemId);
    }

    private void SetStatus(string message)
    {
        lblStatusMessage.Text = message;
    }

    private void PositionDbBadge()
    {
        if (!lblDbBadge.Visible)
        {
            return;
        }

        lblDbBadge.Left = Math.Max(lblScreenTitle.Right + 16, pnlHeader.ClientSize.Width - lblDbBadge.Width - 16);
    }

    private void NavDashboard_Click(object? sender, EventArgs e) => NavigateTo(ViewKeys.Dashboard);
    private void NavSellers_Click(object? sender, EventArgs e) => NavigateTo(ViewKeys.Sellers);
    private void NavInventory_Click(object? sender, EventArgs e) => NavigateTo(ViewKeys.Inventory);
    private void NavSales_Click(object? sender, EventArgs e) => NavigateTo(ViewKeys.Sales);
    private void NavPayouts_Click(object? sender, EventArgs e) => NavigateTo(ViewKeys.Payouts);
    private void NavReports_Click(object? sender, EventArgs e) => NavigateTo(ViewKeys.Reports);

    private void RefreshToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        RefreshCurrentView();
    }

    private void ExitToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void AboutToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        if (_services is null)
        {
            return;
        }

        using var dialog = new AboutDialog(_services.Database.DatabasePath, _isCustomDatabase);
        dialog.ShowDialog(this);
    }
}
