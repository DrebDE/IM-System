using System.Globalization;

namespace ConsignmentStore;

public partial class Form1 : Form
{
    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    private readonly DatabaseHelper? db;
    private ConsignmentItem? selectedItem;
    private bool isLoadingFilter;

    public Form1()
    {
        InitializeComponent();
        LoadDropdowns();
    }

    public Form1(DatabaseHelper database)
        : this()
    {
        db = database;
        RefreshTable();
    }

    private void LoadDropdowns()
    {
        cmbCategory.Items.AddRange(new object[]
        {
            "Accessories", "Clothing", "Electronics", "Furniture", "Home Decor", "Sports", "Other"
        });
        cmbCategory.SelectedIndex = 0;

        cmbPaymentMethod.Items.AddRange(new object[]
        {
            "Cash", "Check", "Bank Transfer", "Zelle", "Venmo", "PayPal"
        });
        cmbPaymentMethod.SelectedIndex = 0;

        isLoadingFilter = true;
        cmbFilterStatus.Items.AddRange(new object[]
        {
            "All", "Available", "Unpaid", "Paid"
        });
        cmbFilterStatus.SelectedIndex = 0;
        isLoadingFilter = false;
    }

    private void RefreshTable()
    {
        if (db == null)
        {
            return;
        }

        string status = cmbFilterStatus.SelectedItem?.ToString() ?? "All";
        List<ConsignmentItem> rows = db.GetItems(txtSearch.Text, status);

        dgvItems.DataSource = null;
        dgvItems.DataSource = rows;

        SetupColumns();
        ApplyRowColors();
        UpdateSummary();
        ClearFields();
    }

    private void SetupColumns()
    {
        if (dgvItems.Columns.Count == 0)
        {
            return;
        }

        dgvItems.Columns["ItemId"]!.Visible = false;
        dgvItems.Columns["SoldAt"]!.Visible = false;
        dgvItems.Columns["PaidAt"]!.Visible = false;

        dgvItems.Columns["ItemCode"]!.HeaderText = "Code";
        dgvItems.Columns["SellerName"]!.HeaderText = "Seller";
        dgvItems.Columns["ItemName"]!.HeaderText = "Item";
        dgvItems.Columns["Category"]!.HeaderText = "Category";
        dgvItems.Columns["Price"]!.HeaderText = "Price";
        dgvItems.Columns["CommissionRate"]!.HeaderText = "Rate";
        dgvItems.Columns["StoreCommission"]!.HeaderText = "Commission";
        dgvItems.Columns["SellerPayout"]!.HeaderText = "Payout";
        dgvItems.Columns["PaymentMethod"]!.HeaderText = "Method";
        dgvItems.Columns["Status"]!.HeaderText = "Status";

        SetCurrencyFormat("Price");
        SetCurrencyFormat("StoreCommission");
        SetCurrencyFormat("SellerPayout");

        DataGridViewColumn rateCol = dgvItems.Columns["CommissionRate"]!;
        rateCol.DefaultCellStyle.Format = "0.##'%'";
        rateCol.DefaultCellStyle.FormatProvider = UsCulture;
        rateCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void SetCurrencyFormat(string colName)
    {
        DataGridViewColumn col = dgvItems.Columns[colName]!;
        col.DefaultCellStyle.Format = "C2";
        col.DefaultCellStyle.FormatProvider = UsCulture;
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private void ApplyRowColors()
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

    private void UpdateSummary()
    {
        if (db == null)
        {
            return;
        }

        List<ConsignmentItem> all = db.GetItems();
        int available = 0;
        decimal sales = 0m;
        decimal commission = 0m;
        decimal owed = 0m;

        foreach (ConsignmentItem item in all)
        {
            if (item.Status == "Available")
            {
                available++;
            }
            else
            {
                sales += item.Price;
                commission += item.StoreCommission;
                if (item.Status == "Unpaid")
                {
                    owed += item.SellerPayout;
                }
            }
        }

        lblSummary.Text =
            $"Available: {available}  |  Total Sales: {sales.ToString("C2", UsCulture)}  |  " +
            $"Store Commission: {commission.ToString("C2", UsCulture)}  |  Owed to Sellers: {owed.ToString("C2", UsCulture)}";
    }

    private void UpdatePreview()
    {
        if (TryGetPriceAndRate(out decimal price, out decimal rate, false))
        {
            var (commission, payout) = DatabaseHelper.ComputeSplit(price, rate);
            lblSplitPreview.Text =
                $"Commission: {commission.ToString("C2", UsCulture)}\n" +
                $"Seller Payout: {payout.ToString("C2", UsCulture)}";
        }
        else
        {
            lblSplitPreview.Text = "Commission: $0.00\nSeller Payout: $0.00";
        }
    }

    private bool TryGetPriceAndRate(out decimal price, out decimal rate, bool showErrors)
    {
        price = 0m;
        rate = 0m;

        string priceText = txtPrice.Text.Trim().TrimStart('$');
        if (!decimal.TryParse(priceText, NumberStyles.Number, UsCulture, out price) || price <= 0m || price * 100m != decimal.Truncate(price * 100m))
        {
            if (showErrors)
            {
                MessageBox.Show("Enter a valid price greater than $0.00.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
            }
            return false;
        }

        string rateText = txtRate.Text.Trim().TrimEnd('%');
        if (!decimal.TryParse(rateText, NumberStyles.Number, UsCulture, out rate) || rate < 0m || rate > 100m || rate * 100m != decimal.Truncate(rate * 100m))
        {
            if (showErrors)
            {
                MessageBox.Show("Enter a commission rate between 0% and 100%.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRate.Focus();
            }
            return false;
        }

        return true;
    }

    private bool ReadFormInputs(out ConsignmentItem item)
    {
        item = new ConsignmentItem();

        if (string.IsNullOrWhiteSpace(txtSellerName.Text))
        {
            MessageBox.Show("Please enter the seller name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSellerName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtItemName.Text))
        {
            MessageBox.Show("Please enter the item name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemName.Focus();
            return false;
        }

        if (!TryGetPriceAndRate(out decimal price, out decimal rate, true))
        {
            return false;
        }

        item.ItemCode = txtItemCode.Text.Trim();
        item.SellerName = txtSellerName.Text.Trim();
        item.ItemName = txtItemName.Text.Trim();
        item.Category = cmbCategory.SelectedItem?.ToString() ?? "Other";
        item.Price = price;
        item.CommissionRate = rate;
        return true;
    }

    private void ClearFields()
    {
        selectedItem = null;
        dgvItems.ClearSelection();

        txtItemCode.Text = db != null ? db.GetNextItemCode() : "CS-101";
        txtSellerName.Clear();
        txtItemName.Clear();
        cmbCategory.SelectedIndex = 0;
        txtPrice.Clear();
        txtRate.Text = "20";

        SetFieldsEditable(true);
        lblSelectedInfo.Text = "Click a row above to sell an Available item or pay an Unpaid seller.";
        UpdatePreview();
        UpdateButtons();
    }

    private void SetFieldsEditable(bool editable)
    {
        txtSellerName.ReadOnly = !editable;
        txtItemName.ReadOnly = !editable;
        cmbCategory.Enabled = editable;
        txtPrice.ReadOnly = !editable;
        txtRate.ReadOnly = !editable;
    }

    private void UpdateButtons()
    {
        bool isNew = selectedItem == null;
        bool isAvailable = selectedItem != null && selectedItem.Status == "Available";
        bool isUnpaid = selectedItem != null && selectedItem.Status == "Unpaid";

        btnAdd.Enabled = isNew;
        btnUpdate.Enabled = isAvailable;
        btnDelete.Enabled = isAvailable;
        btnMarkSold.Enabled = isAvailable;
        btnMarkPaid.Enabled = isUnpaid;
        cmbPaymentMethod.Enabled = isUnpaid;
    }

    private void PriceOrRate_TextChanged(object? sender, EventArgs e)
    {
        UpdatePreview();
    }

    private void DgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvItems.Rows[e.RowIndex].DataBoundItem is not ConsignmentItem item)
        {
            return;
        }

        selectedItem = item;
        txtItemCode.Text = item.ItemCode;
        txtSellerName.Text = item.SellerName;
        txtItemName.Text = item.ItemName;
        cmbCategory.SelectedItem = cmbCategory.Items.Contains(item.Category) ? item.Category : "Other";
        txtPrice.Text = item.Price.ToString("0.00", UsCulture);
        txtRate.Text = item.CommissionRate.ToString("0.##", UsCulture);

        if (!string.IsNullOrEmpty(item.PaymentMethod) && cmbPaymentMethod.Items.Contains(item.PaymentMethod))
        {
            cmbPaymentMethod.SelectedItem = item.PaymentMethod;
        }

        SetFieldsEditable(item.Status == "Available");

        string timeInfo = item.Status == "Paid" ? $"Paid: {item.PaidAt}"
                        : item.Status == "Unpaid" ? $"Sold: {item.SoldAt}"
                        : "Available for sale";

        lblSelectedInfo.Text =
            $"{item.ItemCode} - {item.ItemName} ({item.SellerName})\n" +
            $"{timeInfo}  |  Payout: {item.SellerPayout.ToString("C2", UsCulture)}";

        UpdatePreview();
        UpdateButtons();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (db == null || !ReadFormInputs(out ConsignmentItem item))
        {
            return;
        }

        try
        {
            db.AddItem(item);
            RefreshTable();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (db == null || selectedItem == null || !ReadFormInputs(out ConsignmentItem item))
        {
            return;
        }

        item.ItemId = selectedItem.ItemId;
        if (!db.UpdateItem(item))
        {
            MessageBox.Show("Only Available items can be updated.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshTable();
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (db == null || selectedItem == null)
        {
            return;
        }

        DialogResult confirm = MessageBox.Show(
            $"Delete {selectedItem.ItemCode} - {selectedItem.ItemName}?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        db.DeleteItem(selectedItem.ItemId);
        RefreshTable();
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        ClearFields();
        txtSellerName.Focus();
    }

    private void BtnMarkSold_Click(object? sender, EventArgs e)
    {
        if (db == null || selectedItem == null || !TryGetPriceAndRate(out decimal price, out decimal rate, true))
        {
            return;
        }

        var (commission, payout) = DatabaseHelper.ComputeSplit(price, rate);
        string msg =
            $"Mark {selectedItem.ItemCode} ({selectedItem.ItemName}) as Sold?\n\n" +
            $"Sale Price: {price.ToString("C2", UsCulture)}\n" +
            $"Store Commission ({rate:0.##}%): {commission.ToString("C2", UsCulture)}\n" +
            $"Seller Payout: {payout.ToString("C2", UsCulture)}";

        if (MessageBox.Show(msg, "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        if (!db.MarkAsSold(selectedItem.ItemId, price, rate))
        {
            MessageBox.Show("This item is already sold.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshTable();
    }

    private void BtnMarkPaid_Click(object? sender, EventArgs e)
    {
        if (db == null || selectedItem == null)
        {
            return;
        }

        string method = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";
        string msg =
            $"Record payout for {selectedItem.SellerName}?\n\n" +
            $"Item: {selectedItem.ItemCode} - {selectedItem.ItemName}\n" +
            $"Amount: {selectedItem.SellerPayout.ToString("C2", UsCulture)}\n" +
            $"Method: {method}";

        if (MessageBox.Show(msg, "Confirm Payout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        if (!db.MarkAsPaid(selectedItem.ItemId, method))
        {
            MessageBox.Show("This item is already paid out.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshTable();
    }

    private void BtnSearch_Click(object? sender, EventArgs e)
    {
        RefreshTable();
    }

    private void BtnShowAll_Click(object? sender, EventArgs e)
    {
        isLoadingFilter = true;
        txtSearch.Clear();
        cmbFilterStatus.SelectedIndex = 0;
        isLoadingFilter = false;
        RefreshTable();
    }

    private void CmbFilterStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!isLoadingFilter)
        {
            RefreshTable();
        }
    }

    private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            RefreshTable();
        }
    }
}
