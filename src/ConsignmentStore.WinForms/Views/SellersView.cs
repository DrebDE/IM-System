using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>
/// Sellers screen: add/update/deactivate sellers on the left,
/// and search/view sellers plus their inventory, sales, unpaid balance, and payout history on the right.
/// </summary>
public partial class SellersView : UserControl, IAppView
{
    private AppServices? _services;
    private Seller? _selectedSeller;
    private bool _isSaving;

    public SellersView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridSellers);
        GridHelper.ConfigureReadOnly(gridSellerInventory);
        GridHelper.ConfigureReadOnly(gridSellerSales);
        GridHelper.ConfigureReadOnly(gridSellerPayouts);
    }

    internal event EventHandler<string>? DataChanged;

    internal int SellerCount { get { return GridHelper.RowCount(gridSellers); } }
    internal Seller? SelectedSeller { get { return _selectedSeller; } }
    internal string DisplayedBalanceText { get { return lblSelectedBalance.Text; } }
    internal int SellerInventoryCount { get { return GridHelper.RowCount(gridSellerInventory); } }
    internal int SellerSalesCount { get { return GridHelper.RowCount(gridSellerSales); } }
    internal int SellerPayoutsCount { get { return GridHelper.RowCount(gridSellerPayouts); } }
    internal string FullNameInputText { get { return txtFullName.Text; } }

    public void Initialize(AppServices services)
    {
        _services = services;
    }

    public void RefreshView()
    {
        long? keepId = _selectedSeller != null ? _selectedSeller.SellerId : null;
        LoadSellers(keepId);
    }

    internal long? AddSellerForTest(string fullName, string? phone, string? email, string commissionRate)
    {
        ClearForm();
        txtFullName.Text = fullName;
        txtPhone.Text = phone ?? string.Empty;
        txtEmail.Text = email ?? string.Empty;
        txtCommission.Text = commissionRate;
        if (SaveSeller(isNew: true) && _selectedSeller != null)
        {
            return _selectedSeller.SellerId;
        }

        return null;
    }

    internal bool UpdateSelectedSellerForTest(string fullName, string? phone, string? email, string commissionRate)
    {
        txtFullName.Text = fullName;
        txtPhone.Text = phone ?? string.Empty;
        txtEmail.Text = email ?? string.Empty;
        txtCommission.Text = commissionRate;
        return SaveSeller(isNew: false);
    }

    internal void SearchForTest(string text, bool includeInactive = true)
    {
        txtSearch.Text = text;
        chkIncludeInactive.Checked = includeInactive;
        LoadSellers(null);
    }

    internal bool SelectSellerForTest(long sellerId)
    {
        bool found = GridHelper.Select<Seller>(gridSellers, s => s.SellerId == sellerId);
        if (found)
        {
            LoadSellerIntoForm(GridHelper.Selected<Seller>(gridSellers));
        }

        return found;
    }

    internal void ToggleSelectedSellerActiveForTest()
    {
        BtnToggleActive_Click(this, EventArgs.Empty);
    }

    private void LoadSellers(long? selectSellerId)
    {
        if (_services == null)
        {
            return;
        }

        List<Seller> sellers = _services.Sellers.Search(txtSearch.Text, activeOnly: !chkIncludeInactive.Checked);
        GridHelper.Bind(gridSellers, sellers, s => s.SellerId);

        bool hasSellers = sellers.Count > 0;
        lblNoSellers.Visible = !hasSellers;
        if (!hasSellers)
        {
            lblNoSellers.BringToFront();
        }

        if (selectSellerId.HasValue && GridHelper.Select<Seller>(gridSellers, s => s.SellerId == selectSellerId.Value))
        {
            LoadSellerIntoForm(GridHelper.Selected<Seller>(gridSellers));
        }
        else
        {
            ClearForm();
        }
    }

    private void LoadSellerIntoForm(Seller? seller)
    {
        _selectedSeller = seller;

        if (seller == null || _services == null)
        {
            ClearDetailsPanels();
            UpdateButtons();
            return;
        }

        txtFullName.Text = seller.FullName;
        txtPhone.Text = seller.Phone ?? string.Empty;
        txtEmail.Text = seller.Email ?? string.Empty;
        txtCommission.Text = Money.FormatRateForInput(seller.DefaultCommissionBasisPoints);

        long balanceCents = _services.Sellers.GetUnpaidBalanceCents(seller.SellerId);
        lblSelectedSellerName.Text = seller.FullName;
        lblSelectedBalance.Text = "Unpaid Balance: " + Money.Format(balanceCents);
        lblSelectedStatus.Text = seller.IsActive
            ? "Status: Active (can receive new listings)"
            : "Status: Inactive (existing items can still sell & be paid)";

        List<Item> inventory = _services.Sellers.GetInventory(seller.SellerId);
        List<SaleRecord> sales = _services.Sellers.GetSales(seller.SellerId);
        List<PayoutRecord> payouts = _services.Sellers.GetPayouts(seller.SellerId);

        GridHelper.Bind(gridSellerInventory, inventory, i => i.ItemId);
        GridHelper.Bind(gridSellerSales, sales, s => s.SaleId);
        GridHelper.Bind(gridSellerPayouts, payouts, p => p.PayoutId);

        tabInventory.Text = $"Inventory ({inventory.Count})";
        tabSales.Text = $"Sales ({sales.Count})";
        tabPayouts.Text = $"Payout History ({payouts.Count})";

        ShowEmptyLabel(lblNoSellerItems, inventory.Count == 0);
        ShowEmptyLabel(lblNoSellerSales, sales.Count == 0);
        ShowEmptyLabel(lblNoSellerPayouts, payouts.Count == 0);

        UpdateButtons();
    }

    private void ClearForm()
    {
        _selectedSeller = null;
        gridSellers.ClearSelection();

        txtFullName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtCommission.Text = "20.00";

        ClearDetailsPanels();
        UpdateButtons();
    }

    private void ClearDetailsPanels()
    {
        lblSelectedSellerName.Text = "No seller selected";
        lblSelectedBalance.Text = "Unpaid Balance: $0.00";
        lblSelectedStatus.Text = "Click a seller row to edit or view history.";

        GridHelper.Bind(gridSellerInventory, Array.Empty<Item>());
        GridHelper.Bind(gridSellerSales, Array.Empty<SaleRecord>());
        GridHelper.Bind(gridSellerPayouts, Array.Empty<PayoutRecord>());

        tabInventory.Text = "Inventory (0)";
        tabSales.Text = "Sales (0)";
        tabPayouts.Text = "Payout History (0)";

        ShowEmptyLabel(lblNoSellerItems, true);
        ShowEmptyLabel(lblNoSellerSales, true);
        ShowEmptyLabel(lblNoSellerPayouts, true);
    }

    private void UpdateButtons()
    {
        bool hasSelection = _selectedSeller != null;
        btnAddSeller.Enabled = !_isSaving && !hasSelection;
        btnUpdateSeller.Enabled = !_isSaving && hasSelection;
        btnToggleActive.Enabled = !_isSaving && hasSelection;
        btnClearFields.Enabled = !_isSaving;
        btnToggleActive.Text = (_selectedSeller != null && !_selectedSeller.IsActive) ? "Reactivate" : "Deactivate";
    }

    private bool SaveSeller(bool isNew)
    {
        if (_isSaving || _services == null)
        {
            return false;
        }

        if (!isNew && _selectedSeller == null)
        {
            UiPrompts.Warn(FindForm(), "Select a seller from the table first.");
            return false;
        }

        if (!Money.TryParseRate(txtCommission.Text, out int basisPoints, out string rateError))
        {
            UiPrompts.Warn(FindForm(), rateError, "Validation Error");
            txtCommission.Focus();
            txtCommission.SelectAll();
            return false;
        }

        SellerInput input = new SellerInput();
        input.FullName = txtFullName.Text;
        input.Phone = txtPhone.Text;
        input.Email = txtEmail.Text;
        input.DefaultCommissionBasisPoints = basisPoints;

        _isSaving = true;
        UpdateButtons();
        UseWaitCursor = true;
        try
        {
            if (isNew)
            {
                long newId = _services.Sellers.AddSeller(input);
                LoadSellers(newId);
                DataChanged?.Invoke(this, $"Added seller '{input.FullName.Trim()}'.");
            }
            else
            {
                long existingId = _selectedSeller!.SellerId;
                _services.Sellers.UpdateSeller(existingId, input);
                LoadSellers(existingId);
                DataChanged?.Invoke(this, $"Updated seller '{input.FullName.Trim()}'.");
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
        if (field == nameof(SellerInput.FullName))
        {
            txtFullName.Focus();
            txtFullName.SelectAll();
        }
        else if (field == nameof(SellerInput.Phone))
        {
            txtPhone.Focus();
            txtPhone.SelectAll();
        }
        else if (field == nameof(SellerInput.Email))
        {
            txtEmail.Focus();
            txtEmail.SelectAll();
        }
        else if (field == nameof(SellerInput.DefaultCommissionBasisPoints))
        {
            txtCommission.Focus();
            txtCommission.SelectAll();
        }
    }

    private static void ShowEmptyLabel(Label label, bool visible)
    {
        label.Visible = visible;
        if (visible)
        {
            label.BringToFront();
        }
    }

    private void GridSellers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            LoadSellerIntoForm(GridHelper.Selected<Seller>(gridSellers));
        }
    }

    private void BtnAddSeller_Click(object? sender, EventArgs e) { SaveSeller(isNew: true); }
    private void BtnUpdateSeller_Click(object? sender, EventArgs e) { SaveSeller(isNew: false); }

    private void BtnClearFields_Click(object? sender, EventArgs e)
    {
        ClearForm();
        txtFullName.Focus();
    }

    private void BtnToggleActive_Click(object? sender, EventArgs e)
    {
        if (_isSaving || _services == null || _selectedSeller == null)
        {
            return;
        }

        Seller seller = _selectedSeller;
        bool makeActive = !seller.IsActive;
        string prompt = makeActive
            ? $"Reactivate seller '{seller.FullName}'?\n\nThey will be able to receive new inventory listings again."
            : $"Deactivate seller '{seller.FullName}'?\n\nInactive sellers cannot receive new listings, but their existing available items can still sell and their balances can still be paid.";

        if (!UiPrompts.Confirm(FindForm(), prompt, makeActive ? "Reactivate Seller" : "Deactivate Seller"))
        {
            return;
        }

        _isSaving = true;
        UpdateButtons();
        try
        {
            _services.Sellers.SetActive(seller.SellerId, makeActive);
            LoadSellers(seller.SellerId);
            DataChanged?.Invoke(this, makeActive
                ? $"Reactivated seller '{seller.FullName}'."
                : $"Deactivated seller '{seller.FullName}'.");
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(FindForm(), ex.Message);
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

    private void BtnSearch_Click(object? sender, EventArgs e) { LoadSellers(null); }

    private void BtnShowAll_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        chkIncludeInactive.Checked = true;
        LoadSellers(null);
    }

    private void ChkIncludeInactive_CheckedChanged(object? sender, EventArgs e)
    {
        if (_services != null)
        {
            LoadSellers(null);
        }
    }

    private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            LoadSellers(null);
        }
    }
}
