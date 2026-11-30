using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>
/// Inventory screen: add/update/withdraw consignment items on the left,
/// and search/filter all inventory items on the right.
/// </summary>
public partial class InventoryView : UserControl, IAppView
{
    private static readonly string[] DefaultCategories = new[]
    {
        "Accessories", "Clothing", "Electronics", "Furniture",
        "Home Decor", "Jewelry", "Shoes", "Sports", "Toys & Games", "Other",
    };

    private AppServices? _services;
    private Item? _selectedItem;
    private bool _suppressEvents;
    private bool _isSaving;

    public InventoryView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridItems);
    }

    internal event EventHandler<UI.NavigateEventArgs>? NavigateRequested;
    internal event EventHandler<string>? DataChanged;

    internal int ItemCount { get { return GridHelper.RowCount(gridItems); } }
    internal Item? SelectedItem { get { return _selectedItem; } }
    internal bool CanEditSelected { get { return btnUpdateItem.Enabled; } }
    internal bool CanWithdrawSelected { get { return btnWithdrawItem.Enabled; } }
    internal bool CanSellSelected { get { return btnSellItem.Enabled; } }
    internal string ItemCodeInputText { get { return txtItemCode.Text; } }

    public void Initialize(AppServices services)
    {
        _services = services;
        PopulateConditions();
        PopulateStatusFilter();
    }

    public void RefreshView()
    {
        if (_services == null)
        {
            return;
        }

        long? keepId = _selectedItem != null ? _selectedItem.ItemId : null;
        ReloadFormDropdowns();
        ReloadFilterDropdowns();
        LoadItems(keepId);
    }

    internal long? AddItemForTest(
        string itemCode,
        long sellerId,
        string name,
        string category,
        string condition,
        string askingPrice,
        string? commissionRate = null)
    {
        ClearForm();
        txtItemCode.Text = itemCode;

        for (int i = 0; i < cmbSeller.Items.Count; i++)
        {
            if (cmbSeller.Items[i] is Seller seller && seller.SellerId == sellerId)
            {
                cmbSeller.SelectedIndex = i;
                break;
            }
        }

        txtItemName.Text = name;
        cmbCategory.Text = category;
        cmbCondition.Text = condition;
        txtAskingPrice.Text = askingPrice;
        if (commissionRate != null)
        {
            txtCommission.Text = commissionRate;
        }

        if (SaveItem(isNew: true) && _selectedItem != null)
        {
            return _selectedItem.ItemId;
        }

        return null;
    }

    internal void FilterForTest(string? search = null, long? sellerId = null, string? category = null, ItemStatus? status = null)
    {
        _suppressEvents = true;
        try
        {
            txtSearch.Text = search ?? string.Empty;
            SelectFilterOption(cmbSellerFilter, sellerId);
            SelectFilterOption(cmbCategoryFilter, category);
            SelectFilterOption(cmbStatusFilter, status);
        }
        finally
        {
            _suppressEvents = false;
        }

        LoadItems(null);
    }

    internal bool SelectItemForTest(long itemId)
    {
        bool found = GridHelper.Select<Item>(gridItems, i => i.ItemId == itemId);
        if (found)
        {
            LoadItemIntoForm(GridHelper.Selected<Item>(gridItems));
        }

        return found;
    }

    internal void WithdrawSelectedForTest()
    {
        BtnWithdrawItem_Click(this, EventArgs.Empty);
    }

    private void PopulateConditions()
    {
        cmbCondition.Items.Clear();
        foreach (string cond in InventoryService.StandardConditions)
        {
            cmbCondition.Items.Add(cond);
        }

        if (cmbCondition.Items.Count > 3)
        {
            cmbCondition.SelectedIndex = 3; // "Good"
        }
    }

    private void PopulateStatusFilter()
    {
        _suppressEvents = true;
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
            _suppressEvents = false;
        }
    }

    private void ReloadFormDropdowns()
    {
        if (_services == null)
        {
            return;
        }

        _suppressEvents = true;
        try
        {
            long? previousSellerId = (cmbSeller.SelectedItem as Seller)?.SellerId;
            List<Seller> activeSellers = _services.Sellers.Search(activeOnly: true);

            cmbSeller.Items.Clear();
            foreach (Seller seller in activeSellers)
            {
                cmbSeller.Items.Add(seller);
            }

            if (activeSellers.Count > 0)
            {
                int selectedIndex = 0;
                if (previousSellerId.HasValue)
                {
                    int matchIndex = activeSellers.FindIndex(s => s.SellerId == previousSellerId.Value);
                    if (matchIndex >= 0)
                    {
                        selectedIndex = matchIndex;
                    }
                }

                cmbSeller.SelectedIndex = selectedIndex;
            }

            string currentCategoryText = cmbCategory.Text;
            List<string> categories = new List<string>(_services.Inventory.GetCategories());
            foreach (string defaultCat in DefaultCategories)
            {
                if (!categories.Contains(defaultCat, StringComparer.OrdinalIgnoreCase))
                {
                    categories.Add(defaultCat);
                }
            }

            categories.Sort(StringComparer.OrdinalIgnoreCase);
            cmbCategory.Items.Clear();
            foreach (string cat in categories)
            {
                cmbCategory.Items.Add(cat);
            }

            cmbCategory.Text = currentCategoryText;
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    private void ReloadFilterDropdowns()
    {
        if (_services == null)
        {
            return;
        }

        long? selectedSellerId = (cmbSellerFilter.SelectedItem as FilterOption<long?>)?.Value;
        string? selectedCategory = (cmbCategoryFilter.SelectedItem as FilterOption<string?>)?.Value;

        _suppressEvents = true;
        try
        {
            cmbSellerFilter.Items.Clear();
            cmbSellerFilter.Items.Add(new FilterOption<long?>("All Sellers", null));
            foreach (Seller seller in _services.Sellers.Search())
            {
                cmbSellerFilter.Items.Add(new FilterOption<long?>(seller.DisplayText, seller.SellerId));
            }

            SelectFilterOption(cmbSellerFilter, selectedSellerId);

            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add(new FilterOption<string?>("All Categories", null));
            foreach (string cat in _services.Inventory.GetCategories())
            {
                cmbCategoryFilter.Items.Add(new FilterOption<string?>(cat, cat));
            }

            SelectFilterOption(cmbCategoryFilter, selectedCategory);
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    private void LoadItems(long? selectItemId)
    {
        if (_services == null)
        {
            return;
        }

        ItemFilter filter = new ItemFilter();
        filter.SearchText = txtSearch.Text;
        filter.SellerId = (cmbSellerFilter.SelectedItem as FilterOption<long?>)?.Value;
        filter.Category = (cmbCategoryFilter.SelectedItem as FilterOption<string?>)?.Value;
        filter.Status = (cmbStatusFilter.SelectedItem as FilterOption<ItemStatus?>)?.Value;

        List<Item> items = _services.Inventory.Search(filter);
        GridHelper.Bind(gridItems, items, i => i.ItemId);

        bool hasItems = items.Count > 0;
        lblNoItems.Visible = !hasItems;
        if (!hasItems)
        {
            lblNoItems.BringToFront();
        }

        int availableCount = 0;
        foreach (Item item in items)
        {
            if (item.Status == ItemStatus.Available)
            {
                availableCount++;
            }
        }

        lblItemSummary.Text = $"{items.Count} item(s) shown ({availableCount} available)";

        if (selectItemId.HasValue && GridHelper.Select<Item>(gridItems, i => i.ItemId == selectItemId.Value))
        {
            LoadItemIntoForm(GridHelper.Selected<Item>(gridItems));
        }
        else
        {
            ClearForm();
        }
    }

    private void LoadItemIntoForm(Item? item)
    {
        _selectedItem = item;
        if (item == null)
        {
            ClearForm();
            return;
        }

        // Seller is fixed after listing, so show a read-only text box instead of the dropdown.
        cmbSeller.Visible = false;
        txtSellerFixed.Visible = true;
        txtSellerFixed.Text = item.SellerIsActive ? item.SellerName : item.SellerName + " (inactive)";

        txtItemCode.Text = item.ItemCode;
        txtItemName.Text = item.Name;
        cmbCategory.Text = item.Category;
        cmbCondition.Text = item.Condition;
        txtAskingPrice.Text = Money.FormatForInput(item.AskingPriceCents);
        txtCommission.Text = Money.FormatRateForInput(item.CommissionBasisPoints);

        bool editable = item.Status == ItemStatus.Available;
        SetInputsEditable(editable);

        if (item.Status == ItemStatus.Available)
        {
            lblItemStatusNote.Text = "Status: Available (editable; seller fixed)";
        }
        else if (item.Status == ItemStatus.Sold)
        {
            string soldPrice = item.SalePriceCents.HasValue ? Money.Format(item.SalePriceCents.Value) : "-";
            lblItemStatusNote.Text = $"Status: Sold for {soldPrice}\nSold items cannot be edited.";
        }
        else
        {
            lblItemStatusNote.Text = "Status: Withdrawn\nWithdrawn items cannot be edited or sold.";
        }

        UpdateButtons();
    }

    private void ClearForm()
    {
        _selectedItem = null;
        gridItems.ClearSelection();

        cmbSeller.Visible = true;
        txtSellerFixed.Visible = false;
        SetInputsEditable(true);

        txtItemCode.Clear();
        txtItemName.Clear();
        cmbCategory.Text = string.Empty;
        if (cmbCondition.Items.Count > 3)
        {
            cmbCondition.SelectedIndex = 3; // "Good"
        }

        txtAskingPrice.Clear();
        PrefillCommissionFromSelectedSeller();

        if (cmbSeller.Items.Count == 0)
        {
            lblItemStatusNote.Text = "No active sellers. Add a seller first.";
        }
        else
        {
            lblItemStatusNote.Text = "Mode: New Listing (Available)\nCommission prefills from seller default.";
        }

        UpdateButtons();
    }

    private void SetInputsEditable(bool editable)
    {
        txtItemCode.ReadOnly = !editable;
        txtItemName.ReadOnly = !editable;
        cmbCategory.Enabled = editable;
        cmbCondition.Enabled = editable;
        txtAskingPrice.ReadOnly = !editable;
        txtCommission.ReadOnly = !editable;
    }

    private void PrefillCommissionFromSelectedSeller()
    {
        if (cmbSeller.SelectedItem is Seller seller)
        {
            txtCommission.Text = Money.FormatRateForInput(seller.DefaultCommissionBasisPoints);
        }
        else
        {
            txtCommission.Text = "20.00";
        }
    }

    private void UpdateButtons()
    {
        bool isNewMode = _selectedItem == null;
        bool isAvailableSelected = _selectedItem != null && _selectedItem.Status == ItemStatus.Available;

        btnAddItem.Enabled = !_isSaving && isNewMode && cmbSeller.Items.Count > 0;
        btnUpdateItem.Enabled = !_isSaving && isAvailableSelected;
        btnWithdrawItem.Enabled = !_isSaving && isAvailableSelected;
        btnSellItem.Enabled = !_isSaving && isAvailableSelected;
        btnClearFields.Enabled = !_isSaving;
    }

    private bool SaveItem(bool isNew)
    {
        if (_isSaving || _services == null)
        {
            return false;
        }

        long sellerId;
        if (isNew)
        {
            if (cmbSeller.SelectedItem is not Seller selectedSeller)
            {
                UiPrompts.Warn(FindForm(), "Select an active seller for this item.", "Validation Error");
                cmbSeller.Focus();
                return false;
            }

            sellerId = selectedSeller.SellerId;
        }
        else
        {
            if (_selectedItem == null)
            {
                UiPrompts.Warn(FindForm(), "Select an available item to update.");
                return false;
            }

            sellerId = _selectedItem.SellerId;
        }

        if (!Money.TryParsePrice(txtAskingPrice.Text, out long askingPriceCents, out string priceError))
        {
            UiPrompts.Warn(FindForm(), priceError, "Validation Error");
            txtAskingPrice.Focus();
            txtAskingPrice.SelectAll();
            return false;
        }

        if (!Money.TryParseRate(txtCommission.Text, out int commissionBp, out string rateError))
        {
            UiPrompts.Warn(FindForm(), rateError, "Validation Error");
            txtCommission.Focus();
            txtCommission.SelectAll();
            return false;
        }

        ItemInput input = new ItemInput();
        input.ItemCode = txtItemCode.Text;
        input.SellerId = sellerId;
        input.Name = txtItemName.Text;
        input.Category = cmbCategory.Text;
        input.Condition = cmbCondition.Text;
        input.AskingPriceCents = askingPriceCents;
        input.CommissionBasisPoints = commissionBp;

        _isSaving = true;
        UpdateButtons();
        UseWaitCursor = true;
        try
        {
            if (isNew)
            {
                long newId = _services.Inventory.AddItem(input);
                ReloadFormDropdowns();
                ReloadFilterDropdowns();
                LoadItems(newId);
                DataChanged?.Invoke(this, $"Added item '{input.ItemCode.Trim()}'.");
            }
            else
            {
                long existingId = _selectedItem!.ItemId;
                _services.Inventory.UpdateItem(existingId, input);
                ReloadFormDropdowns();
                ReloadFilterDropdowns();
                LoadItems(existingId);
                DataChanged?.Invoke(this, $"Updated item '{input.ItemCode.Trim()}'.");
            }

            return true;
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message, "Validation Error");
            FocusField(ex.Field);
            return false;
        }
        catch (Exception ex)
        {
            UiPrompts.SaveFailed(FindForm(), ex);
            return false;
        }
        finally
        {
            _isSaving = false;
            UseWaitCursor = false;
            UpdateButtons();
        }
    }

    private void FocusField(string? field)
    {
        if (field == nameof(ItemInput.ItemCode)) { txtItemCode.Focus(); txtItemCode.SelectAll(); }
        else if (field == nameof(ItemInput.SellerId)) { cmbSeller.Focus(); }
        else if (field == nameof(ItemInput.Name)) { txtItemName.Focus(); txtItemName.SelectAll(); }
        else if (field == nameof(ItemInput.Category)) { cmbCategory.Focus(); }
        else if (field == nameof(ItemInput.Condition)) { cmbCondition.Focus(); }
        else if (field == nameof(ItemInput.AskingPriceCents)) { txtAskingPrice.Focus(); txtAskingPrice.SelectAll(); }
        else if (field == nameof(ItemInput.CommissionBasisPoints)) { txtCommission.Focus(); txtCommission.SelectAll(); }
    }

    private static void SelectFilterOption<T>(ComboBox combo, T value)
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

    private void CmbSeller_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressEvents && _selectedItem == null)
        {
            PrefillCommissionFromSelectedSeller();
        }
    }

    private void GridItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            LoadItemIntoForm(GridHelper.Selected<Item>(gridItems));
        }
    }

    private void BtnAddItem_Click(object? sender, EventArgs e) { SaveItem(isNew: true); }
    private void BtnUpdateItem_Click(object? sender, EventArgs e) { SaveItem(isNew: false); }

    private void BtnClearFields_Click(object? sender, EventArgs e)
    {
        ClearForm();
        txtItemCode.Focus();
    }

    private void BtnWithdrawItem_Click(object? sender, EventArgs e)
    {
        if (_isSaving || _services == null || _selectedItem == null)
        {
            return;
        }

        Item item = _selectedItem;
        string prompt = $"Withdraw item {item.ItemCode} ({item.Name}) belonging to {item.SellerName}?\n\nWithdrawn items cannot be sold or edited, and the record will be preserved.";
        if (!UiPrompts.Confirm(FindForm(), prompt, "Confirm Item Withdrawal"))
        {
            return;
        }

        _isSaving = true;
        UpdateButtons();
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
            UpdateButtons();
        }
    }

    private void BtnSellItem_Click(object? sender, EventArgs e)
    {
        if (_selectedItem != null && _selectedItem.Status == ItemStatus.Available)
        {
            NavigateRequested?.Invoke(this, new UI.NavigateEventArgs(ViewKeys.Sales, _selectedItem.ItemId));
        }
    }

    private void FilterCombo_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressEvents)
        {
            LoadItems(null);
        }
    }

    private void BtnSearch_Click(object? sender, EventArgs e) { LoadItems(null); }

    private void BtnShowAll_Click(object? sender, EventArgs e)
    {
        _suppressEvents = true;
        try
        {
            txtSearch.Clear();
            if (cmbSellerFilter.Items.Count > 0) cmbSellerFilter.SelectedIndex = 0;
            if (cmbCategoryFilter.Items.Count > 0) cmbCategoryFilter.SelectedIndex = 0;
            if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 0;
        }
        finally
        {
            _suppressEvents = false;
        }

        LoadItems(null);
    }

    private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            LoadItems(null);
        }
    }
}
