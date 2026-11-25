using ConsignmentStore.Core.Domain;
using ConsignmentStore.Core.Models;
using ConsignmentStore.Core.Services;
using ConsignmentStore.WinForms.UI;

namespace ConsignmentStore.WinForms.Forms;

/// <summary>Dialog for adding a new inventory listing or editing an Available item.</summary>
public partial class ItemEditDialog : Form
{
    private static readonly string[] DefaultCategories =
    [
        "Accessories",
        "Clothing",
        "Electronics",
        "Furniture",
        "Home Decor",
        "Jewelry",
        "Shoes",
        "Sports",
        "Toys & Games",
        "Other",
    ];

    private readonly AppServices? _services;
    private readonly Item? _editingItem;
    private bool _isSaving;
    private bool _isLoading;

    public ItemEditDialog()
    {
        InitializeComponent();
    }

    public ItemEditDialog(AppServices services, Item? existing = null, long? preselectedSellerId = null)
        : this()
    {
        _services = services;
        _editingItem = existing;
        _isLoading = true;
        try
        {
            PopulateCategories();
            PopulateConditions();

            if (existing is not null)
            {
                Text = $"Edit Item - {existing.ItemCode}";
                btnSave.Text = "Save Changes";
                cmbSeller.Visible = false;
                txtSellerReadOnly.Visible = true;
                txtSellerReadOnly.Text = existing.SellerIsActive
                    ? existing.SellerName
                    : $"{existing.SellerName} (inactive)";
                txtItemCode.Text = existing.ItemCode;
                txtName.Text = existing.Name;
                cmbCategory.Text = existing.Category;
                cmbCondition.Text = existing.Condition;
                txtAskingPrice.Text = Money.FormatForInput(existing.AskingPriceCents);
                txtCommission.Text = Money.FormatRateForInput(existing.CommissionBasisPoints);
                lblSellerNote.Text = "The assigned seller is fixed after listing. You can adjust the item's details and commission rate while it is Available.";
            }
            else
            {
                Text = "Add Inventory Item";
                btnSave.Text = "Add Item";
                cmbSeller.Visible = true;
                txtSellerReadOnly.Visible = false;

                List<Seller> activeSellers = services.Sellers.Search(activeOnly: true);
                cmbSeller.Items.Clear();
                foreach (Seller seller in activeSellers)
                {
                    cmbSeller.Items.Add(seller);
                }

                if (activeSellers.Count > 0)
                {
                    int index = preselectedSellerId is { } targetId
                        ? activeSellers.FindIndex(s => s.SellerId == targetId)
                        : 0;
                    cmbSeller.SelectedIndex = index >= 0 ? index : 0;
                    PrefillCommissionFromSelectedSeller();
                }
                else
                {
                    lblSellerNote.Text = "No active sellers are available. Register or reactivate a seller first.";
                    btnSave.Enabled = false;
                }

                cmbCondition.SelectedIndex = 3; // "Good"
            }
        }
        finally
        {
            _isLoading = false;
        }
    }

    public long SavedItemId { get; private set; }

    internal bool TrySaveForTest(
        string itemCode,
        long? sellerId,
        string name,
        string category,
        string condition,
        string askingPrice,
        string? commissionRate = null)
    {
        txtItemCode.Text = itemCode;
        if (_editingItem is null && sellerId is { } sid)
        {
            for (int i = 0; i < cmbSeller.Items.Count; i++)
            {
                if (cmbSeller.Items[i] is Seller s && s.SellerId == sid)
                {
                    cmbSeller.SelectedIndex = i;
                    break;
                }
            }
        }

        txtName.Text = name;
        cmbCategory.Text = category;
        cmbCondition.Text = condition;
        txtAskingPrice.Text = askingPrice;
        if (commissionRate is not null)
        {
            txtCommission.Text = commissionRate;
        }

        return SaveCore();
    }

    private void PopulateCategories()
    {
        if (_services is null)
        {
            return;
        }

        var categories = new List<string>(_services.Inventory.GetCategories());
        foreach (string cat in DefaultCategories)
        {
            if (!categories.Contains(cat, StringComparer.OrdinalIgnoreCase))
            {
                categories.Add(cat);
            }
        }

        categories.Sort(StringComparer.OrdinalIgnoreCase);
        cmbCategory.Items.Clear();
        foreach (string cat in categories)
        {
            cmbCategory.Items.Add(cat);
        }
    }

    private void PopulateConditions()
    {
        cmbCondition.Items.Clear();
        foreach (string cond in InventoryService.StandardConditions)
        {
            cmbCondition.Items.Add(cond);
        }
    }

    private void CmbSeller_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isLoading || _editingItem is not null)
        {
            return;
        }

        PrefillCommissionFromSelectedSeller();
    }

    private void PrefillCommissionFromSelectedSeller()
    {
        if (cmbSeller.SelectedItem is Seller seller)
        {
            txtCommission.Text = Money.FormatRateForInput(seller.DefaultCommissionBasisPoints);
            lblCommissionHint.Text = $"Seller default: {Money.FormatRate(seller.DefaultCommissionBasisPoints)}";
        }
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
        if (_isSaving || _services is null)
        {
            return false;
        }

        long sellerId;
        if (_editingItem is not null)
        {
            sellerId = _editingItem.SellerId;
        }
        else if (cmbSeller.SelectedItem is Seller selected)
        {
            sellerId = selected.SellerId;
        }
        else
        {
            UiPrompts.Warn(this, "Select an active seller for this item.", "Validation Error");
            cmbSeller.Focus();
            return false;
        }

        if (!Money.TryParsePrice(txtAskingPrice.Text, out long askingPriceCents, out string priceError))
        {
            UiPrompts.Warn(this, priceError, "Validation Error");
            txtAskingPrice.Focus();
            txtAskingPrice.SelectAll();
            return false;
        }

        if (!Money.TryParseRate(txtCommission.Text, out int commissionBp, out string rateError))
        {
            UiPrompts.Warn(this, rateError, "Validation Error");
            txtCommission.Focus();
            txtCommission.SelectAll();
            return false;
        }

        var input = new ItemInput
        {
            ItemCode = txtItemCode.Text,
            SellerId = sellerId,
            Name = txtName.Text,
            Category = cmbCategory.Text,
            Condition = cmbCondition.Text,
            AskingPriceCents = askingPriceCents,
            CommissionBasisPoints = commissionBp,
        };

        _isSaving = true;
        btnSave.Enabled = false;
        btnCancel.Enabled = false;
        UseWaitCursor = true;
        try
        {
            if (_editingItem is null)
            {
                SavedItemId = _services.Inventory.AddItem(input);
            }
            else
            {
                _services.Inventory.UpdateItem(_editingItem.ItemId, input);
                SavedItemId = _editingItem.ItemId;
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
            nameof(ItemInput.ItemCode) => txtItemCode,
            nameof(ItemInput.SellerId) => cmbSeller,
            nameof(ItemInput.Name) => txtName,
            nameof(ItemInput.Category) => cmbCategory,
            nameof(ItemInput.Condition) => cmbCondition,
            nameof(ItemInput.AskingPriceCents) => txtAskingPrice,
            nameof(ItemInput.CommissionBasisPoints) => txtCommission,
            _ => null,
        };

        if (target is TextBox box)
        {
            box.Focus();
            box.SelectAll();
        }
        else
        {
            target?.Focus();
        }
    }
}
