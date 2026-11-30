using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>
/// Sales screen: find/select an Available item and record a sale on the left,
/// and search/filter recorded sales history on the right.
/// </summary>
public partial class SalesView : UserControl, IAppView
{
    private AppServices? _services;
    private Item? _selectedItem;
    private bool _suppressEvents;
    private bool _isSaving;

    public SalesView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridSalesHistory);
    }

    internal event EventHandler<string>? DataChanged;

    internal Item? CurrentSelectedItem { get { return _selectedItem; } }
    internal string PreviewPriceText { get { return lblPreviewPrice.Text; } }
    internal string PreviewRateText { get { return lblPreviewRate.Text; } }
    internal string PreviewCommissionText { get { return lblPreviewCommission.Text; } }
    internal string PreviewSellerShareText { get { return lblPreviewSellerShare.Text; } }
    internal int HistoryRowCount { get { return GridHelper.RowCount(gridSalesHistory); } }
    internal string ActualPriceInputText { get { return txtActualPrice.Text; } }

    public void Initialize(AppServices services)
    {
        _services = services;
        DateOnly today = services.Reports.Today;
        dtpFrom.Value = today.AddDays(-30).ToDateTime(TimeOnly.MinValue);
        dtpTo.Value = today.ToDateTime(TimeOnly.MinValue);
    }

    public void RefreshView()
    {
        if (_services == null)
        {
            return;
        }

        long? keepId = _selectedItem != null ? _selectedItem.ItemId : null;
        ReloadAvailableItems(keepId);
        ReloadHistorySellerFilter();
        LoadSalesHistory();
    }

    public void PreselectItem(long itemId)
    {
        ReloadAvailableItems(itemId);
        txtActualPrice.Focus();
        txtActualPrice.SelectAll();
    }

    internal bool FindByCodeForTest(string code)
    {
        txtFindCode.Text = code;
        return FindItemByCodeCore();
    }

    internal void SetActualPriceForTest(string priceText)
    {
        txtActualPrice.Text = priceText;
    }

    internal bool RecordSaleForTest()
    {
        return RecordSaleCore();
    }

    internal void FilterHistoryForTest(DateOnly? from = null, DateOnly? to = null, long? sellerId = null, string? itemText = null)
    {
        _suppressEvents = true;
        try
        {
            chkFilterDates.Checked = from.HasValue || to.HasValue;
            dtpFrom.Enabled = chkFilterDates.Checked;
            dtpTo.Enabled = chkFilterDates.Checked;
            if (from.HasValue) dtpFrom.Value = from.Value.ToDateTime(TimeOnly.MinValue);
            if (to.HasValue) dtpTo.Value = to.Value.ToDateTime(TimeOnly.MinValue);
            SelectSellerOption(sellerId);
            txtHistoryItem.Text = itemText ?? string.Empty;
        }
        finally
        {
            _suppressEvents = false;
        }

        LoadSalesHistory();
    }

    private void ReloadAvailableItems(long? selectItemId)
    {
        if (_services == null)
        {
            return;
        }

        _suppressEvents = true;
        try
        {
            List<Item> available = _services.Inventory.GetAvailableItems();
            cmbAvailableItems.Items.Clear();
            foreach (Item item in available)
            {
                cmbAvailableItems.Items.Add(item);
            }

            Item? match = null;
            if (selectItemId.HasValue)
            {
                foreach (Item item in available)
                {
                    if (item.ItemId == selectItemId.Value)
                    {
                        match = item;
                        break;
                    }
                }
            }

            if (match == null && available.Count > 0)
            {
                match = available[0];
            }

            if (match != null)
            {
                bool changedItem = _selectedItem == null || _selectedItem.ItemId != match.ItemId;
                cmbAvailableItems.SelectedItem = match;
                ApplySelectedItem(match, resetPrice: changedItem || string.IsNullOrWhiteSpace(txtActualPrice.Text));
            }
            else
            {
                cmbAvailableItems.SelectedIndex = -1;
                ApplySelectedItem(null, resetPrice: true);
            }
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    private void ApplySelectedItem(Item? item, bool resetPrice)
    {
        _selectedItem = item;
        if (item == null)
        {
            lblItemDetails.Text = "No available items to sell. Add an item in Inventory first.";
            txtActualPrice.Text = string.Empty;
            txtActualPrice.Enabled = false;
            UpdatePreview();
            return;
        }

        string sellerText = item.SellerIsActive ? item.SellerName : item.SellerName + " (inactive - still sellable)";
        lblItemDetails.Text =
            $"Seller: {sellerText}\n" +
            $"Category: {item.Category} ({item.Condition})\n" +
            $"Asking: {Money.Format(item.AskingPriceCents)} | Rate: {Money.FormatRate(item.CommissionBasisPoints)}";

        txtActualPrice.Enabled = true;
        if (resetPrice)
        {
            txtActualPrice.Text = Money.FormatForInput(item.AskingPriceCents);
        }

        UpdatePreview();
    }

    private void UpdatePreview()
    {
        if (_selectedItem == null)
        {
            lblPreviewPrice.Text = "-";
            lblPreviewRate.Text = "-";
            lblPreviewCommission.Text = "-";
            lblPreviewSellerShare.Text = "-";
            lblPreviewStatus.Text = string.Empty;
            btnRecordSale.Enabled = false;
            return;
        }

        lblPreviewRate.Text = Money.FormatRate(_selectedItem.CommissionBasisPoints);

        if (!Money.TryParsePrice(txtActualPrice.Text, out long priceCents, out string error))
        {
            lblPreviewPrice.Text = "-";
            lblPreviewCommission.Text = "-";
            lblPreviewSellerShare.Text = "-";
            lblPreviewStatus.Text = error;
            btnRecordSale.Enabled = !_isSaving;
            return;
        }

        SaleAmounts preview = SaleService.Preview(_selectedItem, priceCents);
        lblPreviewPrice.Text = Money.Format(preview.SalePriceCents);
        lblPreviewRate.Text = Money.FormatRate(preview.CommissionBasisPoints);
        lblPreviewCommission.Text = Money.Format(preview.CommissionCents);
        lblPreviewSellerShare.Text = Money.Format(preview.SellerShareCents);
        lblPreviewStatus.Text = preview.SellerShareCents == 0
            ? "100% commission: $0.00 seller share (no payout due)."
            : string.Empty;
        btnRecordSale.Enabled = !_isSaving;
    }

    private bool FindItemByCodeCore()
    {
        if (_services == null)
        {
            return false;
        }

        string code = txtFindCode.Text.Trim();
        if (code.Length == 0)
        {
            UiPrompts.Warn(FindForm(), "Enter an item code to find.");
            txtFindCode.Focus();
            return false;
        }

        Item? found = _services.Inventory.FindByCode(code);
        if (found == null)
        {
            UiPrompts.Warn(FindForm(), $"No item was found with code '{code}'.");
            txtFindCode.Focus();
            txtFindCode.SelectAll();
            return false;
        }

        if (found.Status != ItemStatus.Available)
        {
            string message = found.Status == ItemStatus.Sold
                ? $"Item {found.ItemCode} ({found.Name}) has already been sold and cannot be sold again."
                : $"Item {found.ItemCode} ({found.Name}) is Withdrawn and cannot be sold.";
            UiPrompts.Warn(FindForm(), message);
            txtFindCode.Focus();
            txtFindCode.SelectAll();
            return false;
        }

        ReloadAvailableItems(found.ItemId);
        txtActualPrice.Focus();
        txtActualPrice.SelectAll();
        return true;
    }

    private bool RecordSaleCore()
    {
        if (_isSaving || _services == null)
        {
            return false;
        }

        if (_selectedItem == null)
        {
            UiPrompts.Warn(FindForm(), "Select an available item to sell.");
            return false;
        }

        if (!Money.TryParsePrice(txtActualPrice.Text, out long salePriceCents, out string priceError))
        {
            UiPrompts.Warn(FindForm(), priceError, "Validation Error");
            txtActualPrice.Focus();
            txtActualPrice.SelectAll();
            return false;
        }

        Item snapshot = _selectedItem;
        SaleAmounts preview = SaleService.Preview(snapshot, salePriceCents);

        string confirmText =
            $"Confirm recording this sale?\n\n" +
            $"Item: {snapshot.ItemCode} - {snapshot.Name}\n" +
            $"Seller: {snapshot.SellerName}\n" +
            $"Actual Sale Price: {Money.Format(preview.SalePriceCents)}\n" +
            $"Commission Rate: {Money.FormatRate(preview.CommissionBasisPoints)}\n" +
            $"Store Commission: {Money.Format(preview.CommissionCents)}\n" +
            $"Seller Share: {Money.Format(preview.SellerShareCents)}";

        if (!UiPrompts.Confirm(FindForm(), confirmText, "Confirm Sale"))
        {
            return false;
        }

        _isSaving = true;
        btnRecordSale.Enabled = false;
        UseWaitCursor = true;
        try
        {
            SaleRequest request = new SaleRequest
            {
                ItemId = snapshot.ItemId,
                SalePriceCents = salePriceCents,
                ExpectedCommissionBasisPoints = snapshot.CommissionBasisPoints,
            };

            SaleRecord saved = _services.Sales.RecordSale(request);
            txtFindCode.Clear();
            _selectedItem = null;
            ReloadAvailableItems(null);
            LoadSalesHistory();
            DataChanged?.Invoke(this, $"Recorded sale #{saved.SaleId} for {saved.ItemCode} ({Money.Format(saved.SalePriceCents)}).");
            return true;
        }
        catch (SaleConflictException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message, "Sale Could Not Be Recorded");
            Item? latest = _services.Inventory.FindByCode(snapshot.ItemCode);
            long? keepId = (latest != null && latest.Status == ItemStatus.Available) ? latest.ItemId : null;
            string enteredPrice = txtActualPrice.Text;
            ReloadAvailableItems(keepId);
            if (keepId.HasValue)
            {
                txtActualPrice.Text = enteredPrice;
                UpdatePreview();
            }

            LoadSalesHistory();
            return false;
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message, "Validation Error");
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
            UpdatePreview();
        }
    }

    private void ReloadHistorySellerFilter()
    {
        if (_services == null)
        {
            return;
        }

        long? selectedSellerId = (cmbHistorySeller.SelectedItem as FilterOption<long?>)?.Value;
        _suppressEvents = true;
        try
        {
            cmbHistorySeller.Items.Clear();
            cmbHistorySeller.Items.Add(new FilterOption<long?>("All Sellers", null));
            foreach (Seller seller in _services.Sellers.Search())
            {
                cmbHistorySeller.Items.Add(new FilterOption<long?>(seller.DisplayText, seller.SellerId));
            }

            SelectSellerOption(selectedSellerId);
        }
        finally
        {
            _suppressEvents = false;
        }
    }

    private void SelectSellerOption(long? sellerId)
    {
        for (int i = 0; i < cmbHistorySeller.Items.Count; i++)
        {
            if (cmbHistorySeller.Items[i] is FilterOption<long?> opt && opt.Value == sellerId)
            {
                cmbHistorySeller.SelectedIndex = i;
                return;
            }
        }

        if (cmbHistorySeller.Items.Count > 0)
        {
            cmbHistorySeller.SelectedIndex = 0;
        }
    }

    private void LoadSalesHistory()
    {
        if (_services == null)
        {
            return;
        }

        SaleFilter filter = new SaleFilter();
        if (chkFilterDates.Checked)
        {
            filter.From = DateOnly.FromDateTime(dtpFrom.Value);
            filter.To = DateOnly.FromDateTime(dtpTo.Value);
        }

        filter.SellerId = (cmbHistorySeller.SelectedItem as FilterOption<long?>)?.Value;
        filter.ItemText = txtHistoryItem.Text;

        try
        {
            List<SaleRecord> sales = _services.Sales.Search(filter);
            GridHelper.Bind(gridSalesHistory, sales, s => s.SaleId);

            long gross = 0;
            long commission = 0;
            long sellerShare = 0;
            foreach (SaleRecord sale in sales)
            {
                gross += sale.SalePriceCents;
                commission += sale.CommissionCents;
                sellerShare += sale.SellerShareCents;
            }

            lblHistoryTotals.Text =
                $"{sales.Count} sale(s) | Gross: {Money.Format(gross)} | Store Commission: {Money.Format(commission)} | Seller Earnings: {Money.Format(sellerShare)}";

            bool hasSales = sales.Count > 0;
            lblNoHistory.Visible = !hasSales;
            if (!hasSales)
            {
                lblNoHistory.BringToFront();
            }
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message, "Invalid Date Range");
        }
    }

    private void BtnFindCode_Click(object? sender, EventArgs e) { FindItemByCodeCore(); }

    private void TxtFindCode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            FindItemByCodeCore();
        }
    }

    private void CmbAvailableItems_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressEvents)
        {
            ApplySelectedItem(cmbAvailableItems.SelectedItem as Item, resetPrice: true);
        }
    }

    private void BtnRefreshAvailable_Click(object? sender, EventArgs e)
    {
        long? keepId = _selectedItem != null ? _selectedItem.ItemId : null;
        ReloadAvailableItems(keepId);
    }

    private void TxtActualPrice_TextChanged(object? sender, EventArgs e) { UpdatePreview(); }
    private void BtnRecordSale_Click(object? sender, EventArgs e) { RecordSaleCore(); }

    private void ChkFilterDates_CheckedChanged(object? sender, EventArgs e)
    {
        dtpFrom.Enabled = chkFilterDates.Checked;
        dtpTo.Enabled = chkFilterDates.Checked;
        if (!_suppressEvents)
        {
            LoadSalesHistory();
        }
    }

    private void HistoryFilter_Changed(object? sender, EventArgs e)
    {
        if (!_suppressEvents)
        {
            LoadSalesHistory();
        }
    }

    private void TxtHistoryItem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            LoadSalesHistory();
        }
    }

    private void BtnSearchHistory_Click(object? sender, EventArgs e) { LoadSalesHistory(); }

    private void BtnShowAllHistory_Click(object? sender, EventArgs e)
    {
        _suppressEvents = true;
        try
        {
            chkFilterDates.Checked = false;
            dtpFrom.Enabled = false;
            dtpTo.Enabled = false;
            if (cmbHistorySeller.Items.Count > 0) cmbHistorySeller.SelectedIndex = 0;
            txtHistoryItem.Clear();
        }
        finally
        {
            _suppressEvents = false;
        }

        LoadSalesHistory();
    }
}
