namespace ConsignmentStore;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox grpTopBar;
    private Label lblSummary;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnShowAll;
    private Label lblFilterStatus;
    private ComboBox cmbFilterStatus;
    private LinkLabel lnkDbPath;
    private DataGridView dgvItems;
    private GroupBox grpItemInfo;
    private Label lblItemCode;
    private TextBox txtItemCode;
    private Label lblSellerName;
    private TextBox txtSellerName;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblCategory;
    private ComboBox cmbCategory;
    private Label lblItemName;
    private TextBox txtItemName;
    private Label lblPrice;
    private TextBox txtPrice;
    private Label lblRate;
    private TextBox txtRate;
    private Label lblSplitPreview;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private GroupBox grpSalePayout;
    private Label lblSelectedInfo;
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
        grpTopBar = new GroupBox();
        lnkDbPath = new LinkLabel();
        cmbFilterStatus = new ComboBox();
        lblFilterStatus = new Label();
        btnShowAll = new Button();
        btnSearch = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        lblSummary = new Label();
        dgvItems = new DataGridView();
        grpItemInfo = new GroupBox();
        btnClear = new Button();
        btnDelete = new Button();
        btnUpdate = new Button();
        btnAdd = new Button();
        lblSplitPreview = new Label();
        txtRate = new TextBox();
        lblRate = new Label();
        txtPrice = new TextBox();
        lblPrice = new Label();
        txtItemName = new TextBox();
        lblItemName = new Label();
        cmbCategory = new ComboBox();
        lblCategory = new Label();
        txtPhone = new TextBox();
        lblPhone = new Label();
        txtSellerName = new TextBox();
        lblSellerName = new Label();
        txtItemCode = new TextBox();
        lblItemCode = new Label();
        grpSalePayout = new GroupBox();
        btnMarkPaid = new Button();
        btnMarkSold = new Button();
        cmbPaymentMethod = new ComboBox();
        lblPaymentMethod = new Label();
        lblSelectedInfo = new Label();
        grpTopBar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        grpItemInfo.SuspendLayout();
        grpSalePayout.SuspendLayout();
        SuspendLayout();

        // grpTopBar (Full-width top summary + search/filter bar)
        grpTopBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpTopBar.Controls.Add(lnkDbPath);
        grpTopBar.Controls.Add(cmbFilterStatus);
        grpTopBar.Controls.Add(lblFilterStatus);
        grpTopBar.Controls.Add(btnShowAll);
        grpTopBar.Controls.Add(btnSearch);
        grpTopBar.Controls.Add(txtSearch);
        grpTopBar.Controls.Add(lblSearch);
        grpTopBar.Controls.Add(lblSummary);
        grpTopBar.Location = new Point(12, 10);
        grpTopBar.Name = "grpTopBar";
        grpTopBar.Size = new Size(1056, 76);
        grpTopBar.TabIndex = 0;
        grpTopBar.TabStop = false;
        grpTopBar.Text = "Store Overview & Search";

        // lblSummary
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblSummary.Location = new Point(12, 20);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(340, 15);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "Available: 0  |  Total Sales: $0.00  |  Store Commission: $0.00  |  Owed to Sellers: $0.00";

        // lnkDbPath
        lnkDbPath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lnkDbPath.AutoSize = true;
        lnkDbPath.Location = new Point(954, 20);
        lnkDbPath.Name = "lnkDbPath";
        lnkDbPath.Size = new Size(88, 15);
        lnkDbPath.TabIndex = 1;
        lnkDbPath.TabStop = true;
        lnkDbPath.Text = "Database Path";
        lnkDbPath.LinkClicked += LnkDbPath_LinkClicked;

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 46);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(118, 15);
        lblSearch.TabIndex = 2;
        lblSearch.Text = "Search Code / Seller:";

        // txtSearch
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(136, 42);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(462, 23);
        txtSearch.TabIndex = 3;
        txtSearch.KeyDown += TxtSearch_KeyDown;

        // btnSearch
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSearch.Location = new Point(606, 40);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(86, 26);
        btnSearch.TabIndex = 4;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;

        // btnShowAll
        btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnShowAll.Location = new Point(698, 40);
        btnShowAll.Name = "btnShowAll";
        btnShowAll.Size = new Size(86, 26);
        btnShowAll.TabIndex = 5;
        btnShowAll.Text = "Reset";
        btnShowAll.UseVisualStyleBackColor = true;
        btnShowAll.Click += BtnShowAll_Click;

        // lblFilterStatus
        lblFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFilterStatus.AutoSize = true;
        lblFilterStatus.Location = new Point(804, 46);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(82, 15);
        lblFilterStatus.TabIndex = 6;
        lblFilterStatus.Text = "Status Filter:";

        // cmbFilterStatus
        cmbFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.FormattingEnabled = true;
        cmbFilterStatus.Location = new Point(892, 42);
        cmbFilterStatus.Name = "cmbFilterStatus";
        cmbFilterStatus.Size = new Size(150, 23);
        cmbFilterStatus.TabIndex = 7;
        cmbFilterStatus.SelectedIndexChanged += CmbFilterStatus_SelectedIndexChanged;

        // dgvItems (Full-width middle table)
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AllowUserToResizeRows = false;
        dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvItems.BackgroundColor = SystemColors.AppWorkspace;
        dgvItems.BorderStyle = BorderStyle.FixedSingle;
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvItems.Location = new Point(12, 94);
        dgvItems.MultiSelect = false;
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersVisible = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(1056, 286);
        dgvItems.TabIndex = 1;
        dgvItems.CellClick += DgvItems_CellClick;

        // grpItemInfo (Bottom-left horizontal form)
        grpItemInfo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpItemInfo.Controls.Add(btnClear);
        grpItemInfo.Controls.Add(btnDelete);
        grpItemInfo.Controls.Add(btnUpdate);
        grpItemInfo.Controls.Add(btnAdd);
        grpItemInfo.Controls.Add(lblSplitPreview);
        grpItemInfo.Controls.Add(txtRate);
        grpItemInfo.Controls.Add(lblRate);
        grpItemInfo.Controls.Add(txtPrice);
        grpItemInfo.Controls.Add(lblPrice);
        grpItemInfo.Controls.Add(txtItemName);
        grpItemInfo.Controls.Add(lblItemName);
        grpItemInfo.Controls.Add(cmbCategory);
        grpItemInfo.Controls.Add(lblCategory);
        grpItemInfo.Controls.Add(txtPhone);
        grpItemInfo.Controls.Add(lblPhone);
        grpItemInfo.Controls.Add(txtSellerName);
        grpItemInfo.Controls.Add(lblSellerName);
        grpItemInfo.Controls.Add(txtItemCode);
        grpItemInfo.Controls.Add(lblItemCode);
        grpItemInfo.Location = new Point(12, 388);
        grpItemInfo.Name = "grpItemInfo";
        grpItemInfo.Size = new Size(694, 174);
        grpItemInfo.TabIndex = 2;
        grpItemInfo.TabStop = false;
        grpItemInfo.Text = "Item & Seller Details";

        // Row 1 inside grpItemInfo
        lblItemCode.AutoSize = true;
        lblItemCode.Location = new Point(12, 22);
        lblItemCode.Name = "lblItemCode";
        lblItemCode.Size = new Size(62, 15);
        lblItemCode.TabIndex = 0;
        lblItemCode.Text = "Item Code";

        txtItemCode.Location = new Point(12, 40);
        txtItemCode.MaxLength = 40;
        txtItemCode.Name = "txtItemCode";
        txtItemCode.Size = new Size(112, 23);
        txtItemCode.TabIndex = 1;

        lblSellerName.AutoSize = true;
        lblSellerName.Location = new Point(134, 22);
        lblSellerName.Name = "lblSellerName";
        lblSellerName.Size = new Size(70, 15);
        lblSellerName.TabIndex = 2;
        lblSellerName.Text = "Seller Name";

        txtSellerName.Location = new Point(134, 40);
        txtSellerName.MaxLength = 100;
        txtSellerName.Name = "txtSellerName";
        txtSellerName.Size = new Size(216, 23);
        txtSellerName.TabIndex = 3;

        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(360, 22);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(92, 15);
        lblPhone.TabIndex = 4;
        lblPhone.Text = "Phone (optional)";

        txtPhone.Location = new Point(360, 40);
        txtPhone.MaxLength = 30;
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(146, 23);
        txtPhone.TabIndex = 5;

        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(516, 22);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(55, 15);
        lblCategory.TabIndex = 6;
        lblCategory.Text = "Category";

        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(516, 40);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(164, 23);
        cmbCategory.TabIndex = 7;

        // Row 2 inside grpItemInfo
        lblItemName.AutoSize = true;
        lblItemName.Location = new Point(12, 72);
        lblItemName.Name = "lblItemName";
        lblItemName.Size = new Size(66, 15);
        lblItemName.TabIndex = 8;
        lblItemName.Text = "Item Name";

        txtItemName.Location = new Point(12, 90);
        txtItemName.MaxLength = 120;
        txtItemName.Name = "txtItemName";
        txtItemName.Size = new Size(236, 23);
        txtItemName.TabIndex = 9;

        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(258, 72);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(51, 15);
        lblPrice.TabIndex = 10;
        lblPrice.Text = "Price ($)";

        txtPrice.Location = new Point(258, 90);
        txtPrice.MaxLength = 14;
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(92, 23);
        txtPrice.TabIndex = 11;
        txtPrice.TextChanged += PriceOrRate_TextChanged;

        lblRate.AutoSize = true;
        lblRate.Location = new Point(360, 72);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(51, 15);
        lblRate.TabIndex = 12;
        lblRate.Text = "Rate (%)";

        txtRate.Location = new Point(360, 90);
        txtRate.MaxLength = 8;
        txtRate.Name = "txtRate";
        txtRate.Size = new Size(70, 23);
        txtRate.TabIndex = 13;
        txtRate.Text = "20";
        txtRate.TextChanged += PriceOrRate_TextChanged;

        lblSplitPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblSplitPreview.Location = new Point(442, 82);
        lblSplitPreview.Name = "lblSplitPreview";
        lblSplitPreview.Size = new Size(238, 36);
        lblSplitPreview.TabIndex = 14;
        lblSplitPreview.Text = "Commission: $0.00\nSeller Payout: $0.00";

        // Row 3 inside grpItemInfo: single horizontal row of CRUD buttons
        btnAdd.Location = new Point(12, 128);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(124, 32);
        btnAdd.TabIndex = 15;
        btnAdd.Text = "Add Item";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += BtnAdd_Click;

        btnUpdate.Enabled = false;
        btnUpdate.Location = new Point(144, 128);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(124, 32);
        btnUpdate.TabIndex = 16;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += BtnUpdate_Click;

        btnDelete.Enabled = false;
        btnDelete.Location = new Point(276, 128);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(124, 32);
        btnDelete.TabIndex = 17;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += BtnDelete_Click;

        btnClear.Location = new Point(408, 128);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(124, 32);
        btnClear.TabIndex = 18;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += BtnClear_Click;

        // grpSalePayout (Bottom-right box for recording sales and seller payouts)
        grpSalePayout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        grpSalePayout.Controls.Add(btnMarkPaid);
        grpSalePayout.Controls.Add(btnMarkSold);
        grpSalePayout.Controls.Add(cmbPaymentMethod);
        grpSalePayout.Controls.Add(lblPaymentMethod);
        grpSalePayout.Controls.Add(lblSelectedInfo);
        grpSalePayout.Location = new Point(716, 388);
        grpSalePayout.Name = "grpSalePayout";
        grpSalePayout.Size = new Size(352, 174);
        grpSalePayout.TabIndex = 3;
        grpSalePayout.TabStop = false;
        grpSalePayout.Text = "Record Sale & Seller Payout";

        // lblSelectedInfo
        lblSelectedInfo.ForeColor = SystemColors.GrayText;
        lblSelectedInfo.Location = new Point(12, 24);
        lblSelectedInfo.Name = "lblSelectedInfo";
        lblSelectedInfo.Size = new Size(328, 42);
        lblSelectedInfo.TabIndex = 0;
        lblSelectedInfo.Text = "Click a row in the table above to mark an Available item as Sold, or pay an Unpaid seller.";

        // lblPaymentMethod
        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(12, 82);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(96, 15);
        lblPaymentMethod.TabIndex = 1;
        lblPaymentMethod.Text = "Payout Method:";

        // cmbPaymentMethod
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.FormattingEnabled = true;
        cmbPaymentMethod.Location = new Point(116, 78);
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(224, 23);
        cmbPaymentMethod.TabIndex = 2;

        // btnMarkSold
        btnMarkSold.Enabled = false;
        btnMarkSold.Location = new Point(12, 122);
        btnMarkSold.Name = "btnMarkSold";
        btnMarkSold.Size = new Size(158, 38);
        btnMarkSold.TabIndex = 3;
        btnMarkSold.Text = "Mark as Sold";
        btnMarkSold.UseVisualStyleBackColor = true;
        btnMarkSold.Click += BtnMarkSold_Click;

        // btnMarkPaid
        btnMarkPaid.Enabled = false;
        btnMarkPaid.Location = new Point(182, 122);
        btnMarkPaid.Name = "btnMarkPaid";
        btnMarkPaid.Size = new Size(158, 38);
        btnMarkPaid.TabIndex = 4;
        btnMarkPaid.Text = "Mark as Paid";
        btnMarkPaid.UseVisualStyleBackColor = true;
        btnMarkPaid.Click += BtnMarkPaid_Click;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1080, 574);
        Controls.Add(grpSalePayout);
        Controls.Add(grpItemInfo);
        Controls.Add(dgvItems);
        Controls.Add(grpTopBar);
        MinimumSize = new Size(1020, 540);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consignment Store System";
        grpTopBar.ResumeLayout(false);
        grpTopBar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        grpItemInfo.ResumeLayout(false);
        grpItemInfo.PerformLayout();
        grpSalePayout.ResumeLayout(false);
        grpSalePayout.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
}
