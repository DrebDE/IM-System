using ConsignmentStore.Core.Services;

namespace ConsignmentStore.WinForms.UI;

/// <summary>A screen hosted in the main window's content area.</summary>
internal interface IAppView
{
    /// <summary>Called once with the services for the open database.</summary>
    void Initialize(AppServices services);

    /// <summary>Reloads data; called every time the view is shown and after changes elsewhere.</summary>
    void RefreshView();
}

/// <summary>Raised by views that want the main window to navigate somewhere.</summary>
internal sealed class NavigateEventArgs(string viewKey, long? itemId = null) : EventArgs
{
    public string ViewKey { get; } = viewKey;

    /// <summary>Optional item to preselect (used by "Sell item" from inventory).</summary>
    public long? ItemId { get; } = itemId;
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
