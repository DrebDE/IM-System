using System.Globalization;
using Microsoft.Data.Sqlite;

namespace ConsignmentStore;

/// <summary>
/// Single-screen Consignment Store & Payout System.
/// Top: Store summary totals and search/status filter bar.
/// Middle: Full-width read-only table of all consignment items.
/// Bottom-Left: Add/Update/Delete item & seller form.
/// Bottom-Right: Record sales and seller payouts.
/// </summary>
public partial class Form1 : Form
{
    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    private readonly DatabaseHelper? _db;
    private ConsignmentItem? _selectedItem;
    private bool _suppressFilter;

    /// <summary>Parameterless constructor so Visual Studio Form Designer can open Form1.</summary>
    public Form1()
    {
        InitializeComponent();
        SetupDropdowns();
    }

    public Form1(DatabaseHelper db)
        : this()
    {
        _db = db;
        LoadGrid();
    }

    private void SetupDropdowns()
    {
        cmbCategory.Items.Clear();
        cmbCategory.Items.AddRange(new object[]
        {
            "Accessories", "Clothing", "Electronics", "Furniture", "Home Decor", "Sports", "Other",
        });
        cmbCategory.SelectedIndex = 0;

        cmbPaymentMethod.Items.Clear();
        cmbPaymentMethod.Items.AddRange(new object[]
        {
            "Cash", "Check", "Bank Transfer", "Zelle", "Venmo", "PayPal",
        });
        cmbPaymentMethod.SelectedIndex = 0;

        _suppressFilter = true;
        cmbFilterStatus.Items.Clear();
        cmbFilterStatus.Items.AddRange(new object[]
        {
            "All", "Available", "Unpaid", "Paid",
        });
        cmbFilterStatus.SelectedIndex = 0;
        _suppressFilter = false;
    }

    /// <summary>Loads matching records from SQLite into the DataGridView and updates summary totals.</summary>
    private void LoadGrid()
    {
        if (_db == null)
        {
            return;
        }

        string statusFilter = cmbFilterStatus.SelectedItem?.ToString() ?? "All";
        List<ConsignmentItem> items = _db.GetItems(txtSearch.Text, statusFilter);

        dgvItems.DataSource = null;
        dgvItems.DataSource = items;
        FormatGridColumns();
        ColorRowsByStatus();
        UpdateSummaryTotals();
        ClearFields();
    }

    private void FormatGridColumns()
    {
        if (dgvItems.Columns.Count == 0)
        {
            return;
        }

        // Rename headers cleanly and hide CreatedAt so the table stays clean and readable.
        dgvItems.Columns["ItemId"]!.HeaderText = "ID";
        dgvItems.Columns["ItemCode"]!.HeaderText = "Code";
        dgvItems.Columns["SellerName"]!.HeaderText = "Seller";
        dgvItems.Columns["SellerPhone"]!.HeaderText = "Phone";
        dgvItems.Columns["ItemName"]!.HeaderText = "Item";
        dgvItems.Columns["Category"]!.HeaderText = "Category";
        dgvItems.Columns["Price"]!.HeaderText = "Price";
        dgvItems.Columns["CommissionRate"]!.HeaderText = "Rate";
        dgvItems.Columns["StoreCommission"]!.HeaderText = "Commission";
        dgvItems.Columns["SellerPayout"]!.HeaderText = "Payout";
        dgvItems.Columns["SoldAt"]!.HeaderText = "Sold At";
        dgvItems.Columns["PaidAt"]!.HeaderText = "Paid At";
        dgvItems.Columns["PaymentMethod"]!.HeaderText = "Method";
        dgvItems.Columns["Status"]!.HeaderText = "Status";
        dgvItems.Columns["CreatedAt"]!.Visible = false;

        FormatCurrencyColumn("Price");
        FormatCurrencyColumn("StoreCommission");
        FormatCurrencyColumn("SellerPayout");

        DataGridViewColumn rateCol = dgvItems.Columns["CommissionRate"]!;
        rateCol.DefaultCellStyle.Format = "0.00'%'";
        rateCol.DefaultCellStyle.FormatProvider = UsCulture;
        rateCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        dgvItems.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
    }

    private void FormatCurrencyColumn(string columnName)
    {
        DataGridViewColumn col = dgvItems.Columns[columnName]!;
        col.DefaultCellStyle.Format = "C2";
        col.DefaultCellStyle.FormatProvider = UsCulture;
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    /// <summary>Green text for Paid rows, red text for Unpaid (sold) rows, normal text for Available.</summary>
    private void ColorRowsByStatus()
    {
        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (row.DataBoundItem is ConsignmentItem item)
            {
                if (item.Status == "Paid")
                {
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
                else if (item.Status == "Unpaid")
                {
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
                else
                {
                    row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                }
            }
        }
    }

    private void UpdateSummaryTotals()
    {
        if (_db == null)
        {
            return;
        }

        List<ConsignmentItem> allItems = _db.GetItems();
        int availableCount = 0;
        decimal totalSales = 0m;
        decimal totalCommission = 0m;
        decimal totalOwed = 0m;

        foreach (ConsignmentItem item in allItems)
        {
            if (item.Status == "Available")
            {
                availableCount++;
            }
            else
            {
                totalSales += item.Price;
                totalCommission += item.StoreCommission;
                if (item.Status == "Unpaid")
                {
                    totalOwed += item.SellerPayout;
                }
            }
        }

        lblSummary.Text =
            $"Available: {availableCount}  |  Total Sales: {totalSales.ToString("C2", UsCulture)}  |  " +
            $"Store Commission: {totalCommission.ToString("C2", UsCulture)}  |  Owed to Sellers: {totalOwed.ToString("C2", UsCulture)}";
    }

    /// <summary>Live calculation of Store Commission and Seller Payout as you type Price or Rate.</summary>
    private void UpdateSplitPreview()
    {
        if (TryReadPriceAndRate(out decimal price, out decimal rate, showWarning: false))
        {
            var (commission, payout) = DatabaseHelper.CalculateSplit(price, rate);
            lblSplitPreview.Text =
                $"Commission: {commission.ToString("C2", UsCulture)}\n" +
                $"Seller Payout: {payout.ToString("C2", UsCulture)}";
        }
        else
        {
            lblSplitPreview.Text = "Commission: $0.00\nSeller Payout: $0.00";
        }
    }

    private bool TryReadPriceAndRate(out decimal price, out decimal rate, bool showWarning)
    {
        price = 0m;
        rate = 0m;

        string priceText = txtPrice.Text.Trim().TrimStart('$');
        if (!decimal.TryParse(priceText, NumberStyles.Number, UsCulture, out price) || price <= 0m || price * 100m != decimal.Truncate(price * 100m))
        {
            if (showWarning)
            {
                MessageBox.Show("Enter a valid price greater than $0.00 (max 2 decimal places).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
            }

            return false;
        }

        string rateText = txtRate.Text.Trim().TrimEnd('%');
        if (!decimal.TryParse(rateText, NumberStyles.Number, UsCulture, out rate) || rate < 0m || rate > 100m || rate * 100m != decimal.Truncate(rate * 100m))
        {
            if (showWarning)
            {
                MessageBox.Show("Enter a commission rate between 0% and 100% (max 2 decimal places).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRate.Focus();
            }

            return false;
        }

        return true;
    }

    private bool ValidateAllInputs(out ConsignmentItem item)
    {
        item = new ConsignmentItem();

        if (string.IsNullOrWhiteSpace(txtSellerName.Text))
        {
            MessageBox.Show("Please enter the seller's name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSellerName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtItemCode.Text))
        {
            MessageBox.Show("Please enter a unique item code (e.g. CS-107).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemCode.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtItemName.Text))
        {
            MessageBox.Show("Please enter the item name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemName.Focus();
            return false;
        }

        if (!TryReadPriceAndRate(out decimal price, out decimal rate, showWarning: true))
        {
            return false;
        }

        item.ItemCode = txtItemCode.Text.Trim();
        item.SellerName = txtSellerName.Text.Trim();
        item.SellerPhone = txtPhone.Text.Trim();
        item.ItemName = txtItemName.Text.Trim();
        item.Category = cmbCategory.SelectedItem?.ToString() ?? "Other";
        item.Price = price;
        item.CommissionRate = rate;
        return true;
    }

    private void ClearFields()
    {
        _selectedItem = null;
        dgvItems.ClearSelection();

        txtSellerName.Clear();
        txtItemCode.Clear();
        txtPhone.Clear();
        txtItemName.Clear();
        if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        txtPrice.Clear();
        txtRate.Text = "20";

        SetInputFieldsReadOnly(false);
        lblSelectedInfo.Text = "Click a row in the table above to mark an Available item as Sold, or pay an Unpaid seller.";
        UpdateSplitPreview();
        UpdateButtonStates();
    }

    private void SetInputFieldsReadOnly(bool readOnly)
    {
        txtSellerName.ReadOnly = readOnly;
        txtItemCode.ReadOnly = readOnly;
        txtPhone.ReadOnly = readOnly;
        txtItemName.ReadOnly = readOnly;
        cmbCategory.Enabled = !readOnly;
        txtPrice.ReadOnly = readOnly;
        txtRate.ReadOnly = readOnly;
    }

    private void UpdateButtonStates()
    {
        bool isNew = _selectedItem == null;
        bool isAvailable = _selectedItem != null && _selectedItem.Status == "Available";
        bool isUnpaid = _selectedItem != null && _selectedItem.Status == "Unpaid";

        btnAdd.Enabled = isNew;
        btnUpdate.Enabled = isAvailable;
        btnDelete.Enabled = isAvailable;
        btnMarkSold.Enabled = isAvailable;
        btnMarkPaid.Enabled = isUnpaid;
        cmbPaymentMethod.Enabled = isUnpaid;
    }

    // ===== Event Handlers =====

    private void PriceOrRate_TextChanged(object? sender, EventArgs e)
    {
        UpdateSplitPreview();
    }

    private void DgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvItems.Rows[e.RowIndex].DataBoundItem is not ConsignmentItem item)
        {
            return;
        }

        _selectedItem = item;
        txtSellerName.Text = item.SellerName;
        txtItemCode.Text = item.ItemCode;
        txtPhone.Text = item.SellerPhone;
        txtItemName.Text = item.ItemName;
        cmbCategory.SelectedItem = cmbCategory.Items.Contains(item.Category) ? item.Category : "Other";
        txtPrice.Text = item.Price.ToString("0.00", UsCulture);
        txtRate.Text = item.CommissionRate.ToString("0.##", UsCulture);

        if (!string.IsNullOrEmpty(item.PaymentMethod) && cmbPaymentMethod.Items.Contains(item.PaymentMethod))
        {
            cmbPaymentMethod.SelectedItem = item.PaymentMethod;
        }

        // Only Available items can be edited; Sold (Unpaid) and Paid records stay locked.
        SetInputFieldsReadOnly(item.Status != "Available");
        lblSelectedInfo.Text =
            $"Selected: {item.ItemCode} - {item.ItemName} ({item.SellerName})\n" +
            $"Status: {item.Status}  |  Seller Payout: {item.SellerPayout.ToString("C2", UsCulture)}";
        UpdateSplitPreview();
        UpdateButtonStates();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (_db == null || !ValidateAllInputs(out ConsignmentItem item))
        {
            return;
        }

        try
        {
            _db.AddItem(item);
            LoadGrid();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show($"Item code '{item.ItemCode}' is already in use. Please enter a different code.",
                "Duplicate Item Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemCode.Focus();
            txtItemCode.SelectAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not add item:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (_db == null || _selectedItem == null || !ValidateAllInputs(out ConsignmentItem updated))
        {
            return;
        }

        updated.ItemId = _selectedItem.ItemId;
        try
        {
            if (!_db.UpdateItem(updated))
            {
                MessageBox.Show("Only Available items can be updated.", "Cannot Update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            LoadGrid();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show($"Item code '{updated.ItemCode}' is already in use. Please enter a different code.",
                "Duplicate Item Code", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemCode.Focus();
            txtItemCode.SelectAll();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not update item:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_db == null || _selectedItem == null)
        {
            return;
        }

        DialogResult answer = MessageBox.Show(
            $"Delete available item '{_selectedItem.ItemCode} - {_selectedItem.ItemName}'?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
        {
            return;
        }

        if (!_db.DeleteItem(_selectedItem.ItemId))
        {
            MessageBox.Show("Only Available items can be deleted (sold records are preserved).", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        LoadGrid();
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        ClearFields();
        txtSellerName.Focus();
    }

    private void BtnMarkSold_Click(object? sender, EventArgs e)
    {
        if (_db == null || _selectedItem == null)
        {
            return;
        }

        if (!TryReadPriceAndRate(out decimal actualPrice, out decimal rate, showWarning: true))
        {
            return;
        }

        var (commission, payout) = DatabaseHelper.CalculateSplit(actualPrice, rate);
        string message =
            $"Confirm recording this sale?\n\n" +
            $"Item: {_selectedItem.ItemCode} - {_selectedItem.ItemName}\n" +
            $"Seller: {_selectedItem.SellerName}\n" +
            $"Sale Price: {actualPrice.ToString("C2", UsCulture)}\n" +
            $"Commission ({rate:0.##}%): {commission.ToString("C2", UsCulture)}\n" +
            $"Seller Payout Owed: {payout.ToString("C2", UsCulture)}";

        if (MessageBox.Show(message, "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        if (!_db.MarkAsSold(_selectedItem.ItemId, actualPrice, rate))
        {
            MessageBox.Show("This item has already been sold.", "Already Sold", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        LoadGrid();
    }

    private void BtnMarkPaid_Click(object? sender, EventArgs e)
    {
        if (_db == null || _selectedItem == null)
        {
            return;
        }

        string method = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";
        string message =
            $"Confirm recording seller payout?\n\n" +
            $"Seller: {_selectedItem.SellerName}\n" +
            $"Item: {_selectedItem.ItemCode} - {_selectedItem.ItemName}\n" +
            $"Payout Amount: {_selectedItem.SellerPayout.ToString("C2", UsCulture)}\n" +
            $"Payment Method: {method}";

        if (MessageBox.Show(message, "Confirm Payout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        if (!_db.MarkAsPaid(_selectedItem.ItemId, method))
        {
            MessageBox.Show("This sale has already been paid out.", "Already Paid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        LoadGrid();
    }

    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        LoadGrid();
    }

    private void BtnShowAll_Click(object? sender, EventArgs e)
    {
        _suppressFilter = true;
        txtSearch.Clear();
        cmbFilterStatus.SelectedIndex = 0;
        _suppressFilter = false;
        LoadGrid();
    }

    private void CmbFilterStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!_suppressFilter)
        {
            LoadGrid();
        }
    }

    private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            LoadGrid();
        }
    }

    private void LnkDbPath_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (_db == null)
        {
            return;
        }

        MessageBox.Show(
            "SQLite Database File:\n\n" + _db.DatabasePath,
            "Database Location",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
