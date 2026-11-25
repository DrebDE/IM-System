using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.Forms;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>Browse, search, filter, list, edit, and withdraw consignment inventory items.</summary>
public partial class InventoryView : UserControl, IAppView
{
    private AppServices? _services;
    private bool _suppressFilters;
    private bool _isSaving;

    public InventoryView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridItems);
        pnlActions.Resize += (_, _) => PositionSummaryLabel();
    }

    internal event EventHandler<UI.NavigateEventArgs>? NavigateRequested;
    internal event EventHandler<string>? DataChanged;

    internal int ItemCount => GridHelper.RowCount(gridItems);
    internal Item? SelectedItem => GridHelper.Selected<Item>(gridItems);
    internal bool CanEditSelected => btnEditItem.Enabled;
    internal bool CanWithdrawSelected => btnWithdrawItem.Enabled;
    internal bool CanSellSelected => btnSellItem.Enabled;

    public void Initialize(AppServices services)
    {
        _services = services;
        PopulateStatusFilter();
    }

    public void RefreshView()
    {
        if (_services is null)
        {
            return;
        }

        ReloadFilterDropdowns();
        LoadItems();
    }

    internal void FilterForTest(string? search = null, long? sellerId = null, string? category = null, ItemStatus? status = null)
    {
        _suppressFilters = true;
        try
        {
            txtSearch.Text = search ?? string.Empty;
            SelectOption(cmbSellerFilter, sellerId);
            SelectOption(cmbCategoryFilter, category);
            SelectOption(cmbStatusFilter, status);
        }
        finally
        {
            _suppressFilters = false;
        }

        LoadItems();
    }

    internal bool SelectItemForTest(long itemId)
    {
        bool found = GridHelper.Select<Item>(gridItems, i => i.ItemId == itemId);
        UpdateActionButtons();
        return found;
    }

    internal void WithdrawSelectedForTest() => BtnWithdrawItem_Click(this, EventArgs.Empty);

    private void PopulateStatusFilter()
    {
        _suppressFilters = true;
        try
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add(new FilterOption<ItemStatus?>("All Statuses", null));
            cmbStatusFilter.Items.Add(new FilterOption<ItemStatus?>("Available", ItemStatus.Available));
            cmbStatusFilter.Items.Add(new FilterOption<ItemStatus?>("Sold", ItemStatus.Sold));
            cmbStatusFilter.Items.Add(new FilterOption<ItemStatus?>("Withdrawn", ItemStatus.Withdrawn));
            cmbStatusFilter.SelectedIndex = 0;
        }
        finally
        {
            _suppressFilters = false;
        }
    }

    private void ReloadFilterDropdowns()
    {
        if (_services is null)
        {
            return;
        }

        long? selectedSellerId = (cmbSellerFilter.SelectedItem as FilterOption<long?>)?.Value;
        string? selectedCategory = (cmbCategoryFilter.SelectedItem as FilterOption<string?>)?.Value;

        _suppressFilters = true;
        try
        {
            cmbSellerFilter.Items.Clear();
            cmbSellerFilter.Items.Add(new FilterOption<long?>("All Sellers", null));
            foreach (Seller seller in _services.Sellers.Search())
            {
                cmbSellerFilter.Items.Add(new FilterOption<long?>(seller.DisplayText, seller.SellerId));
            }

            SelectOption(cmbSellerFilter, selectedSellerId);

            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add(new FilterOption<string?>("All Categories", null));
            foreach (string category in _services.Inventory.GetCategories())
            {
                cmbCategoryFilter.Items.Add(new FilterOption<string?>(category, category));
            }

            SelectOption(cmbCategoryFilter, selectedCategory);
        }
        finally
        {
            _suppressFilters = false;
        }
    }

    private void LoadItems(long? selectItemId = null)
    {
        if (_services is null)
        {
            return;
        }

        var filter = new ItemFilter
        {
            SearchText = txtSearch.Text,
            SellerId = (cmbSellerFilter.SelectedItem as FilterOption<long?>)?.Value,
            Category = (cmbCategoryFilter.SelectedItem as FilterOption<string?>)?.Value,
            Status = (cmbStatusFilter.SelectedItem as FilterOption<ItemStatus?>)?.Value,
        };

        List<Item> items = _services.Inventory.Search(filter);
        GridHelper.Bind(gridItems, items, i => i.ItemId);
        if (selectItemId is { } wanted)
        {
            GridHelper.Select<Item>(gridItems, i => i.ItemId == wanted);
        }

        bool hasItems = items.Count > 0;
        lblNoItems.Visible = !hasItems;
        if (!hasItems)
        {
            lblNoItems.BringToFront();
        }

        int availableCount = items.Count(i => i.Status == ItemStatus.Available);
        lblItemSummary.Text = $"{items.Count} item(s) shown ({availableCount} available)";
        PositionSummaryLabel();
        UpdateActionButtons();
    }

    private void UpdateActionButtons()
    {
        Item? selected = SelectedItem;
        bool isAvailable = selected?.Status == ItemStatus.Available && !_isSaving;
        btnEditItem.Enabled = isAvailable;
        btnWithdrawItem.Enabled = isAvailable;
        btnSellItem.Enabled = isAvailable;
    }

    private void PositionSummaryLabel()
    {
        lblItemSummary.Left = Math.Max(btnSellItem.Right + 16, pnlActions.ClientSize.Width - lblItemSummary.Width - 6);
    }

    private static void SelectOption<T>(ComboBox combo, T value)
    {
        for (int i = 0; i < combo.Items.Count; i++)
        {
            if (combo.Items[i] is FilterOption<T> opt && EqualityComparer<T>.Default.Equals(opt.Value, value))
            {
                combo.SelectedIndex = i;
                return;
            }
        }

        if (combo.Items.Count > 0)
        {
            combo.SelectedIndex = 0;
        }
    }

    private void FilterCombo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressFilters)
        {
            LoadItems();
        }
    }

    private void BtnApplyFilters_Click(object? sender, EventArgs e) => LoadItems();

    private void BtnClearFilters_Click(object? sender, EventArgs e)
    {
        _suppressFilters = true;
        try
        {
            txtSearch.Clear();
            if (cmbSellerFilter.Items.Count > 0) cmbSellerFilter.SelectedIndex = 0;
            if (cmbCategoryFilter.Items.Count > 0) cmbCategoryFilter.SelectedIndex = 0;
            if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 0;
        }
        finally
        {
            _suppressFilters = false;
        }

        LoadItems();
    }

    private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            LoadItems();
        }
    }

    private void GridItems_SelectionChanged(object? sender, EventArgs e) => UpdateActionButtons();

    private void GridItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && SelectedItem?.Status == ItemStatus.Available)
        {
            BtnEditItem_Click(sender, EventArgs.Empty);
        }
    }

    private void BtnAddItem_Click(object? sender, EventArgs e)
    {
        if (_services is null)
        {
            return;
        }

        if (_services.Sellers.Search(activeOnly: true).Count == 0)
        {
            UiPrompts.Warn(FindForm(), "There are no active sellers. Register or reactivate a seller before adding inventory.");
            return;
        }

        long? filteredSellerId = (cmbSellerFilter.SelectedItem as FilterOption<long?>)?.Value;
        using var dialog = new ItemEditDialog(_services, existing: null, preselectedSellerId: filteredSellerId);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            ReloadFilterDropdowns();
            LoadItems(dialog.SavedItemId);
            DataChanged?.Invoke(this, "Inventory item added.");
        }
    }

    private void BtnEditItem_Click(object? sender, EventArgs e)
    {
        if (_services is null || SelectedItem is not { } item)
        {
            return;
        }

        Item fresh = _services.Inventory.GetItem(item.ItemId);
        if (fresh.Status != ItemStatus.Available)
        {
            UiPrompts.Warn(FindForm(), $"Item {fresh.ItemCode} is {fresh.Status} and can no longer be edited.");
            LoadItems(fresh.ItemId);
            return;
        }

        using var dialog = new ItemEditDialog(_services, existing: fresh);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            ReloadFilterDropdowns();
            LoadItems(dialog.SavedItemId);
            DataChanged?.Invoke(this, $"Updated item '{fresh.ItemCode}'.");
        }
    }

    private void BtnWithdrawItem_Click(object? sender, EventArgs e)
    {
        if (_isSaving || _services is null || SelectedItem is not { } item)
        {
            return;
        }

        string prompt = $"Withdraw item {item.ItemCode} ({item.Name}) belonging to {item.SellerName}?\n\nWithdrawn items cannot be sold or edited, and the listing record will be preserved.";
        if (!UiPrompts.Confirm(FindForm(), prompt, "Confirm Item Withdrawal"))
        {
            return;
        }

        _isSaving = true;
        btnWithdrawItem.Enabled = false;
        try
        {
            _services.Inventory.WithdrawItem(item.ItemId);
            LoadItems(item.ItemId);
            DataChanged?.Invoke(this, $"Item '{item.ItemCode}' marked as Withdrawn.");
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message);
            LoadItems(item.ItemId);
        }
        catch (Exception ex)
        {
            UiPrompts.SaveFailed(FindForm(), ex);
        }
        finally
        {
            _isSaving = false;
            UpdateActionButtons();
        }
    }

    private void BtnSellItem_Click(object? sender, EventArgs e)
    {
        if (SelectedItem is { Status: ItemStatus.Available } item)
        {
            NavigateRequested?.Invoke(this, new UI.NavigateEventArgs(ViewKeys.Sales, item.ItemId));
        }
    }
}
