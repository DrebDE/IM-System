namespace ConsignmentStore;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox grpItemInfo;
    private Label lblSellerName;
    private TextBox txtSellerName;
    private Label lblItemCode;
    private TextBox txtItemCode;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblItemName;
    private TextBox txtItemName;
    private Label lblCategory;
    private ComboBox cmbCategory;
    private Label lblPrice;
    private TextBox txtPrice;
    private Label lblRate;
    private TextBox txtRate;
    private Label lblSplitPreview;
    private GroupBox grpActions;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private GroupBox grpSalePayout;
    private Label lblPaymentMethod;
    private ComboBox cmbPaymentMethod;
    private Button btnMarkSold;
    private Button btnMarkPaid;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnShowAll;
    private Label lblFilterStatus;
    private ComboBox cmbFilterStatus;
    private DataGridView dgvItems;
    private Label lblSummary;
    private LinkLabel lnkDbPath;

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
        grpItemInfo = new GroupBox();
        lblSplitPreview = new Label();
        txtRate = new TextBox();
        lblRate = new Label();
        txtPrice = new TextBox();
        lblPrice = new Label();
        cmbCategory = new ComboBox();
        lblCategory = new Label();
        txtItemName = new TextBox();
        lblItemName = new Label();
        txtPhone = new TextBox();
        lblPhone = new Label();
        txtItemCode = new TextBox();
        lblItemCode = new Label();
        txtSellerName = new TextBox();
        lblSellerName = new Label();
        grpActions = new GroupBox();
        btnClear = new Button();
        btnDelete = new Button();
        btnUpdate = new Button();
        btnAdd = new Button();
        grpSalePayout = new GroupBox();
        btnMarkPaid = new Button();
        btnMarkSold = new Button();
        cmbPaymentMethod = new ComboBox();
        lblPaymentMethod = new Label();
        lblSearch = new Label();
        txtSearch = new TextBox();
        btnSearch = new Button();
        btnShowAll = new Button();
        lblFilterStatus = new Label();
        cmbFilterStatus = new ComboBox();
        dgvItems = new DataGridView();
        lblSummary = new Label();
        lnkDbPath = new LinkLabel();
        grpItemInfo.SuspendLayout();
        grpActions.SuspendLayout();
        grpSalePayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        SuspendLayout();

        // grpItemInfo
        grpItemInfo.Controls.Add(lblSplitPreview);
        grpItemInfo.Controls.Add(txtRate);
        grpItemInfo.Controls.Add(lblRate);
        grpItemInfo.Controls.Add(txtPrice);
        grpItemInfo.Controls.Add(lblPrice);
        grpItemInfo.Controls.Add(cmbCategory);
        grpItemInfo.Controls.Add(lblCategory);
        grpItemInfo.Controls.Add(txtItemName);
        grpItemInfo.Controls.Add(lblItemName);
        grpItemInfo.Controls.Add(txtPhone);
        grpItemInfo.Controls.Add(lblPhone);
        grpItemInfo.Controls.Add(txtItemCode);
        grpItemInfo.Controls.Add(lblItemCode);
        grpItemInfo.Controls.Add(txtSellerName);
        grpItemInfo.Controls.Add(lblSellerName);
        grpItemInfo.Location = new Point(12, 12);
        grpItemInfo.Name = "grpItemInfo";
        grpItemInfo.Size = new Size(292, 286);
        grpItemInfo.TabIndex = 0;
        grpItemInfo.TabStop = false;
        grpItemInfo.Text = "Consignment Item Information";

        // lblSellerName
        lblSellerName.AutoSize = true;
        lblSellerName.Location = new Point(12, 24);
        lblSellerName.Name = "lblSellerName";
        lblSellerName.Size = new Size(70, 15);
        lblSellerName.TabIndex = 0;
        lblSellerName.Text = "Seller Name";

        // txtSellerName
        txtSellerName.Location = new Point(12, 42);
        txtSellerName.MaxLength = 100;
        txtSellerName.Name = "txtSellerName";
        txtSellerName.Size = new Size(266, 23);
        txtSellerName.TabIndex = 1;

        // lblItemCode
        lblItemCode.AutoSize = true;
        lblItemCode.Location = new Point(12, 74);
        lblItemCode.Name = "lblItemCode";
        lblItemCode.Size = new Size(62, 15);
        lblItemCode.TabIndex = 2;
        lblItemCode.Text = "Item Code";

        // txtItemCode
        txtItemCode.Location = new Point(12, 92);
        txtItemCode.MaxLength = 40;
        txtItemCode.Name = "txtItemCode";
        txtItemCode.Size = new Size(126, 23);
        txtItemCode.TabIndex = 3;

        // lblPhone
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(148, 74);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(92, 15);
        lblPhone.TabIndex = 4;
        lblPhone.Text = "Phone (optional)";

        // txtPhone
        txtPhone.Location = new Point(148, 92);
        txtPhone.MaxLength = 30;
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(130, 23);
        txtPhone.TabIndex = 5;

        // lblItemName
        lblItemName.AutoSize = true;
        lblItemName.Location = new Point(12, 124);
        lblItemName.Name = "lblItemName";
        lblItemName.Size = new Size(66, 15);
        lblItemName.TabIndex = 6;
        lblItemName.Text = "Item Name";

        // txtItemName
        txtItemName.Location = new Point(12, 142);
        txtItemName.MaxLength = 120;
        txtItemName.Name = "txtItemName";
        txtItemName.Size = new Size(266, 23);
        txtItemName.TabIndex = 7;

        // lblCategory
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(12, 174);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(55, 15);
        lblCategory.TabIndex = 8;
        lblCategory.Text = "Category";

        // cmbCategory
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(12, 192);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(112, 23);
        cmbCategory.TabIndex = 9;

        // lblPrice
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(132, 174);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(51, 15);
        lblPrice.TabIndex = 10;
        lblPrice.Text = "Price ($)";

        // txtPrice
        txtPrice.Location = new Point(132, 192);
        txtPrice.MaxLength = 14;
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(74, 23);
        txtPrice.TabIndex = 11;
        txtPrice.TextChanged += PriceOrRate_TextChanged;

        // lblRate
        lblRate.AutoSize = true;
        lblRate.Location = new Point(214, 174);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(51, 15);
        lblRate.TabIndex = 12;
        lblRate.Text = "Rate (%)";

        // txtRate
        txtRate.Location = new Point(214, 192);
        txtRate.MaxLength = 8;
        txtRate.Name = "txtRate";
        txtRate.Size = new Size(64, 23);
        txtRate.TabIndex = 13;
        txtRate.Text = "20";
        txtRate.TextChanged += PriceOrRate_TextChanged;

        // lblSplitPreview
        lblSplitPreview.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblSplitPreview.Location = new Point(12, 230);
        lblSplitPreview.Name = "lblSplitPreview";
        lblSplitPreview.Size = new Size(266, 42);
        lblSplitPreview.TabIndex = 14;
        lblSplitPreview.Text = "Store Commission: $0.00\nSeller Payout: $0.00";

        // grpActions
        grpActions.Controls.Add(btnClear);
        grpActions.Controls.Add(btnDelete);
        grpActions.Controls.Add(btnUpdate);
        grpActions.Controls.Add(btnAdd);
        grpActions.Location = new Point(12, 306);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(292, 114);
        grpActions.TabIndex = 1;
        grpActions.TabStop = false;
        grpActions.Text = "Actions";

        // btnAdd
        btnAdd.Location = new Point(12, 24);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(128, 34);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "Add Item";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += BtnAdd_Click;

        // btnUpdate
        btnUpdate.Enabled = false;
        btnUpdate.Location = new Point(150, 24);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(128, 34);
        btnUpdate.TabIndex = 1;
        btnUpdate.Text = "Update Record";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += BtnUpdate_Click;

        // btnDelete
        btnDelete.Enabled = false;
        btnDelete.Location = new Point(12, 66);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(128, 34);
        btnDelete.TabIndex = 2;
        btnDelete.Text = "Delete Record";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += BtnDelete_Click;

        // btnClear
        btnClear.Location = new Point(150, 66);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(128, 34);
        btnClear.TabIndex = 3;
        btnClear.Text = "Clear Fields";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += BtnClear_Click;

        // grpSalePayout
        grpSalePayout.Controls.Add(btnMarkPaid);
        grpSalePayout.Controls.Add(btnMarkSold);
        grpSalePayout.Controls.Add(cmbPaymentMethod);
        grpSalePayout.Controls.Add(lblPaymentMethod);
        grpSalePayout.Location = new Point(12, 428);
        grpSalePayout.Name = "grpSalePayout";
        grpSalePayout.Size = new Size(292, 118);
        grpSalePayout.TabIndex = 2;
        grpSalePayout.TabStop = false;
        grpSalePayout.Text = "Sale & Payout";

        // lblPaymentMethod
        lblPaymentMethod.AutoSize = true;
        lblPaymentMethod.Location = new Point(12, 24);
        lblPaymentMethod.Name = "lblPaymentMethod";
        lblPaymentMethod.Size = new Size(100, 15);
        lblPaymentMethod.TabIndex = 0;
        lblPaymentMethod.Text = "Payout Method:";

        // cmbPaymentMethod
        cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPaymentMethod.FormattingEnabled = true;
        cmbPaymentMethod.Location = new Point(118, 20);
        cmbPaymentMethod.Name = "cmbPaymentMethod";
        cmbPaymentMethod.Size = new Size(160, 23);
        cmbPaymentMethod.TabIndex = 1;

        // btnMarkSold
        btnMarkSold.Enabled = false;
        btnMarkSold.Location = new Point(12, 60);
        btnMarkSold.Name = "btnMarkSold";
        btnMarkSold.Size = new Size(128, 38);
        btnMarkSold.TabIndex = 2;
        btnMarkSold.Text = "Mark as Sold";
        btnMarkSold.UseVisualStyleBackColor = true;
        btnMarkSold.Click += BtnMarkSold_Click;

        // btnMarkPaid
        btnMarkPaid.Enabled = false;
        btnMarkPaid.Location = new Point(150, 60);
        btnMarkPaid.Name = "btnMarkPaid";
        btnMarkPaid.Size = new Size(128, 38);
        btnMarkPaid.TabIndex = 3;
        btnMarkPaid.Text = "Mark as Paid";
        btnMarkPaid.UseVisualStyleBackColor = true;
        btnMarkPaid.Click += BtnMarkPaid_Click;

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(318, 16);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(184, 15);
        lblSearch.TabIndex = 3;
        lblSearch.Text = "Search by Item Code or Seller";

        // txtSearch
        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Location = new Point(318, 35);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(416, 23);
        txtSearch.TabIndex = 4;
        txtSearch.KeyDown += TxtSearch_KeyDown;

        // btnSearch
        btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSearch.Location = new Point(742, 33);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(88, 27);
        btnSearch.TabIndex = 5;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;

        // btnShowAll
        btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnShowAll.Location = new Point(836, 33);
        btnShowAll.Name = "btnShowAll";
        btnShowAll.Size = new Size(88, 27);
        btnShowAll.TabIndex = 6;
        btnShowAll.Text = "Show All";
        btnShowAll.UseVisualStyleBackColor = true;
        btnShowAll.Click += BtnShowAll_Click;

        // lblFilterStatus
        lblFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFilterStatus.AutoSize = true;
        lblFilterStatus.Location = new Point(936, 16);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(84, 15);
        lblFilterStatus.TabIndex = 7;
        lblFilterStatus.Text = "Filter by Status";

        // cmbFilterStatus
        cmbFilterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbFilterStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterStatus.FormattingEnabled = true;
        cmbFilterStatus.Location = new Point(936, 35);
        cmbFilterStatus.Name = "cmbFilterStatus";
        cmbFilterStatus.Size = new Size(132, 23);
        cmbFilterStatus.TabIndex = 8;
        cmbFilterStatus.SelectedIndexChanged += CmbFilterStatus_SelectedIndexChanged;

        // dgvItems
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AllowUserToDeleteRows = false;
        dgvItems.AllowUserToResizeRows = false;
        dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvItems.BackgroundColor = SystemColors.AppWorkspace;
        dgvItems.BorderStyle = BorderStyle.FixedSingle;
        dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvItems.Location = new Point(318, 70);
        dgvItems.MultiSelect = false;
        dgvItems.Name = "dgvItems";
        dgvItems.ReadOnly = true;
        dgvItems.RowHeadersVisible = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvItems.Size = new Size(750, 444);
        dgvItems.TabIndex = 9;
        dgvItems.CellClick += DgvItems_CellClick;

        // lblSummary
        lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblSummary.Location = new Point(318, 526);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(340, 15);
        lblSummary.TabIndex = 10;
        lblSummary.Text = "Available: 0  |  Total Sales: $0.00  |  Owed to Sellers: $0.00";

        // lnkDbPath
        lnkDbPath.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        lnkDbPath.AutoSize = true;
        lnkDbPath.Location = new Point(980, 526);
        lnkDbPath.Name = "lnkDbPath";
        lnkDbPath.Size = new Size(88, 15);
        lnkDbPath.TabIndex = 11;
        lnkDbPath.TabStop = true;
        lnkDbPath.Text = "Database Path";
        lnkDbPath.LinkClicked += LnkDbPath_LinkClicked;

        // Form1
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1080, 558);
        Controls.Add(lnkDbPath);
        Controls.Add(lblSummary);
        Controls.Add(dgvItems);
        Controls.Add(cmbFilterStatus);
        Controls.Add(lblFilterStatus);
        Controls.Add(btnShowAll);
        Controls.Add(btnSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        Controls.Add(grpSalePayout);
        Controls.Add(grpActions);
        Controls.Add(grpItemInfo);
        MinimumSize = new Size(920, 580);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consignment Store System";
        grpItemInfo.ResumeLayout(false);
        grpItemInfo.PerformLayout();
        grpActions.ResumeLayout(false);
        grpSalePayout.ResumeLayout(false);
        grpSalePayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
