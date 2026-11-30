using System.Globalization;

namespace ConsignmentStore;

public partial class Form1 : Form
{
    private const string PesoFormat = "₱#,##0.00";
    private static readonly CultureInfo NumCulture = CultureInfo.InvariantCulture;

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

    private static string FormatPeso(decimal amount)
    {
        return amount.ToString(PesoFormat, NumCulture);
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
            "Cash", "E-Wallet", "Bank Transfer"
        });
        cmbPaymentMethod.SelectedIndex = 0;

        isLoadingFilter = true;
        cmbFilterStatus.Items.AddRange(new object[]
        {
            "All statuses", "Available", "Unpaid", "Paid"
        });
        cmbFilterStatus.SelectedIndex = 0;
        isLoadingFilter = false;
    }

    private void RefreshTable(int? selectItemId = null)
    {
        if (db == null)
        {
            return;
        }

        string selectedFilter = cmbFilterStatus.SelectedItem?.ToString() ?? "All statuses";
        string statusParam = selectedFilter == "All statuses" ? "All" : selectedFilter;
        List<ConsignmentItem> rows = db.GetItems(txtSearch.Text, statusParam);

        dgvItems.DataSource = null;
        dgvItems.DataSource = rows;

        SetupColumns();
        ApplyStatusColors();
        UpdateSummaryCards();

        lblItemCount.Text = rows.Count == 1 ? "1 item" : $"{rows.Count} items";

        if (selectItemId.HasValue)
        {
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.DataBoundItem is ConsignmentItem item && item.ItemId == selectItemId.Value)
                {
                    row.Selected = true;
                    LoadItemIntoDetails(item);
                    return;
                }
            }
        }

        if (rows.Count > 0)
        {
            dgvItems.Rows[0].Selected = true;
            LoadItemIntoDetails(rows[0]);
        }
        else
        {
            StartNewItem();
        }
    }

    private void SetupColumns()
    {
        if (dgvItems.Columns.Count == 0)
        {
            return;
        }

        dgvItems.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

        // Show only the 6 clean columns in the main table
        foreach (DataGridViewColumn col in dgvItems.Columns)
        {
            col.Visible = false;
        }

        ShowColumn("ItemCode", "Code", 0, 75);
        ShowColumn("ItemName", "Item", 1, 145);
        ShowColumn("SellerName", "Seller", 2, 130);
        ShowColumn("Category", "Category", 3, 100);
        ShowColumn("Price", "Price", 4, 95);
        ShowColumn("Status", "Status", 5, 80);

        DataGridViewColumn priceCol = dgvItems.Columns["Price"]!;
        priceCol.DefaultCellStyle.Format = PesoFormat;
        priceCol.DefaultCellStyle.FormatProvider = NumCulture;
        priceCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void ShowColumn(string name, string header, int displayIndex, float fillWeight)
    {
        DataGridViewColumn col = dgvItems.Columns[name]!;
        col.Visible = true;
        col.HeaderText = header;
        col.DisplayIndex = displayIndex;
        col.FillWeight = fillWeight;
    }

    private void ApplyStatusColors()
    {
        foreach (DataGridViewRow row in dgvItems.Rows)
        {
            if (row.DataBoundItem is ConsignmentItem item)
            {
                DataGridViewCell statusCell = row.Cells["Status"];
                if (item.Status == "Available")
                {
                    statusCell.Style.ForeColor = Color.RoyalBlue;
                }
                else if (item.Status == "Unpaid")
                {
                    statusCell.Style.ForeColor = Color.DarkGoldenrod;
                }
                else if (item.Status == "Paid")
                {
                    statusCell.Style.ForeColor = Color.DarkGreen;
                }
            }
        }
    }

    private void UpdateSummaryCards()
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

        lblStatAvailable.Text = available.ToString(NumCulture);
        lblStatSales.Text = FormatPeso(sales);
        lblStatCommission.Text = FormatPeso(commission);
        lblStatOwed.Text = FormatPeso(owed);
    }

    private void LoadItemIntoDetails(ConsignmentItem item)
    {
        selectedItem = item;
        txtItemCode.Text = item.ItemCode;
        txtItemName.Text = item.ItemName;
        txtSellerName.Text = item.SellerName;
        cmbCategory.SelectedItem = cmbCategory.Items.Contains(item.Category) ? item.Category : "Other";
        txtPrice.Text = item.Price.ToString("0.00", NumCulture);
        txtRate.Text = item.CommissionRate.ToString("0.##", NumCulture);

        if (!string.IsNullOrEmpty(item.PaymentMethod) && cmbPaymentMethod.Items.Contains(item.PaymentMethod))
        {
            cmbPaymentMethod.SelectedItem = item.PaymentMethod;
        }
        else
        {
            cmbPaymentMethod.SelectedIndex = 0;
        }

        string statusText = item.Status == "Paid" && !string.IsNullOrEmpty(item.PaymentMethod)
            ? $"{item.ItemCode} · Paid ({item.PaymentMethod})"
            : $"{item.ItemCode} · {item.Status}";
        lblDetailStatus.Text = statusText;

        SetFieldsEditable(item.Status == "Available");
        UpdatePreview();
        UpdateButtons();
    }

    private void StartNewItem()
    {
        selectedItem = null;
        dgvItems.ClearSelection();

        string nextCode = db != null ? db.GetNextItemCode() : "CS-101";
        txtItemCode.Text = nextCode;
        lblDetailStatus.Text = $"{nextCode} · New item";

        txtItemName.Clear();
        txtSellerName.Clear();
        cmbCategory.SelectedIndex = 0;
        txtPrice.Clear();
        txtRate.Text = "20";
        cmbPaymentMethod.SelectedIndex = 0;

        SetFieldsEditable(true);
        UpdatePreview();
        UpdateButtons();
    }

    private void SetFieldsEditable(bool editable)
    {
        txtItemName.ReadOnly = !editable;
        txtSellerName.ReadOnly = !editable;
        cmbCategory.Enabled = editable;
        txtPrice.ReadOnly = !editable;
        txtRate.ReadOnly = !editable;
    }

    private void UpdateButtons()
    {
        bool isNew = selectedItem == null;
        bool isAvailable = selectedItem != null && selectedItem.Status == "Available";
        bool isUnpaid = selectedItem != null && selectedItem.Status == "Unpaid";

        btnSave.Text = isNew ? "Add item" : "Save changes";
        btnSave.Enabled = isNew || isAvailable;
        btnDelete.Enabled = isAvailable;
        btnMarkSold.Enabled = isAvailable;
        btnMarkPaid.Enabled = isUnpaid;
        cmbPaymentMethod.Enabled = isUnpaid;
    }

    private void UpdatePreview()
    {
        if (TryGetPriceAndRate(out decimal price, out decimal rate, false))
        {
            var (commission, payout) = DatabaseHelper.ComputeSplit(price, rate);
            lblCommissionValue.Text = FormatPeso(commission);
            lblPayoutValue.Text = FormatPeso(payout);
        }
        else
        {
            lblCommissionValue.Text = "₱0.00";
            lblPayoutValue.Text = "₱0.00";
        }
    }

    private bool TryGetPriceAndRate(out decimal price, out decimal rate, bool showErrors)
    {
        price = 0m;
        rate = 0m;

        string priceText = txtPrice.Text.Trim().TrimStart('₱', '$');
        if (!decimal.TryParse(priceText, NumberStyles.Number, NumCulture, out price) || price <= 0m || price * 100m != decimal.Truncate(price * 100m))
        {
            if (showErrors)
            {
                MessageBox.Show("Enter a valid price greater than ₱0.00.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
            }
            return false;
        }

        string rateText = txtRate.Text.Trim().TrimEnd('%');
        if (!decimal.TryParse(rateText, NumberStyles.Number, NumCulture, out rate) || rate < 0m || rate > 100m || rate * 100m != decimal.Truncate(rate * 100m))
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

        if (string.IsNullOrWhiteSpace(txtItemName.Text))
        {
            MessageBox.Show("Please enter the item name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemName.Focus();
            return false;
        }

        if (string.IsNullOrWhiteSpace(txtSellerName.Text))
        {
            MessageBox.Show("Please enter the seller name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSellerName.Focus();
            return false;
        }

        if (!TryGetPriceAndRate(out decimal price, out decimal rate, true))
        {
            return false;
        }

        item.ItemCode = txtItemCode.Text.Trim();
        item.ItemName = txtItemName.Text.Trim();
        item.SellerName = txtSellerName.Text.Trim();
        item.Category = cmbCategory.SelectedItem?.ToString() ?? "Other";
        item.Price = price;
        item.CommissionRate = rate;
        return true;
    }

    private void PriceOrRate_TextChanged(object? sender, EventArgs e)
    {
        UpdatePreview();
    }

    private void DgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvItems.Rows[e.RowIndex].DataBoundItem is ConsignmentItem item)
        {
            LoadItemIntoDetails(item);
        }
    }

    private void BtnNewItem_Click(object? sender, EventArgs e)
    {
        StartNewItem();
        txtItemName.Focus();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (db == null || !ReadFormInputs(out ConsignmentItem item))
        {
            return;
        }

        try
        {
            if (selectedItem == null)
            {
                int newId = db.AddItem(item);
                RefreshTable(newId);
            }
            else
            {
                item.ItemId = selectedItem.ItemId;
                if (!db.UpdateItem(item))
                {
                    MessageBox.Show("Only Available items can be edited.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                RefreshTable(item.ItemId);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error saving item: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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

    private void BtnMarkSold_Click(object? sender, EventArgs e)
    {
        if (db == null || selectedItem == null || !TryGetPriceAndRate(out decimal price, out decimal rate, true))
        {
            return;
        }

        var (commission, payout) = DatabaseHelper.ComputeSplit(price, rate);
        string msg =
            $"Mark {selectedItem.ItemCode} ({selectedItem.ItemName}) as Sold?\n\n" +
            $"Sale Price: {FormatPeso(price)}\n" +
            $"Store Commission ({rate:0.##}%): {FormatPeso(commission)}\n" +
            $"Seller Payout: {FormatPeso(payout)}";

        if (MessageBox.Show(msg, "Confirm Sale", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        int id = selectedItem.ItemId;
        if (!db.MarkAsSold(id, price, rate))
        {
            MessageBox.Show("This item is already sold.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshTable(id);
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
            $"Amount: {FormatPeso(selectedItem.SellerPayout)}\n" +
            $"Method: {method}";

        if (MessageBox.Show(msg, "Confirm Payout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        int id = selectedItem.ItemId;
        if (!db.MarkAsPaid(id, method))
        {
            MessageBox.Show("This item is already paid out.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshTable(id);
    }

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (!isLoadingFilter)
        {
            RefreshTable();
        }
    }

    private void CmbFilterStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (!isLoadingFilter)
        {
            RefreshTable();
        }
    }

    private void BtnClearSearch_Click(object? sender, EventArgs e)
    {
        isLoadingFilter = true;
        txtSearch.Clear();
        cmbFilterStatus.SelectedIndex = 0;
        isLoadingFilter = false;
        RefreshTable();
    }
}
