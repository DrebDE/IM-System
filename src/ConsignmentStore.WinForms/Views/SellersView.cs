using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.Forms;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>Manage sellers, search by name or phone, toggle active status, and view seller history.</summary>
public partial class SellersView : UserControl, IAppView
{
    private AppServices? _services;
    private bool _isBinding;
    private bool _isSaving;

    public SellersView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridSellers);
        GridHelper.ConfigureReadOnly(gridSellerInventory);
        GridHelper.ConfigureReadOnly(gridSellerSales);
        GridHelper.ConfigureReadOnly(gridSellerPayouts);
        pnlSellerHeader.Resize += (_, _) => PositionBalanceLabel();
    }

    internal event EventHandler<string>? DataChanged;

    internal int SellerCount => GridHelper.RowCount(gridSellers);
    internal Seller? SelectedSeller => GridHelper.Selected<Seller>(gridSellers);
    internal string DisplayedBalanceText => lblSelectedBalance.Text;
    internal int SellerInventoryCount => GridHelper.RowCount(gridSellerInventory);
    internal int SellerSalesCount => GridHelper.RowCount(gridSellerSales);
    internal int SellerPayoutsCount => GridHelper.RowCount(gridSellerPayouts);

    public void Initialize(AppServices services)
    {
        _services = services;
    }

    public void RefreshView()
    {
        LoadSellers();
    }

    internal void SearchForTest(string text, bool includeInactive = true)
    {
        txtSearch.Text = text;
        chkIncludeInactive.Checked = includeInactive;
        LoadSellers();
    }

    internal bool SelectSellerForTest(long sellerId)
    {
        bool found = GridHelper.Select<Seller>(gridSellers, s => s.SellerId == sellerId);
        if (found)
        {
            LoadSelectedSellerDetails();
        }

        return found;
    }

    internal void ToggleSelectedSellerActiveForTest() => BtnToggleActive_Click(this, EventArgs.Empty);

    private void LoadSellers(long? selectSellerId = null)
    {
        if (_services is null)
        {
            return;
        }

        _isBinding = true;
        try
        {
            List<Seller> sellers = _services.Sellers.Search(txtSearch.Text, activeOnly: !chkIncludeInactive.Checked);
            GridHelper.Bind(gridSellers, sellers, s => s.SellerId);
            if (selectSellerId is { } wanted)
            {
                GridHelper.Select<Seller>(gridSellers, s => s.SellerId == wanted);
            }

            bool hasSellers = sellers.Count > 0;
            lblNoSellers.Visible = !hasSellers;
            if (!hasSellers)
            {
                lblNoSellers.BringToFront();
            }
        }
        finally
        {
            _isBinding = false;
        }

        LoadSelectedSellerDetails();
    }

    private void LoadSelectedSellerDetails()
    {
        Seller? seller = SelectedSeller;
        btnEditSeller.Enabled = seller is not null && !_isSaving;
        btnToggleActive.Enabled = seller is not null && !_isSaving;

        if (seller is null || _services is null)
        {
            btnToggleActive.Text = "Deactivate";
            lblSelectedSellerName.Text = "No seller selected";
            lblSelectedSellerMeta.Text = "Select a seller above to view inventory, sales, unpaid balance, and payout history.";
            lblSelectedBalance.Text = "Unpaid Balance: $0.00";
            PositionBalanceLabel();

            GridHelper.Bind(gridSellerInventory, Array.Empty<Item>());
            GridHelper.Bind(gridSellerSales, Array.Empty<SaleRecord>());
            GridHelper.Bind(gridSellerPayouts, Array.Empty<PayoutRecord>());
            tabInventory.Text = "Inventory (0)";
            tabSales.Text = "Sales (0)";
            tabPayouts.Text = "Payout History (0)";
            ShowEmptyOverlay(lblNoSellerItems, true);
            ShowEmptyOverlay(lblNoSellerSales, true);
            ShowEmptyOverlay(lblNoSellerPayouts, true);
            return;
        }

        btnToggleActive.Text = seller.IsActive ? "Deactivate" : "Reactivate";
        lblSelectedSellerName.Text = seller.IsActive
            ? seller.FullName
            : $"{seller.FullName} (Inactive)";

        string contact = string.Join("  |  ", new[]
        {
            $"Default Rate: {Money.FormatRate(seller.DefaultCommissionBasisPoints)}",
            string.IsNullOrWhiteSpace(seller.Phone) ? null : $"Phone: {seller.Phone}",
            string.IsNullOrWhiteSpace(seller.Email) ? null : $"Email: {seller.Email}",
            seller.IsActive ? "Active" : "Inactive (existing items can still sell & balances can still be paid)",
        }.Where(part => part is not null));
        lblSelectedSellerMeta.Text = contact;

        long balanceCents = _services.Sellers.GetUnpaidBalanceCents(seller.SellerId);
        lblSelectedBalance.Text = $"Unpaid Balance: {Money.Format(balanceCents)}";
        lblSelectedBalance.ForeColor = balanceCents > 0 ? Color.FromArgb(180, 83, 9) : Color.FromArgb(22, 101, 52);
        PositionBalanceLabel();

        List<Item> inventory = _services.Sellers.GetInventory(seller.SellerId);
        List<SaleRecord> sales = _services.Sellers.GetSales(seller.SellerId);
        List<PayoutRecord> payouts = _services.Sellers.GetPayouts(seller.SellerId);

        GridHelper.Bind(gridSellerInventory, inventory, i => i.ItemId);
        GridHelper.Bind(gridSellerSales, sales, s => s.SaleId);
        GridHelper.Bind(gridSellerPayouts, payouts, p => p.PayoutId);

        tabInventory.Text = $"Inventory ({inventory.Count})";
        tabSales.Text = $"Sales ({sales.Count})";
        tabPayouts.Text = $"Payout History ({payouts.Count})";

        ShowEmptyOverlay(lblNoSellerItems, inventory.Count == 0);
        ShowEmptyOverlay(lblNoSellerSales, sales.Count == 0);
        ShowEmptyOverlay(lblNoSellerPayouts, payouts.Count == 0);
    }

    private static void ShowEmptyOverlay(Label overlay, bool visible)
    {
        overlay.Visible = visible;
        if (visible)
        {
            overlay.BringToFront();
        }
    }

    private void PositionBalanceLabel()
    {
        lblSelectedBalance.Left = Math.Max(lblSelectedSellerName.Right + 16, pnlSellerHeader.ClientSize.Width - lblSelectedBalance.Width - 14);
    }

    private void BtnSearch_Click(object? sender, EventArgs e) => LoadSellers();

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        txtSearch.Clear();
        chkIncludeInactive.Checked = true;
        LoadSellers();
    }

    private void ChkIncludeInactive_CheckedChanged(object? sender, EventArgs e)
    {
        if (_services is not null)
        {
            LoadSellers();
        }
    }

    private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            LoadSellers();
        }
    }

    private void GridSellers_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
        {
            LoadSelectedSellerDetails();
        }
    }

    private void GridSellers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            BtnEditSeller_Click(sender, EventArgs.Empty);
        }
    }

    private void BtnAddSeller_Click(object? sender, EventArgs e)
    {
        if (_services is null)
        {
            return;
        }

        using var dialog = new SellerEditDialog(_services.Sellers);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            LoadSellers(dialog.SavedSellerId);
            DataChanged?.Invoke(this, "Seller added.");
        }
    }

    private void BtnEditSeller_Click(object? sender, EventArgs e)
    {
        if (_services is null || SelectedSeller is not { } seller)
        {
            return;
        }

        Seller fresh = _services.Sellers.GetSeller(seller.SellerId);
        using var dialog = new SellerEditDialog(_services.Sellers, fresh);
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            LoadSellers(dialog.SavedSellerId);
            DataChanged?.Invoke(this, $"Updated seller '{fresh.FullName}'.");
        }
    }

    private void BtnToggleActive_Click(object? sender, EventArgs e)
    {
        if (_isSaving || _services is null || SelectedSeller is not { } seller)
        {
            return;
        }

        bool makeActive = !seller.IsActive;
        string prompt = makeActive
            ? $"Reactivate seller '{seller.FullName}'?\n\nThey will be eligible to receive new inventory listings again."
            : $"Deactivate seller '{seller.FullName}'?\n\nInactive sellers cannot receive new listings, but their existing available items can still be sold and their unpaid balances can still be paid. All historical records are preserved.";

        if (!UiPrompts.Confirm(FindForm(), prompt, makeActive ? "Reactivate Seller" : "Deactivate Seller"))
        {
            return;
        }

        _isSaving = true;
        btnToggleActive.Enabled = false;
        try
        {
            _services.Sellers.SetActive(seller.SellerId, makeActive);
            LoadSellers(seller.SellerId);
            DataChanged?.Invoke(this, makeActive
                ? $"Seller '{seller.FullName}' reactivated."
                : $"Seller '{seller.FullName}' deactivated.");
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
            LoadSelectedSellerDetails();
        }
    }
}
