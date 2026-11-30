using ConsignmentStore.Core.Services;

namespace ConsignmentStore.WinForms.UI;

/// <summary>Common interface for all six screens inside the main window.</summary>
internal interface IAppView
{
    /// <summary>Passes the shared services object once when the app starts.</summary>
    void Initialize(AppServices services);

    /// <summary>Reloads data from SQLite whenever the user switches to this tab.</summary>
    void RefreshView();
}

/// <summary>Event data used when one screen asks MainForm to switch to another tab.</summary>
internal sealed class NavigateEventArgs : EventArgs
{
    public NavigateEventArgs(string viewKey, long? itemId = null)
    {
        ViewKey = viewKey;
        ItemId = itemId;
    }

    public string ViewKey { get; }
    public long? ItemId { get; }
}

internal static class ViewKeys
{
    public const string Dashboard = "Dashboard";
    public const string Sellers = "Sellers";
    public const string Inventory = "Inventory";
    public const string Sales = "Sales";
    public const string Payouts = "Payouts";
    public const string Reports = "Reports";
}
