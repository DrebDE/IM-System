using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>
/// Payouts screen: record payouts on the left, and view unpaid sellers,
/// included unpaid sales preview, and payout history on the right.
/// </summary>
public partial class PayoutsView : UserControl, IAppView
{
    private AppServices? _services;
    private PayoutPreview? _currentPreview;
    private bool _isBinding;
    private bool _isSaving;

    public PayoutsView()
    {
        InitializeComponent();
        GridHelper.ConfigureReadOnly(gridSellersOwed);
        GridHelper.ConfigureReadOnly(gridUnpaidSales);
        GridHelper.ConfigureReadOnly(gridPayoutHistory);
    }

    internal event EventHandler<string>? DataChanged;

    internal int SellersOwedCount { get { return GridHelper.RowCount(gridSellersOwed); } }
    internal int UnpaidSalesRowCount { get { return GridHelper.RowCount(gridUnpaidSales); } }
    internal int PayoutHistoryRowCount { get { return GridHelper.RowCount(gridPayoutHistory); } }
    internal string PreviewTotalText { get { return lblPreviewTotal.Text; } }

    public void Initialize(AppServices services)
    {
        _services = services;
        cmbPaymentMethod.Items.Clear();
        foreach (string method in PayoutService.PaymentMethods)
        {
            cmbPaymentMethod.Items.Add(method);
        }

        if (cmbPaymentMethod.Items.Count > 0)
        {
            cmbPaymentMethod.SelectedIndex = 0;
        }
    }

    public void RefreshView()
    {
        if (_services == null)
        {
            return;
        }

        SellerBalance? current = GridHelper.Selected<SellerBalance>(gridSellersOwed);
        long? keepSellerId = current != null ? current.SellerId : null;
        LoadSellersOwed(keepSellerId);
        LoadPayoutHistory();
    }

    internal bool SelectSellerForTest(long sellerId)
    {
        bool found = GridHelper.Select<SellerBalance>(gridSellersOwed, b => b.SellerId == sellerId);
        if (found)
        {
            LoadPreviewForSelectedSeller();
        }

        return found;
    }

    internal bool RecordPayoutForTest(string paymentMethod, string? reference = null)
    {
        cmbPaymentMethod.Text = paymentMethod;
        txtReference.Text = reference ?? string.Empty;
        return RecordPayoutCore();
    }

    private void LoadSellersOwed(long? selectSellerId)
    {
        if (_services == null)
        {
            return;
        }

        _isBinding = true;
        try
        {
            List<SellerBalance> balances = _services.Payouts.GetSellersWithBalances();
            GridHelper.Bind(gridSellersOwed, balances, b => b.SellerId);
            if (selectSellerId.HasValue)
            {
                GridHelper.Select<SellerBalance>(gridSellersOwed, b => b.SellerId == selectSellerId.Value);
            }

            bool hasBalances = balances.Count > 0;
            lblNoSellersOwed.Visible = !hasBalances;
            if (!hasBalances)
            {
                lblNoSellersOwed.BringToFront();
            }
        }
        finally
        {
            _isBinding = false;
        }

        LoadPreviewForSelectedSeller();
    }

    private void LoadPreviewForSelectedSeller()
    {
        if (_services == null)
        {
            return;
        }

        SellerBalance? selected = GridHelper.Selected<SellerBalance>(gridSellersOwed);
        if (selected == null)
        {
            ApplyPreview(null);
            return;
        }

        PayoutPreview preview = _services.Payouts.GetPreview(selected.SellerId);
        ApplyPreview(preview);
    }

    private void ApplyPreview(PayoutPreview? preview)
    {
        _currentPreview = preview;
        if (preview == null)
        {
            lblSelectedSeller.Text = "Select a seller with an unpaid balance on the right.";
            lblPreviewTotal.Text = "Payout Total: $0.00";
            GridHelper.Bind(gridUnpaidSales, Array.Empty<SaleRecord>());
            lblNoUnpaidSales.Text = "Select a seller to preview their unpaid sales.";
            lblNoUnpaidSales.Visible = true;
            lblNoUnpaidSales.BringToFront();
            btnRecordPayout.Enabled = false;
            return;
        }

        string statusSuffix = preview.SellerIsActive ? "Active" : "Inactive";
        lblSelectedSeller.Text = $"Seller: {preview.SellerName} ({statusSuffix})\nUnpaid sales included: {preview.Sales.Count}";
        lblPreviewTotal.Text = "Payout Total: " + Money.Format(preview.TotalCents);
        GridHelper.Bind(gridUnpaidSales, preview.Sales, s => s.SaleId);

        bool hasDue = preview.HasAmountDue;
        lblNoUnpaidSales.Visible = !hasDue;
        if (!hasDue)
        {
            lblNoUnpaidSales.Text = $"{preview.SellerName} has no unpaid sales with a positive seller share.";
            lblNoUnpaidSales.BringToFront();
        }

        btnRecordPayout.Enabled = hasDue && !_isSaving;
    }

    private void LoadPayoutHistory()
    {
        if (_services == null)
        {
            return;
        }

        List<PayoutRecord> history = _services.Payouts.GetPayoutHistory();
        GridHelper.Bind(gridPayoutHistory, history, p => p.PayoutId);

        bool hasHistory = history.Count > 0;
        lblNoPayoutHistory.Visible = !hasHistory;
        if (!hasHistory)
        {
            lblNoPayoutHistory.BringToFront();
        }
    }

    private bool RecordPayoutCore()
    {
        if (_isSaving || _services == null)
        {
            return false;
        }

        if (_currentPreview == null || !_currentPreview.HasAmountDue)
        {
            UiPrompts.Warn(FindForm(), "Select a seller with an unpaid balance greater than $0.00.");
            return false;
        }

        string method = cmbPaymentMethod.Text.Trim();
        if (method.Length == 0)
        {
            UiPrompts.Warn(FindForm(), "Select or enter a payment method.", "Validation Error");
            cmbPaymentMethod.Focus();
            return false;
        }

        PayoutPreview snapshot = _currentPreview;
        List<string> lines = new List<string>();
        foreach (SaleRecord sale in snapshot.Sales)
        {
            lines.Add($"  - Sale #{sale.SaleId}: {sale.ItemCode} ({sale.ItemName}) - {Money.Format(sale.SellerShareCents)}");
        }

        string referenceText = string.IsNullOrWhiteSpace(txtReference.Text) ? "(none)" : txtReference.Text.Trim();
        string confirmMessage =
            $"Confirm recording this payout (paid outside the application)?\n\n" +
            $"Seller: {snapshot.SellerName}" + (snapshot.SellerIsActive ? string.Empty : " (Inactive)") + "\n" +
            $"Total Payout: {Money.Format(snapshot.TotalCents)}\n" +
            $"Payment Method: {method}\n" +
            $"Reference / Note: {referenceText}\n\n" +
            $"Included Sales ({snapshot.Sales.Count}):\n" + string.Join("\n", lines);

        if (!UiPrompts.Confirm(FindForm(), confirmMessage, "Confirm Payout"))
        {
            return false;
        }

        _isSaving = true;
        btnRecordPayout.Enabled = false;
        UseWaitCursor = true;
        try
        {
            PayoutRequest request = new PayoutRequest
            {
                SellerId = snapshot.SellerId,
                ExpectedSaleIds = snapshot.SaleIds,
                ExpectedTotalCents = snapshot.TotalCents,
                PaymentMethod = method,
                ReferenceOrNote = txtReference.Text,
            };

            PayoutRecord saved = _services.Payouts.RecordPayout(request);
            txtReference.Clear();
            LoadSellersOwed(null);
            LoadPayoutHistory();
            GridHelper.Select<PayoutRecord>(gridPayoutHistory, p => p.PayoutId == saved.PayoutId);
            DataChanged?.Invoke(this, $"Recorded payout #{saved.PayoutId} to {saved.SellerName} ({Money.Format(saved.TotalAmountCents)}).");
            return true;
        }
        catch (PayoutPreviewChangedException ex)
        {
            // Eligible sales changed before saving: show refreshed preview and require a new confirmation.
            LoadSellersOwed(snapshot.SellerId);
            ApplyPreview(ex.CurrentPreview);
            LoadPayoutHistory();
            UiPrompts.Warn(FindForm(), ex.Message, "Payout Preview Updated");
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
            btnRecordPayout.Enabled = _currentPreview != null && _currentPreview.HasAmountDue;
        }
    }

    private void GridSellersOwed_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
        {
            LoadPreviewForSelectedSeller();
        }
    }

    private void BtnRefreshPreview_Click(object? sender, EventArgs e) { RefreshView(); }
    private void BtnRecordPayout_Click(object? sender, EventArgs e) { RecordPayoutCore(); }
}
