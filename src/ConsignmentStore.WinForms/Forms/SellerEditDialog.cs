using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Forms;

/// <summary>Dialog for registering a new seller or editing an existing seller.</summary>
public partial class SellerEditDialog : Form
{
    private readonly SellerService? _sellerService;
    private readonly Seller? _editingSeller;
    private bool _isSaving;

    public SellerEditDialog()
    {
        InitializeComponent();
    }

    public SellerEditDialog(SellerService sellerService, Seller? existing = null)
        : this()
    {
        _sellerService = sellerService;
        _editingSeller = existing;

        if (existing is not null)
        {
            Text = "Edit Seller";
            btnSave.Text = "Save Changes";
            txtFullName.Text = existing.FullName;
            txtPhone.Text = existing.Phone ?? string.Empty;
            txtEmail.Text = existing.Email ?? string.Empty;
            txtCommission.Text = Money.FormatRateForInput(existing.DefaultCommissionBasisPoints);
            lblRateNote.Visible = true;
        }
        else
        {
            Text = "Add Seller";
            btnSave.Text = "Add Seller";
            txtCommission.Text = "20.00";
            lblRateNote.Visible = false;
        }
    }

    public long SavedSellerId { get; private set; }

    internal bool TrySaveForTest(string fullName, string? phone, string? email, string commissionRate)
    {
        txtFullName.Text = fullName;
        txtPhone.Text = phone ?? string.Empty;
        txtEmail.Text = email ?? string.Empty;
        txtCommission.Text = commissionRate;
        return SaveCore();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (SaveCore())
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private bool SaveCore()
    {
        if (_isSaving || _sellerService is null)
        {
            return false;
        }

        if (!Money.TryParseRate(txtCommission.Text, out int basisPoints, out string rateError))
        {
            UiPrompts.Warn(this, rateError, "Validation Error");
            txtCommission.Focus();
            txtCommission.SelectAll();
            return false;
        }

        var input = new SellerInput
        {
            FullName = txtFullName.Text,
            Phone = txtPhone.Text,
            Email = txtEmail.Text,
            DefaultCommissionBasisPoints = basisPoints,
        };

        _isSaving = true;
        btnSave.Enabled = false;
        btnCancel.Enabled = false;
        UseWaitCursor = true;
        try
        {
            if (_editingSeller is null)
            {
                SavedSellerId = _sellerService.AddSeller(input);
            }
            else
            {
                _sellerService.UpdateSeller(_editingSeller.SellerId, input);
                SavedSellerId = _editingSeller.SellerId;
            }

            return true;
        }
        catch (BusinessRuleException ex)
        {
            UiPrompts.Warn(this, ex.Message, "Validation Error");
            FocusField(ex.Field);
            return false;
        }
        catch (Exception ex)
        {
            UiPrompts.SaveFailed(this, ex);
            return false;
        }
        finally
        {
            _isSaving = false;
            btnSave.Enabled = true;
            btnCancel.Enabled = true;
            UseWaitCursor = false;
        }
    }

    private void FocusField(string? field)
    {
        Control? target = field switch
        {
            nameof(SellerInput.FullName) => txtFullName,
            nameof(SellerInput.Phone) => txtPhone,
            nameof(SellerInput.Email) => txtEmail,
            nameof(SellerInput.DefaultCommissionBasisPoints) => txtCommission,
            _ => null,
        };

        if (target is TextBox box)
        {
            box.Focus();
            box.SelectAll();
        }
    }
}
