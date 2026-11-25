using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Views;

/// <summary>View sellers with unpaid balances, preview eligible sales, record payouts, and view payout history.</summary>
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
        pnlPreviewHeader.Resize += (_, _) => PositionTotalLabel();
    }

    internal event EventHandler<string>? DataChanged;

    internal int SellersOwedCount => GridHelper.RowCount(gridSellersOwed);
    internal int UnpaidSalesRowCount => GridHelper.RowCount(gridUnpaidSales);
    internal int PayoutHistoryRowCount => GridHelper.RowCount(gridPayoutHistory);
    internal PayoutPreview? CurrentPreview => _currentPreview;
    internal string PreviewTotalText => lblPreviewTotal.Text;
    internal bool RecordPayoutEnabled => btnRecordPayout.Enabled;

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
        if (_services is null)
        {
            return;
        }

        long? previouslySelectedSellerId = GridHelper.Selected<SellerBalance>(gridSellersOwed)?.SellerId;
        LoadSellersOwed(previouslySelectedSellerId);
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
        if (_services is null)
        {
            return;
        }

        _isBinding = true;
        try
        {
            List<SellerBalance> balances = _services.Payouts.GetSellersWithBalances();
            GridHelper.Bind(gridSellersOwed, balances, b => b.SellerId);
            if (selectSellerId is { } wanted)
            {
                GridHelper.Select<SellerBalance>(gridSellersOwed, b => b.SellerId == wanted);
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
        if (_services is null)
        {
            return;
        }

        SellerBalance? selected = GridHelper.Selected<SellerBalance>(gridSellersOwed);
        if (selected is null)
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
        if (preview is null)
        {
            lblSelectedSeller.Text = "No seller selected";
            lblPreviewTotal.Text = "Payout Total: $0.00";
            GridHelper.Bind(gridUnpaidSales, Array.Empty<SaleRecord>());
            lblNoUnpaidSales.Text = "Select a seller on the left to preview their unpaid sales.";
            lblNoUnpaidSales.Visible = true;
            lblNoUnpaidSales.BringToFront();
            btnRecordPayout.Enabled = false;
            PositionTotalLabel();
            return;
        }

        lblSelectedSeller.Text = preview.SellerIsActive
            ? $"{preview.SellerName} ({preview.Sales.Count} unpaid sale(s))"
            : $"{preview.SellerName} (Inactive - {preview.Sales.Count} unpaid sale(s))";
        lblPreviewTotal.Text = $"Payout Total: {Money.Format(preview.TotalCents)}";
        GridHelper.Bind(gridUnpaidSales, preview.Sales, s => s.SaleId);

        bool hasDue = preview.HasAmountDue;
        lblNoUnpaidSales.Visible = !hasDue;
        if (!hasDue)
        {
            lblNoUnpaidSales.Text = $"{preview.SellerName} has no unpaid sales with a positive seller share.";
            lblNoUnpaidSales.BringToFront();
        }

        btnRecordPayout.Enabled = hasDue && !_isSaving;
        PositionTotalLabel();
    }

    private void LoadPayoutHistory()
    {
        if (_services is null)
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
        if (_isSaving || _services is null)
        {
            return false;
        }

        if (_currentPreview is null || !_currentPreview.HasAmountDue)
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
        string includedSummary = string.Join("\n", snapshot.Sales.Select(s =>
            $"  - Sale #{s.SaleId}: {s.ItemCode} ({s.ItemName}) - Seller Share {Money.Format(s.SellerShareCents)}"));

        string referenceText = string.IsNullOrWhiteSpace(txtReference.Text) ? "(none)" : txtReference.Text.Trim();
        string confirmMessage =
            $"Confirm recording this payout (paid outside the application)?\n\n" +
            $"Seller: {snapshot.SellerName}" + (snapshot.SellerIsActive ? string.Empty : " (Inactive)") + "\n" +
            $"Total Payout: {Money.Format(snapshot.TotalCents)}\n" +
            $"Payment Method: {method}\n" +
            $"Reference / Note: {referenceText}\n\n" +
            $"Included Sales ({snapshot.Sales.Count}):\n{includedSummary}";

        if (!UiPrompts.Confirm(FindForm(), confirmMessage, "Confirm Payout"))
        {
            return false;
        }

        _isSaving = true;
        btnRecordPayout.Enabled = false;
        UseWaitCursor = true;
        try
        {
            PayoutRecord saved = _services.Payouts.RecordPayout(new PayoutRequest
            {
                SellerId = snapshot.SellerId,
                ExpectedSaleIds = snapshot.SaleIds,
                ExpectedTotalCents = snapshot.TotalCents,
                PaymentMethod = method,
                ReferenceOrNote = txtReference.Text,
            });

            txtReference.Clear();
            LoadSellersOwed(null);
            LoadPayoutHistory();
            GridHelper.Select<PayoutRecord>(gridPayoutHistory, p => p.PayoutId == saved.PayoutId);
            DataChanged?.Invoke(this, $"Recorded payout #{saved.PayoutId} to {saved.SellerName} ({Money.Format(saved.TotalAmountCents)}).");
            return true;
        }
        catch (PayoutPreviewChangedException ex)
        {
            // Refresh sellers list and display the exact refreshed preview, requiring a new confirmation.
            long sellerId = snapshot.SellerId;
            LoadSellersOwed(sellerId);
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
            btnRecordPayout.Enabled = _currentPreview?.HasAmountDue == true;
        }
    }

    private void PositionTotalLabel()
    {
        lblPreviewTotal.Left = Math.Max(lblSelectedSeller.Right + 12, pnlPreviewHeader.ClientSize.Width - lblPreviewTotal.Width - 6);
    }

    private void GridSellersOwed_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_isBinding)
        {
            LoadPreviewForSelectedSeller();
        }
    }

    private void BtnRefreshPreview_Click(object? sender, EventArgs e) => RefreshView();

    private void BtnRecordPayout_Click(object? sender, EventArgs e) => RecordPayoutCore();
}
