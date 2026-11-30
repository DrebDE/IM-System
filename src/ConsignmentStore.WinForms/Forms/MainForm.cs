using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;
using ConsignmentStore.WinForms.Views;

namespace ConsignmentStore.WinForms.Forms;

/// <summary>Main Windows Forms window with a simple MenuStrip, TabControl, and StatusStrip.</summary>
public partial class MainForm : Form
{
    private readonly AppServices? _services;
    private readonly bool _isCustomDatabase;
    private readonly Dictionary<string, TabPage> _tabs = new Dictionary<string, TabPage>(StringComparer.Ordinal);
    private readonly Dictionary<string, UserControl> _views = new Dictionary<string, UserControl>(StringComparer.Ordinal);
    private string _currentViewKey = ViewKeys.Dashboard;
    private bool _suppressTabEvent;

    /// <summary>Parameterless constructor so Visual Studio Windows Forms Designer can open this form.</summary>
    public MainForm()
    {
        InitializeComponent();
    }

    public MainForm(AppServices services, bool isCustomDatabase = false)
        : this()
    {
        if (services == null)
        {
            throw new ArgumentNullException(nameof(services));
        }

        _services = services;
        _isCustomDatabase = isCustomDatabase;

        string dbFileName = Path.GetFileName(services.Database.DatabasePath);
        if (isCustomDatabase)
        {
            Text = $"Consignment Store Sales and Payout System - [{dbFileName}]";
            lblStatusDb.Text = $"Database: {dbFileName} (Custom)";
        }
        else
        {
            lblStatusDb.Text = $"Database: {dbFileName} (Local AppData)";
        }

        SetupTabsAndViews();
        NavigateTo(ViewKeys.Dashboard);
    }

    internal string CurrentViewKey
    {
        get { return _currentViewKey; }
    }

    internal DashboardView DashboardView { get { return (DashboardView)_views[ViewKeys.Dashboard]; } }
    internal SellersView SellersView { get { return (SellersView)_views[ViewKeys.Sellers]; } }
    internal InventoryView InventoryView { get { return (InventoryView)_views[ViewKeys.Inventory]; } }
    internal SalesView SalesView { get { return (SalesView)_views[ViewKeys.Sales]; } }
    internal PayoutsView PayoutsView { get { return (PayoutsView)_views[ViewKeys.Payouts]; } }
    internal ReportsView ReportsView { get { return (ReportsView)_views[ViewKeys.Reports]; } }

    public void NavigateTo(string viewKey, long? itemId = null)
    {
        if (!_tabs.ContainsKey(viewKey) || !_views.ContainsKey(viewKey))
        {
            return;
        }

        _currentViewKey = viewKey;

        _suppressTabEvent = true;
        try
        {
            tabMain.SelectedTab = _tabs[viewKey];
        }
        finally
        {
            _suppressTabEvent = false;
        }

        UserControl view = _views[viewKey];
        if (view is IAppView appView)
        {
            appView.RefreshView();
        }

        if (viewKey == ViewKeys.Sales && itemId.HasValue && view is SalesView salesView)
        {
            salesView.PreselectItem(itemId.Value);
        }

        SetStatus("Viewing " + viewKey + ".");
    }

    public void RefreshCurrentView()
    {
        if (_views.TryGetValue(_currentViewKey, out UserControl? view) && view is IAppView appView)
        {
            appView.RefreshView();
            SetStatus($"{_currentViewKey} refreshed at {DateTime.Now:h:mm:ss tt}.");
        }
    }

    private void SetupTabsAndViews()
    {
        if (_services == null)
        {
            return;
        }

        DashboardView dashboard = new DashboardView();
        SellersView sellers = new SellersView();
        InventoryView inventory = new InventoryView();
        SalesView sales = new SalesView();
        PayoutsView payouts = new PayoutsView();
        ReportsView reports = new ReportsView();

        dashboard.NavigateRequested += OnNavigateRequested;
        inventory.NavigateRequested += OnNavigateRequested;
        sellers.DataChanged += OnViewDataChanged;
        inventory.DataChanged += OnViewDataChanged;
        sales.DataChanged += OnViewDataChanged;
        payouts.DataChanged += OnViewDataChanged;

        AddViewToTab(ViewKeys.Dashboard, tabDashboard, dashboard);
        AddViewToTab(ViewKeys.Sellers, tabSellers, sellers);
        AddViewToTab(ViewKeys.Inventory, tabInventory, inventory);
        AddViewToTab(ViewKeys.Sales, tabSales, sales);
        AddViewToTab(ViewKeys.Payouts, tabPayouts, payouts);
        AddViewToTab(ViewKeys.Reports, tabReports, reports);
    }

    private void AddViewToTab(string key, TabPage tabPage, UserControl view)
    {
        view.Dock = DockStyle.Fill;
        if (_services != null && view is IAppView appView)
        {
            appView.Initialize(_services);
        }

        tabPage.Controls.Add(view);
        _tabs[key] = tabPage;
        _views[key] = view;
    }

    private void TabMain_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressTabEvent || tabMain.SelectedTab == null)
        {
            return;
        }

        foreach (KeyValuePair<string, TabPage> pair in _tabs)
        {
            if (pair.Value == tabMain.SelectedTab)
            {
                NavigateTo(pair.Key);
                break;
            }
        }
    }

    private void OnNavigateRequested(object? sender, UI.NavigateEventArgs e)
    {
        NavigateTo(e.ViewKey, e.ItemId);
    }

    private void OnViewDataChanged(object? sender, string message)
    {
        SetStatus(message);
    }

    private void SetStatus(string message)
    {
        lblStatusMessage.Text = message;
    }

    private void NavDashboard_Click(object? sender, EventArgs e) { NavigateTo(ViewKeys.Dashboard); }
    private void NavSellers_Click(object? sender, EventArgs e) { NavigateTo(ViewKeys.Sellers); }
    private void NavInventory_Click(object? sender, EventArgs e) { NavigateTo(ViewKeys.Inventory); }
    private void NavSales_Click(object? sender, EventArgs e) { NavigateTo(ViewKeys.Sales); }
    private void NavPayouts_Click(object? sender, EventArgs e) { NavigateTo(ViewKeys.Payouts); }
    private void NavReports_Click(object? sender, EventArgs e) { NavigateTo(ViewKeys.Reports); }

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
        if (_services == null)
        {
            return;
        }

        using AboutDialog dialog = new AboutDialog(_services.Database.DatabasePath, _isCustomDatabase);
        dialog.ShowDialog(this);
    }
}
