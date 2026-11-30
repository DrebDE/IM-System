namespace ConsignmentStore;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private TableLayoutPanel tblStats;
    private GroupBox grpStatAvailable;
    private Label lblStatAvailable;
    private GroupBox grpStatSales;
    private Label lblStatSales;
    private GroupBox grpStatCommission;
    private Label lblStatCommission;
    private GroupBox grpStatOwed;
    private Label lblStatOwed;
    private GroupBox grpInventory;
    private Button btnNewItem;
    private TextBox txtSearch;
    private ComboBox cmbFilterStatus;
    private Button btnClearSearch;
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
        lblTitle = new Label();
        tblStats = new TableLayoutPanel();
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
        btnClearSearch = new Button();
        cmbFilterStatus = new ComboBox();
        txtSearch = new TextBox();
        btnNewItem = new Button();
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
        tblStats.SuspendLayout();
        grpStatAvailable.SuspendLayout();
        grpStatSales.SuspendLayout();
        grpStatCommission.SuspendLayout();
        grpStatOwed.SuspendLayout();
        grpInventory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        grpDetails.SuspendLayout();
        SuspendLayout();

        // Title
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.Location = new Point(16, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(205, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Consignment Store";

        // 4 Top Summary Boxes
        tblStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tblStats.ColumnCount = 4;
        tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblStats.Controls.Add(grpStatAvailable, 0, 0);
        tblStats.Controls.Add(grpStatSales, 1, 0);
        tblStats.Controls.Add(grpStatCommission, 2, 0);
        tblStats.Controls.Add(grpStatOwed, 3, 0);
        tblStats.Location = new Point(16, 48);
        tblStats.Name = "tblStats";
        tblStats.RowCount = 1;
        tblStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblStats.Size = new Size(988, 68);
        tblStats.TabIndex = 1;

        grpStatAvailable.Controls.Add(lblStatAvailable);
        grpStatAvailable.Dock = DockStyle.Fill;
        grpStatAvailable.Location = new Point(0, 0);
        grpStatAvailable.Margin = new Padding(0, 0, 8, 0);
        grpStatAvailable.Name = "grpStatAvailable";
        grpStatAvailable.Size = new Size(239, 68);
        grpStatAvailable.TabIndex = 0;
        grpStatAvailable.TabStop = false;
        grpStatAvailable.Text = "Available items";

        lblStatAvailable.AutoSize = true;
        lblStatAvailable.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatAvailable.Location = new Point(12, 26);
        lblStatAvailable.Name = "lblStatAvailable";
        lblStatAvailable.Size = new Size(22, 25);
        lblStatAvailable.TabIndex = 0;
        lblStatAvailable.Text = "0";

        grpStatSales.Controls.Add(lblStatSales);
        grpStatSales.Dock = DockStyle.Fill;
        grpStatSales.Location = new Point(251, 0);
        grpStatSales.Margin = new Padding(4, 0, 8, 0);
        grpStatSales.Name = "grpStatSales";
        grpStatSales.Size = new Size(235, 68);
        grpStatSales.TabIndex = 1;
        grpStatSales.TabStop = false;
        grpStatSales.Text = "Total sales";

        lblStatSales.AutoSize = true;
        lblStatSales.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatSales.Location = new Point(12, 26);
        lblStatSales.Name = "lblStatSales";
        lblStatSales.Size = new Size(64, 25);
        lblStatSales.TabIndex = 0;
        lblStatSales.Text = "₱0.00";

        grpStatCommission.Controls.Add(lblStatCommission);
        grpStatCommission.Dock = DockStyle.Fill;
        grpStatCommission.Location = new Point(498, 0);
        grpStatCommission.Margin = new Padding(4, 0, 8, 0);
        grpStatCommission.Name = "grpStatCommission";
        grpStatCommission.Size = new Size(235, 68);
        grpStatCommission.TabIndex = 2;
        grpStatCommission.TabStop = false;
        grpStatCommission.Text = "Store commission";

        lblStatCommission.AutoSize = true;
        lblStatCommission.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatCommission.Location = new Point(12, 26);
        lblStatCommission.Name = "lblStatCommission";
        lblStatCommission.Size = new Size(64, 25);
        lblStatCommission.TabIndex = 0;
        lblStatCommission.Text = "₱0.00";

        grpStatOwed.Controls.Add(lblStatOwed);
        grpStatOwed.Dock = DockStyle.Fill;
        grpStatOwed.Location = new Point(745, 0);
        grpStatOwed.Margin = new Padding(4, 0, 0, 0);
        grpStatOwed.Name = "grpStatOwed";
        grpStatOwed.Size = new Size(243, 68);
        grpStatOwed.TabIndex = 3;
        grpStatOwed.TabStop = false;
        grpStatOwed.Text = "Owed to sellers";

        lblStatOwed.AutoSize = true;
        lblStatOwed.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblStatOwed.Location = new Point(12, 26);
        lblStatOwed.Name = "lblStatOwed";
        lblStatOwed.Size = new Size(64, 25);
        lblStatOwed.TabIndex = 0;
        lblStatOwed.Text = "₱0.00";

        // Left Section: Inventory
        grpInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpInventory.Controls.Add(lblItemCount);
        grpInventory.Controls.Add(dgvItems);
        grpInventory.Controls.Add(btnClearSearch);
        grpInventory.Controls.Add(cmbFilterStatus);
        grpInventory.Controls.Add(txtSearch);
        grpInventory.Controls.Add(btnNewItem);
        grpInventory.Location = new Point(16, 128);
        grpInventory.Name = "grpInventory";
        grpInventory.Size = new Size(668, 480);
        grpInventory.TabIndex = 2;
        grpInventory.TabStop = false;
        grpInventory.Text = "Inventory";

        btnNewItem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNewItem.Location = new Point(558, 18);
        btnNewItem.Name = "btnNewItem";
        btnNewItem.Size = new Size(96, 28);
        btnNewItem.TabIndex = 0;
        btnNewItem.Text = "+ New item";
        btnNewItem.UseVisualStyleBackColor = true;
        btnNewItem.Click += BtnNewItem_Click;

        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(14, 54);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search code or seller";
        txtSearch.Size = new Size(424, 23);
        txtSearch.TabIndex = 1;
        txtSearch.TextChanged += TxtSearch_TextChanged;

        cmbFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.FormattingEnabled = true;
        cmbFilterStatus.Location = new Point(446, 54);
        cmbFilterStatus.Name = "cmbFilterStatus";
        cmbFilterStatus.Size = new Size(134, 23);
        cmbFilterStatus.TabIndex = 2;
        cmbFilterStatus.SelectedIndexChanged += CmbFilterStatus_SelectedIndexChanged;

        btnClearSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClearSearch.Location = new Point(588, 52);
        btnClearSearch.Name = "btnClearSearch";
        btnClearSearch.Size = new Size(66, 26);
        btnClearSearch.TabIndex = 3;
        btnClearSearch.Text = "Clear";
        btnClearSearch.UseVisualStyleBackColor = true;
        btnClearSearch.Click += BtnClearSearch_Click;

        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AllowUserToResizeRows = false;
        dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvItems.BackgroundColor = SystemColors.Window;
        dgvItems.BorderStyle = BorderStyle.FixedSingle;
        dgvItems.ColumnHeadersHeight = 30;
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvItems.Location = new Point(14, 88);
        dgvItems.MultiSelect = false;
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersVisible = false;
        dgvItems.RowTemplate.Height = 28;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(640, 356);
        dgvItems.TabIndex = 4;
        dgvItems.CellClick += DgvItems_CellClick;

        lblItemCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblItemCount.AutoSize = true;
        lblItemCount.ForeColor = SystemColors.GrayText;
        lblItemCount.Location = new Point(14, 454);
        lblItemCount.Name = "lblItemCount";
        lblItemCount.Size = new Size(46, 15);
        lblItemCount.TabIndex = 5;
        lblItemCount.Text = "0 items";

        // Right Section: Item details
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
        grpDetails.Location = new Point(698, 128);
        grpDetails.Name = "grpDetails";
        grpDetails.Size = new Size(306, 480);
        grpDetails.TabIndex = 3;
        grpDetails.TabStop = false;
        grpDetails.Text = "Item details";

        lblDetailStatus.AutoSize = true;
        lblDetailStatus.ForeColor = SystemColors.GrayText;
        lblDetailStatus.Location = new Point(14, 24);
        lblDetailStatus.Name = "lblDetailStatus";
        lblDetailStatus.Size = new Size(100, 15);
        lblDetailStatus.TabIndex = 0;
        lblDetailStatus.Text = "New item";

        lblItemCode.AutoSize = true;
        lblItemCode.Location = new Point(14, 48);
        lblItemCode.Name = "lblItemCode";
        lblItemCode.Size = new Size(62, 15);
        lblItemCode.TabIndex = 1;
        lblItemCode.Text = "Item Code";

        txtItemCode.Location = new Point(14, 66);
        txtItemCode.Name = "txtItemCode";
        txtItemCode.ReadOnly = true;
        txtItemCode.Size = new Size(276, 23);
        txtItemCode.TabIndex = 2;
        txtItemCode.TabStop = false;

        lblItemName.AutoSize = true;
        lblItemName.Location = new Point(14, 96);
        lblItemName.Name = "lblItemName";
        lblItemName.Size = new Size(64, 15);
        lblItemName.TabIndex = 3;
        lblItemName.Text = "Item name";

        txtItemName.Location = new Point(14, 114);
        txtItemName.MaxLength = 120;
        txtItemName.Name = "txtItemName";
        txtItemName.Size = new Size(276, 23);
        txtItemName.TabIndex = 4;

        lblSellerName.AutoSize = true;
        lblSellerName.Location = new Point(14, 144);
        lblSellerName.Name = "lblSellerName";
        lblSellerName.Size = new Size(68, 15);
        lblSellerName.TabIndex = 5;
        lblSellerName.Text = "Seller name";

        txtSellerName.Location = new Point(14, 162);
        txtSellerName.MaxLength = 100;
        txtSellerName.Name = "txtSellerName";
        txtSellerName.Size = new Size(276, 23);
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
        cmbCategory.Size = new Size(276, 23);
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
        txtPrice.Size = new Size(134, 23);
        txtPrice.TabIndex = 10;
        txtPrice.TextChanged += PriceOrRate_TextChanged;

        lblRate.AutoSize = true;
        lblRate.Location = new Point(158, 240);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(51, 15);
        lblRate.TabIndex = 11;
        lblRate.Text = "Rate (%)";

        txtRate.Location = new Point(158, 258);
        txtRate.MaxLength = 8;
        txtRate.Name = "txtRate";
        txtRate.Size = new Size(132, 23);
        txtRate.TabIndex = 12;
        txtRate.Text = "20";
        txtRate.TextChanged += PriceOrRate_TextChanged;

        lblCommissionTitle.AutoSize = true;
        lblCommissionTitle.ForeColor = SystemColors.GrayText;
        lblCommissionTitle.Location = new Point(14, 292);
        lblCommissionTitle.Name = "lblCommissionTitle";
        lblCommissionTitle.Size = new Size(73, 15);
        lblCommissionTitle.TabIndex = 13;
        lblCommissionTitle.Text = "Commission";

        lblCommissionValue.AutoSize = true;
        lblCommissionValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblCommissionValue.Location = new Point(14, 309);
        lblCommissionValue.Name = "lblCommissionValue";
        lblCommissionValue.Size = new Size(46, 19);
        lblCommissionValue.TabIndex = 14;
        lblCommissionValue.Text = "₱0.00";

        lblPayoutTitle.AutoSize = true;
        lblPayoutTitle.ForeColor = SystemColors.GrayText;
        lblPayoutTitle.Location = new Point(158, 292);
        lblPayoutTitle.Name = "lblPayoutTitle";
        lblPayoutTitle.Size = new Size(76, 15);
        lblPayoutTitle.TabIndex = 15;
        lblPayoutTitle.Text = "Seller payout";

        lblPayoutValue.AutoSize = true;
        lblPayoutValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblPayoutValue.Location = new Point(158, 309);
        lblPayoutValue.Name = "lblPayoutValue";
        lblPayoutValue.Size = new Size(46, 19);
        lblPayoutValue.TabIndex = 16;
        lblPayoutValue.Text = "₱0.00";

        btnSave.Location = new Point(14, 340);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(184, 32);
        btnSave.TabIndex = 17;
        btnSave.Text = "Add item";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;

        btnDelete.Enabled = false;
        btnDelete.Location = new Point(206, 340);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(84, 32);
        btnDelete.TabIndex = 18;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += BtnDelete_Click;

        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(14, 384);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(92, 15);
        lblPaymentMethod.TabIndex = 19;
        lblPaymentMethod.Text = "Payout method";

        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.FormattingEnabled = true;
        cmbPaymentMethod.Location = new Point(14, 402);
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(276, 23);
        cmbPaymentMethod.TabIndex = 20;

        btnMarkSold.Enabled = false;
        btnMarkSold.Location = new Point(14, 434);
        btnMarkSold.Name = "btnMarkSold";
        btnMarkSold.Size = new Size(134, 32);
        btnMarkSold.TabIndex = 21;
        btnMarkSold.Text = "Mark as sold";
        btnMarkSold.UseVisualStyleBackColor = true;
        btnMarkSold.Click += BtnMarkSold_Click;

        btnMarkPaid.Enabled = false;
        btnMarkPaid.Location = new Point(156, 434);
        btnMarkPaid.Name = "btnMarkPaid";
        btnMarkPaid.Size = new Size(134, 32);
        btnMarkPaid.TabIndex = 22;
        btnMarkPaid.Text = "Mark as paid";
        btnMarkPaid.UseVisualStyleBackColor = true;
        btnMarkPaid.Click += BtnMarkPaid_Click;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1020, 624);
        Controls.Add(grpDetails);
        Controls.Add(grpInventory);
        Controls.Add(tblStats);
        Controls.Add(lblTitle);
        MinimumSize = new Size(960, 600);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consignment Store System";
        tblStats.ResumeLayout(false);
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
        PerformLayout();
    }

    #endregion
}
