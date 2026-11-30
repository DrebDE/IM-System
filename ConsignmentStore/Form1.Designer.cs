namespace ConsignmentStore;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox grpStatAvailable;
    private Label lblStatAvailable;
    private GroupBox grpStatSales;
    private Label lblStatSales;
    private GroupBox grpStatCommission;
    private Label lblStatCommission;
    private GroupBox grpStatOwed;
    private Label lblStatOwed;
    private GroupBox grpInventory;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnClearSearch;
    private Label lblFilterStatus;
    private ComboBox cmbFilterStatus;
    private Button btnNewItem;
    private DataGridView dgvItems;
    private Label lblItemCount;
    private GroupBox grpDetails;
    private Label lblDetailStatus;
    private Label lblItemCode;
    private TextBox txtItemCode;
    private Label lblItemName;
    private TextBox txtItemName;
    private Label lblSellerName;
    private TextBox txtSellerName;
    private Label lblCategory;
    private ComboBox cmbCategory;
    private Label lblPrice;
    private TextBox txtPrice;
    private Label lblRate;
    private TextBox txtRate;
    private Label lblCommissionTitle;
    private Label lblCommissionValue;
    private Label lblPayoutTitle;
    private Label lblPayoutValue;
    private Button btnSave;
    private Button btnDelete;
    private Label lblPaymentMethod;
    private ComboBox cmbPaymentMethod;
    private Button btnMarkSold;
    private Button btnMarkPaid;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        grpStatAvailable = new GroupBox();
        lblStatAvailable = new Label();
        grpStatSales = new GroupBox();
        lblStatSales = new Label();
        grpStatCommission = new GroupBox();
        lblStatCommission = new Label();
        grpStatOwed = new GroupBox();
        lblStatOwed = new Label();
        grpInventory = new GroupBox();
        lblItemCount = new Label();
        dgvItems = new DataGridView();
        btnNewItem = new Button();
        cmbFilterStatus = new ComboBox();
        lblFilterStatus = new Label();
        btnClearSearch = new Button();
        btnSearch = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        grpDetails = new GroupBox();
        btnMarkPaid = new Button();
        btnMarkSold = new Button();
        cmbPaymentMethod = new ComboBox();
        lblPaymentMethod = new Label();
        btnDelete = new Button();
        btnSave = new Button();
        lblPayoutValue = new Label();
        lblPayoutTitle = new Label();
        lblCommissionValue = new Label();
        lblCommissionTitle = new Label();
        txtRate = new TextBox();
        lblRate = new Label();
        txtPrice = new TextBox();
        lblPrice = new Label();
        cmbCategory = new ComboBox();
        lblCategory = new Label();
        txtSellerName = new TextBox();
        lblSellerName = new Label();
        txtItemName = new TextBox();
        lblItemName = new Label();
        txtItemCode = new TextBox();
        lblItemCode = new Label();
        lblDetailStatus = new Label();
        grpStatAvailable.SuspendLayout();
        grpStatSales.SuspendLayout();
        grpStatCommission.SuspendLayout();
        grpStatOwed.SuspendLayout();
        grpInventory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        grpDetails.SuspendLayout();
        SuspendLayout();

        // Top 4 plain GroupBox summary boxes (standard WinForms)
        grpStatAvailable.Controls.Add(lblStatAvailable);
        grpStatAvailable.Location = new Point(12, 12);
        grpStatAvailable.Name = "grpStatAvailable";
        grpStatAvailable.Size = new Size(238, 56);
        grpStatAvailable.TabIndex = 0;
        grpStatAvailable.TabStop = false;
        grpStatAvailable.Text = "Available Items";

        lblStatAvailable.AutoSize = true;
        lblStatAvailable.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatAvailable.Location = new Point(12, 24);
        lblStatAvailable.Name = "lblStatAvailable";
        lblStatAvailable.Size = new Size(16, 17);
        lblStatAvailable.TabIndex = 0;
        lblStatAvailable.Text = "0";

        grpStatSales.Controls.Add(lblStatSales);
        grpStatSales.Location = new Point(260, 12);
        grpStatSales.Name = "grpStatSales";
        grpStatSales.Size = new Size(238, 56);
        grpStatSales.TabIndex = 1;
        grpStatSales.TabStop = false;
        grpStatSales.Text = "Total Sales";

        lblStatSales.AutoSize = true;
        lblStatSales.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatSales.Location = new Point(12, 24);
        lblStatSales.Name = "lblStatSales";
        lblStatSales.Size = new Size(44, 17);
        lblStatSales.TabIndex = 0;
        lblStatSales.Text = "₱0.00";

        grpStatCommission.Controls.Add(lblStatCommission);
        grpStatCommission.Location = new Point(508, 12);
        grpStatCommission.Name = "grpStatCommission";
        grpStatCommission.Size = new Size(238, 56);
        grpStatCommission.TabIndex = 2;
        grpStatCommission.TabStop = false;
        grpStatCommission.Text = "Store Commission";

        lblStatCommission.AutoSize = true;
        lblStatCommission.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatCommission.Location = new Point(12, 24);
        lblStatCommission.Name = "lblStatCommission";
        lblStatCommission.Size = new Size(44, 17);
        lblStatCommission.TabIndex = 0;
        lblStatCommission.Text = "₱0.00";

        grpStatOwed.Controls.Add(lblStatOwed);
        grpStatOwed.Location = new Point(756, 12);
        grpStatOwed.Name = "grpStatOwed";
        grpStatOwed.Size = new Size(242, 56);
        grpStatOwed.TabIndex = 3;
        grpStatOwed.TabStop = false;
        grpStatOwed.Text = "Owed to Sellers";

        lblStatOwed.AutoSize = true;
        lblStatOwed.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatOwed.Location = new Point(12, 24);
        lblStatOwed.Name = "lblStatOwed";
        lblStatOwed.Size = new Size(44, 17);
        lblStatOwed.TabIndex = 0;
        lblStatOwed.Text = "₱0.00";

        // Left: Inventory GroupBox
        grpInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpInventory.Controls.Add(lblItemCount);
        grpInventory.Controls.Add(dgvItems);
        grpInventory.Controls.Add(btnNewItem);
        grpInventory.Controls.Add(cmbFilterStatus);
        grpInventory.Controls.Add(lblFilterStatus);
        grpInventory.Controls.Add(btnClearSearch);
        grpInventory.Controls.Add(btnSearch);
        grpInventory.Controls.Add(txtSearch);
        grpInventory.Controls.Add(lblSearch);
        grpInventory.Location = new Point(12, 76);
        grpInventory.Name = "grpInventory";
        grpInventory.Size = new Size(672, 492);
        grpInventory.TabIndex = 4;
        grpInventory.TabStop = false;
        grpInventory.Text = "Inventory";

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 22);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(124, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search Code or Seller";

        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(12, 40);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(246, 23);
        txtSearch.TabIndex = 1;
        txtSearch.KeyDown += TxtSearch_KeyDown;

        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSearch.Location = new Point(264, 38);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(72, 26);
        btnSearch.TabIndex = 2;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;

        btnClearSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClearSearch.Location = new Point(342, 38);
        btnClearSearch.Name = "btnClearSearch";
        btnClearSearch.Size = new Size(76, 26);
        btnClearSearch.TabIndex = 3;
        btnClearSearch.Text = "Show All";
        btnClearSearch.UseVisualStyleBackColor = true;
        btnClearSearch.Click += BtnClearSearch_Click;

        lblFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFilterStatus.AutoSize = true;
        lblFilterStatus.Location = new Point(428, 22);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(84, 15);
        lblFilterStatus.TabIndex = 4;
        lblFilterStatus.Text = "Filter by Status";

        cmbFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.FormattingEnabled = true;
        cmbFilterStatus.Location = new Point(428, 40);
        cmbFilterStatus.Name = "cmbFilterStatus";
        cmbFilterStatus.Size = new Size(124, 23);
        cmbFilterStatus.TabIndex = 5;
        cmbFilterStatus.SelectedIndexChanged += CmbFilterStatus_SelectedIndexChanged;

        btnNewItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNewItem.Location = new Point(560, 38);
        btnNewItem.Name = "btnNewItem";
        btnNewItem.Size = new Size(98, 26);
        btnNewItem.TabIndex = 6;
        btnNewItem.Text = "New Item";
        btnNewItem.UseVisualStyleBackColor = true;
        btnNewItem.Click += BtnNewItem_Click;

        // Default WinForms DataGridView
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AllowUserToResizeRows = false;
        dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvItems.BackgroundColor = SystemColors.AppWorkspace;
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvItems.Location = new Point(12, 74);
        dgvItems.MultiSelect = false;
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersVisible = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(646, 382);
        dgvItems.TabIndex = 7;
        dgvItems.CellClick += DgvItems_CellClick;

        lblItemCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblItemCount.AutoSize = true;
        lblItemCount.Location = new Point(12, 466);
        lblItemCount.Name = "lblItemCount";
        lblItemCount.Size = new Size(46, 15);
        lblItemCount.TabIndex = 8;
        lblItemCount.Text = "0 items";

        // Right: Item Details GroupBox
        grpDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        grpDetails.Controls.Add(btnMarkPaid);
        grpDetails.Controls.Add(btnMarkSold);
        grpDetails.Controls.Add(cmbPaymentMethod);
        grpDetails.Controls.Add(lblPaymentMethod);
        grpDetails.Controls.Add(btnDelete);
        grpDetails.Controls.Add(btnSave);
        grpDetails.Controls.Add(lblPayoutValue);
        grpDetails.Controls.Add(lblPayoutTitle);
        grpDetails.Controls.Add(lblCommissionValue);
        grpDetails.Controls.Add(lblCommissionTitle);
        grpDetails.Controls.Add(txtRate);
        grpDetails.Controls.Add(lblRate);
        grpDetails.Controls.Add(txtPrice);
        grpDetails.Controls.Add(lblPrice);
        grpDetails.Controls.Add(cmbCategory);
        grpDetails.Controls.Add(lblCategory);
        grpDetails.Controls.Add(txtSellerName);
        grpDetails.Controls.Add(lblSellerName);
        grpDetails.Controls.Add(txtItemName);
        grpDetails.Controls.Add(lblItemName);
        grpDetails.Controls.Add(txtItemCode);
        grpDetails.Controls.Add(lblItemCode);
        grpDetails.Controls.Add(lblDetailStatus);
        grpDetails.Location = new Point(694, 76);
        grpDetails.Name = "grpDetails";
        grpDetails.Size = new Size(304, 492);
        grpDetails.TabIndex = 5;
        grpDetails.TabStop = false;
        grpDetails.Text = "Item Details";

        lblDetailStatus.AutoSize = true;
        lblDetailStatus.Location = new Point(14, 24);
        lblDetailStatus.Name = "lblDetailStatus";
        lblDetailStatus.Size = new Size(92, 15);
        lblDetailStatus.TabIndex = 0;
        lblDetailStatus.Text = "Status: New Item";

        lblItemCode.AutoSize = true;
        lblItemCode.Location = new Point(14, 48);
        lblItemCode.Name = "lblItemCode";
        lblItemCode.Size = new Size(62, 15);
        lblItemCode.TabIndex = 1;
        lblItemCode.Text = "Item Code";

        txtItemCode.Location = new Point(14, 66);
        txtItemCode.Name = "txtItemCode";
        txtItemCode.ReadOnly = true;
        txtItemCode.Size = new Size(274, 23);
        txtItemCode.TabIndex = 2;
        txtItemCode.TabStop = false;

        lblItemName.AutoSize = true;
        lblItemName.Location = new Point(14, 96);
        lblItemName.Name = "lblItemName";
        lblItemName.Size = new Size(66, 15);
        lblItemName.TabIndex = 3;
        lblItemName.Text = "Item Name";

        txtItemName.Location = new Point(14, 114);
        txtItemName.MaxLength = 120;
        txtItemName.Name = "txtItemName";
        txtItemName.Size = new Size(274, 23);
        txtItemName.TabIndex = 4;

        lblSellerName.AutoSize = true;
        lblSellerName.Location = new Point(14, 144);
        lblSellerName.Name = "lblSellerName";
        lblSellerName.Size = new Size(70, 15);
        lblSellerName.TabIndex = 5;
        lblSellerName.Text = "Seller Name";

        txtSellerName.Location = new Point(14, 162);
        txtSellerName.MaxLength = 100;
        txtSellerName.Name = "txtSellerName";
        txtSellerName.Size = new Size(274, 23);
        txtSellerName.TabIndex = 6;

        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(14, 192);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(55, 15);
        lblCategory.TabIndex = 7;
        lblCategory.Text = "Category";

        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(14, 210);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(274, 23);
        cmbCategory.TabIndex = 8;

        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(14, 240);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(54, 15);
        lblPrice.TabIndex = 9;
        lblPrice.Text = "Price (₱)";

        txtPrice.Location = new Point(14, 258);
        txtPrice.MaxLength = 14;
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(132, 23);
        txtPrice.TabIndex = 10;
        txtPrice.TextChanged += PriceOrRate_TextChanged;

        lblRate.AutoSize = true;
        lblRate.Location = new Point(156, 240);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(51, 15);
        lblRate.TabIndex = 11;
        lblRate.Text = "Rate (%)";

        txtRate.Location = new Point(156, 258);
        txtRate.MaxLength = 8;
        txtRate.Name = "txtRate";
        txtRate.Size = new Size(132, 23);
        txtRate.TabIndex = 12;
        txtRate.Text = "20";
        txtRate.TextChanged += PriceOrRate_TextChanged;

        lblCommissionTitle.AutoSize = true;
        lblCommissionTitle.Location = new Point(14, 294);
        lblCommissionTitle.Name = "lblCommissionTitle";
        lblCommissionTitle.Size = new Size(73, 15);
        lblCommissionTitle.TabIndex = 13;
        lblCommissionTitle.Text = "Commission";

        lblCommissionValue.AutoSize = true;
        lblCommissionValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblCommissionValue.Location = new Point(14, 312);
        lblCommissionValue.Name = "lblCommissionValue";
        lblCommissionValue.Size = new Size(40, 15);
        lblCommissionValue.TabIndex = 14;
        lblCommissionValue.Text = "₱0.00";

        lblPayoutTitle.AutoSize = true;
        lblPayoutTitle.Location = new Point(156, 294);
        lblPayoutTitle.Name = "lblPayoutTitle";
        lblPayoutTitle.Size = new Size(76, 15);
        lblPayoutTitle.TabIndex = 15;
        lblPayoutTitle.Text = "Seller Payout";

        lblPayoutValue.AutoSize = true;
        lblPayoutValue.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblPayoutValue.Location = new Point(156, 312);
        lblPayoutValue.Name = "lblPayoutValue";
        lblPayoutValue.Size = new Size(40, 15);
        lblPayoutValue.TabIndex = 16;
        lblPayoutValue.Text = "₱0.00";

        btnSave.Location = new Point(14, 344);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(176, 32);
        btnSave.TabIndex = 17;
        btnSave.Text = "Add Item";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;

        btnDelete.Enabled = false;
        btnDelete.Location = new Point(198, 344);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(90, 32);
        btnDelete.TabIndex = 18;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += BtnDelete_Click;

        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(14, 388);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(92, 15);
        lblPaymentMethod.TabIndex = 19;
        lblPaymentMethod.Text = "Payout Method";

        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.FormattingEnabled = true;
        cmbPaymentMethod.Location = new Point(14, 406);
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(274, 23);
        cmbPaymentMethod.TabIndex = 20;

        btnMarkSold.Enabled = false;
        btnMarkSold.Location = new Point(14, 440);
        btnMarkSold.Name = "btnMarkSold";
        btnMarkSold.Size = new Size(132, 34);
        btnMarkSold.TabIndex = 21;
        btnMarkSold.Text = "Mark as Sold";
        btnMarkSold.UseVisualStyleBackColor = true;
        btnMarkSold.Click += BtnMarkSold_Click;

        btnMarkPaid.Enabled = false;
        btnMarkPaid.Location = new Point(156, 440);
        btnMarkPaid.Name = "btnMarkPaid";
        btnMarkPaid.Size = new Size(132, 34);
        btnMarkPaid.TabIndex = 22;
        btnMarkPaid.Text = "Mark as Paid";
        btnMarkPaid.UseVisualStyleBackColor = true;
        btnMarkPaid.Click += BtnMarkPaid_Click;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1010, 580);
        Controls.Add(grpDetails);
        Controls.Add(grpInventory);
        Controls.Add(grpStatOwed);
        Controls.Add(grpStatCommission);
        Controls.Add(grpStatSales);
        Controls.Add(grpStatAvailable);
        MinimumSize = new Size(960, 560);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consignment Store System";
        grpStatAvailable.ResumeLayout(false);
        grpStatAvailable.PerformLayout();
        grpStatSales.ResumeLayout(false);
        grpStatSales.PerformLayout();
        grpStatCommission.ResumeLayout(false);
        grpStatCommission.PerformLayout();
        grpStatOwed.ResumeLayout(false);
        grpStatOwed.PerformLayout();
        grpInventory.ResumeLayout(false);
        grpInventory.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        grpDetails.ResumeLayout(false);
        grpDetails.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
