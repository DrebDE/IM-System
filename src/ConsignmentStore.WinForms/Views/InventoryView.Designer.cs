namespace ConsignmentStore.WinForms.Views;

partial class InventoryView
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlLeft;
    private GroupBox grpItemInfo;
    private Label lblItemCode;
    private TextBox txtItemCode;
    private Label lblSeller;
    private ComboBox cmbSeller;
    private TextBox txtSellerFixed;
    private Label lblItemName;
    private TextBox txtItemName;
    private Label lblCategory;
    private ComboBox cmbCategory;
    private Label lblCondition;
    private ComboBox cmbCondition;
    private Label lblAskingPrice;
    private TextBox txtAskingPrice;
    private Label lblCommission;
    private TextBox txtCommission;
    private Label lblItemStatusNote;
    private GroupBox grpActions;
    private Button btnAddItem;
    private Button btnUpdateItem;
    private Button btnWithdrawItem;
    private Button btnClearFields;
    private GroupBox grpSaleAction;
    private Button btnSellItem;
    private Label lblItemSummary;
    private Panel pnlRight;
    private Panel pnlSearch;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnShowAll;
    private Label lblFilterSeller;
    private ComboBox cmbSellerFilter;
    private Label lblFilterCategory;
    private ComboBox cmbCategoryFilter;
    private Label lblFilterStatus;
    private ComboBox cmbStatusFilter;
    private Panel pnlGridHost;
    private Label lblNoItems;
    private DataGridView gridItems;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlLeft = new Panel();
        grpSaleAction = new GroupBox();
        lblItemSummary = new Label();
        btnSellItem = new Button();
        grpActions = new GroupBox();
        btnClearFields = new Button();
        btnWithdrawItem = new Button();
        btnUpdateItem = new Button();
        btnAddItem = new Button();
        grpItemInfo = new GroupBox();
        lblItemStatusNote = new Label();
        txtCommission = new TextBox();
        lblCommission = new Label();
        txtAskingPrice = new TextBox();
        lblAskingPrice = new Label();
        cmbCondition = new ComboBox();
        lblCondition = new Label();
        cmbCategory = new ComboBox();
        lblCategory = new Label();
        txtItemName = new TextBox();
        lblItemName = new Label();
        txtSellerFixed = new TextBox();
        cmbSeller = new ComboBox();
        lblSeller = new Label();
        txtItemCode = new TextBox();
        lblItemCode = new Label();
        pnlRight = new Panel();
        pnlGridHost = new Panel();
        lblNoItems = new Label();
        gridItems = new DataGridView();
        pnlSearch = new Panel();
        cmbStatusFilter = new ComboBox();
        lblFilterStatus = new Label();
        cmbCategoryFilter = new ComboBox();
        lblFilterCategory = new Label();
        cmbSellerFilter = new ComboBox();
        lblFilterSeller = new Label();
        btnShowAll = new Button();
        btnSearch = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        pnlLeft.SuspendLayout();
        grpSaleAction.SuspendLayout();
        grpActions.SuspendLayout();
        grpItemInfo.SuspendLayout();
        pnlRight.SuspendLayout();
        pnlGridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridItems).BeginInit();
        pnlSearch.SuspendLayout();
        SuspendLayout();

        // pnlLeft
        pnlLeft.Controls.Add(grpSaleAction);
        pnlLeft.Controls.Add(grpActions);
        pnlLeft.Controls.Add(grpItemInfo);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(0, 0);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(0, 0, 10, 0);
        pnlLeft.Size = new Size(315, 620);
        pnlLeft.TabIndex = 0;

        // grpItemInfo
        grpItemInfo.Controls.Add(lblItemStatusNote);
        grpItemInfo.Controls.Add(txtCommission);
        grpItemInfo.Controls.Add(lblCommission);
        grpItemInfo.Controls.Add(txtAskingPrice);
        grpItemInfo.Controls.Add(lblAskingPrice);
        grpItemInfo.Controls.Add(cmbCondition);
        grpItemInfo.Controls.Add(lblCondition);
        grpItemInfo.Controls.Add(cmbCategory);
        grpItemInfo.Controls.Add(lblCategory);
        grpItemInfo.Controls.Add(txtItemName);
        grpItemInfo.Controls.Add(lblItemName);
        grpItemInfo.Controls.Add(txtSellerFixed);
        grpItemInfo.Controls.Add(cmbSeller);
        grpItemInfo.Controls.Add(lblSeller);
        grpItemInfo.Controls.Add(txtItemCode);
        grpItemInfo.Controls.Add(lblItemCode);
        grpItemInfo.Location = new Point(0, 4);
        grpItemInfo.Name = "grpItemInfo";
        grpItemInfo.Size = new Size(304, 336);
        grpItemInfo.TabIndex = 0;
        grpItemInfo.TabStop = false;
        grpItemInfo.Text = "Item Information";

        // lblItemCode
        lblItemCode.AutoSize = true;
        lblItemCode.Location = new Point(12, 22);
        lblItemCode.Name = "lblItemCode";
        lblItemCode.Size = new Size(68, 15);
        lblItemCode.TabIndex = 0;
        lblItemCode.Text = "Item Code:*";

        // txtItemCode
        txtItemCode.Location = new Point(12, 40);
        txtItemCode.MaxLength = 40;
        txtItemCode.Name = "txtItemCode";
        txtItemCode.Size = new Size(278, 23);
        txtItemCode.TabIndex = 1;

        // lblSeller
        lblSeller.AutoSize = true;
        lblSeller.Location = new Point(12, 70);
        lblSeller.Name = "lblSeller";
        lblSeller.Size = new Size(44, 15);
        lblSeller.TabIndex = 2;
        lblSeller.Text = "Seller:*";

        // cmbSeller
        cmbSeller.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSeller.FormattingEnabled = true;
        cmbSeller.Location = new Point(12, 88);
        cmbSeller.Name = "cmbSeller";
        cmbSeller.Size = new Size(278, 23);
        cmbSeller.TabIndex = 3;
        cmbSeller.SelectedIndexChanged += CmbSeller_SelectedIndexChanged;

        // txtSellerFixed
        txtSellerFixed.Location = new Point(12, 88);
        txtSellerFixed.Name = "txtSellerFixed";
        txtSellerFixed.ReadOnly = true;
        txtSellerFixed.Size = new Size(278, 23);
        txtSellerFixed.TabIndex = 4;
        txtSellerFixed.Visible = false;

        // lblItemName
        lblItemName.AutoSize = true;
        lblItemName.Location = new Point(12, 118);
        lblItemName.Name = "lblItemName";
        lblItemName.Size = new Size(71, 15);
        lblItemName.TabIndex = 5;
        lblItemName.Text = "Item Name:*";

        // txtItemName
        txtItemName.Location = new Point(12, 136);
        txtItemName.MaxLength = 120;
        txtItemName.Name = "txtItemName";
        txtItemName.Size = new Size(278, 23);
        txtItemName.TabIndex = 6;

        // lblCategory
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(12, 168);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(63, 15);
        lblCategory.TabIndex = 7;
        lblCategory.Text = "Category:*";

        // cmbCategory
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(12, 186);
        cmbCategory.MaxLength = 60;
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(134, 23);
        cmbCategory.TabIndex = 8;

        // lblCondition
        lblCondition.AutoSize = true;
        lblCondition.Location = new Point(156, 168);
        lblCondition.Name = "lblCondition";
        lblCondition.Size = new Size(67, 15);
        lblCondition.TabIndex = 9;
        lblCondition.Text = "Condition:*";

        // cmbCondition
        cmbCondition.FormattingEnabled = true;
        cmbCondition.Location = new Point(156, 186);
        cmbCondition.MaxLength = 40;
        cmbCondition.Name = "cmbCondition";
        cmbCondition.Size = new Size(134, 23);
        cmbCondition.TabIndex = 10;

        // lblAskingPrice
        lblAskingPrice.AutoSize = true;
        lblAskingPrice.Location = new Point(12, 218);
        lblAskingPrice.Name = "lblAskingPrice";
        lblAskingPrice.Size = new Size(96, 15);
        lblAskingPrice.TabIndex = 11;
        lblAskingPrice.Text = "Asking Price ($):*";

        // txtAskingPrice
        txtAskingPrice.Location = new Point(12, 236);
        txtAskingPrice.MaxLength = 16;
        txtAskingPrice.Name = "txtAskingPrice";
        txtAskingPrice.Size = new Size(134, 23);
        txtAskingPrice.TabIndex = 12;

        // lblCommission
        lblCommission.AutoSize = true;
        lblCommission.Location = new Point(156, 218);
        lblCommission.Name = "lblCommission";
        lblCommission.Size = new Size(97, 15);
        lblCommission.TabIndex = 13;
        lblCommission.Text = "Commission (%):*";

        // txtCommission
        txtCommission.Location = new Point(156, 236);
        txtCommission.MaxLength = 10;
        txtCommission.Name = "txtCommission";
        txtCommission.Size = new Size(134, 23);
        txtCommission.TabIndex = 14;

        // lblItemStatusNote
        lblItemStatusNote.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblItemStatusNote.Location = new Point(12, 272);
        lblItemStatusNote.Name = "lblItemStatusNote";
        lblItemStatusNote.Size = new Size(278, 52);
        lblItemStatusNote.TabIndex = 15;
        lblItemStatusNote.Text = "Mode: New Listing (Available)";

        // grpActions
        grpActions.Controls.Add(btnClearFields);
        grpActions.Controls.Add(btnWithdrawItem);
        grpActions.Controls.Add(btnUpdateItem);
        grpActions.Controls.Add(btnAddItem);
        grpActions.Location = new Point(0, 348);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(304, 114);
        grpActions.TabIndex = 1;
        grpActions.TabStop = false;
        grpActions.Text = "Actions";

        // btnAddItem
        btnAddItem.Location = new Point(12, 24);
        btnAddItem.Name = "btnAddItem";
        btnAddItem.Size = new Size(134, 34);
        btnAddItem.TabIndex = 0;
        btnAddItem.Text = "Add Item";
        btnAddItem.UseVisualStyleBackColor = true;
        btnAddItem.Click += BtnAddItem_Click;

        // btnUpdateItem
        btnUpdateItem.Enabled = false;
        btnUpdateItem.Location = new Point(156, 24);
        btnUpdateItem.Name = "btnUpdateItem";
        btnUpdateItem.Size = new Size(134, 34);
        btnUpdateItem.TabIndex = 1;
        btnUpdateItem.Text = "Update Item";
        btnUpdateItem.UseVisualStyleBackColor = true;
        btnUpdateItem.Click += BtnUpdateItem_Click;

        // btnWithdrawItem
        btnWithdrawItem.Enabled = false;
        btnWithdrawItem.Location = new Point(12, 66);
        btnWithdrawItem.Name = "btnWithdrawItem";
        btnWithdrawItem.Size = new Size(134, 34);
        btnWithdrawItem.TabIndex = 2;
        btnWithdrawItem.Text = "Withdraw Item";
        btnWithdrawItem.UseVisualStyleBackColor = true;
        btnWithdrawItem.Click += BtnWithdrawItem_Click;

        // btnClearFields
        btnClearFields.Location = new Point(156, 66);
        btnClearFields.Name = "btnClearFields";
        btnClearFields.Size = new Size(134, 34);
        btnClearFields.TabIndex = 3;
        btnClearFields.Text = "Clear Fields";
        btnClearFields.UseVisualStyleBackColor = true;
        btnClearFields.Click += BtnClearFields_Click;

        // grpSaleAction
        grpSaleAction.Controls.Add(lblItemSummary);
        grpSaleAction.Controls.Add(btnSellItem);
        grpSaleAction.Location = new Point(0, 470);
        grpSaleAction.Name = "grpSaleAction";
        grpSaleAction.Size = new Size(304, 96);
        grpSaleAction.TabIndex = 2;
        grpSaleAction.TabStop = false;
        grpSaleAction.Text = "Sale Action";

        // btnSellItem
        btnSellItem.Enabled = false;
        btnSellItem.Location = new Point(12, 24);
        btnSellItem.Name = "btnSellItem";
        btnSellItem.Size = new Size(278, 34);
        btnSellItem.TabIndex = 0;
        btnSellItem.Text = "Sell Selected Item";
        btnSellItem.UseVisualStyleBackColor = true;
        btnSellItem.Click += BtnSellItem_Click;

        // lblItemSummary
        lblItemSummary.AutoSize = true;
        lblItemSummary.ForeColor = SystemColors.GrayText;
        lblItemSummary.Location = new Point(12, 68);
        lblItemSummary.Name = "lblItemSummary";
        lblItemSummary.Size = new Size(110, 15);
        lblItemSummary.TabIndex = 1;
        lblItemSummary.Text = "0 item(s) shown";

        // pnlRight
        pnlRight.Controls.Add(pnlGridHost);
        pnlRight.Controls.Add(pnlSearch);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(315, 0);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(805, 620);
        pnlRight.TabIndex = 1;

        // pnlSearch
        pnlSearch.Controls.Add(cmbStatusFilter);
        pnlSearch.Controls.Add(lblFilterStatus);
        pnlSearch.Controls.Add(cmbCategoryFilter);
        pnlSearch.Controls.Add(lblFilterCategory);
        pnlSearch.Controls.Add(cmbSellerFilter);
        pnlSearch.Controls.Add(lblFilterSeller);
        pnlSearch.Controls.Add(btnShowAll);
        pnlSearch.Controls.Add(btnSearch);
        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Controls.Add(lblSearch);
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Location = new Point(0, 0);
        pnlSearch.Name = "pnlSearch";
        pnlSearch.Size = new Size(805, 58);
        pnlSearch.TabIndex = 0;

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(2, 4);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(138, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search by Code or Name";

        // txtSearch
        txtSearch.Location = new Point(2, 23);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(190, 23);
        txtSearch.TabIndex = 1;
        txtSearch.KeyDown += TxtSearch_KeyDown;

        // btnSearch
        btnSearch.Location = new Point(198, 21);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(74, 27);
        btnSearch.TabIndex = 2;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;

        // btnShowAll
        btnShowAll.Location = new Point(278, 21);
        btnShowAll.Name = "btnShowAll";
        btnShowAll.Size = new Size(74, 27);
        btnShowAll.TabIndex = 3;
        btnShowAll.Text = "Show All";
        btnShowAll.UseVisualStyleBackColor = true;
        btnShowAll.Click += BtnShowAll_Click;

        // lblFilterSeller
        lblFilterSeller.AutoSize = true;
        lblFilterSeller.Location = new Point(362, 4);
        lblFilterSeller.Name = "lblFilterSeller";
        lblFilterSeller.Size = new Size(82, 15);
        lblFilterSeller.TabIndex = 4;
        lblFilterSeller.Text = "Filter by Seller";

        // cmbSellerFilter
        cmbSellerFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSellerFilter.FormattingEnabled = true;
        cmbSellerFilter.Location = new Point(362, 23);
        cmbSellerFilter.Name = "cmbSellerFilter";
        cmbSellerFilter.Size = new Size(148, 23);
        cmbSellerFilter.TabIndex = 5;
        cmbSellerFilter.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

        // lblFilterCategory
        lblFilterCategory.AutoSize = true;
        lblFilterCategory.Location = new Point(518, 4);
        lblFilterCategory.Name = "lblFilterCategory";
        lblFilterCategory.Size = new Size(100, 15);
        lblFilterCategory.TabIndex = 6;
        lblFilterCategory.Text = "Filter by Category";

        // cmbCategoryFilter
        cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoryFilter.FormattingEnabled = true;
        cmbCategoryFilter.Location = new Point(518, 23);
        cmbCategoryFilter.Name = "cmbCategoryFilter";
        cmbCategoryFilter.Size = new Size(138, 23);
        cmbCategoryFilter.TabIndex = 7;
        cmbCategoryFilter.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

        // lblFilterStatus
        lblFilterStatus.AutoSize = true;
        lblFilterStatus.Location = new Point(664, 4);
        lblFilterStatus.Name = "lblFilterStatus";
        lblFilterStatus.Size = new Size(84, 15);
        lblFilterStatus.TabIndex = 8;
        lblFilterStatus.Text = "Filter by Status";

        // cmbStatusFilter
        cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatusFilter.FormattingEnabled = true;
        cmbStatusFilter.Location = new Point(664, 23);
        cmbStatusFilter.Name = "cmbStatusFilter";
        cmbStatusFilter.Size = new Size(125, 23);
        cmbStatusFilter.TabIndex = 9;
        cmbStatusFilter.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

        // pnlGridHost
        pnlGridHost.Controls.Add(lblNoItems);
        pnlGridHost.Controls.Add(gridItems);
        pnlGridHost.Dock = DockStyle.Fill;
        pnlGridHost.Location = new Point(0, 58);
        pnlGridHost.Name = "pnlGridHost";
        pnlGridHost.Size = new Size(805, 562);
        pnlGridHost.TabIndex = 1;

        // gridItems
        gridItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridItems.Dock = DockStyle.Fill;
        gridItems.Location = new Point(0, 0);
        gridItems.Name = "gridItems";
        gridItems.Size = new Size(805, 562);
        gridItems.TabIndex = 0;
        gridItems.CellClick += GridItems_CellClick;

        // lblNoItems
        lblNoItems.BackColor = SystemColors.Window;
        lblNoItems.Dock = DockStyle.Fill;
        lblNoItems.ForeColor = SystemColors.GrayText;
        lblNoItems.Location = new Point(0, 0);
        lblNoItems.Name = "lblNoItems";
        lblNoItems.Size = new Size(805, 562);
        lblNoItems.TabIndex = 1;
        lblNoItems.Text = "No inventory items match the current filters.";
        lblNoItems.TextAlign = ContentAlignment.MiddleCenter;
        lblNoItems.Visible = false;

        // InventoryView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Name = "InventoryView";
        Size = new Size(1120, 620);
        pnlLeft.ResumeLayout(false);
        grpSaleAction.ResumeLayout(false);
        grpSaleAction.PerformLayout();
        grpActions.ResumeLayout(false);
        grpItemInfo.ResumeLayout(false);
        grpItemInfo.PerformLayout();
        pnlRight.ResumeLayout(false);
        pnlGridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridItems).EndInit();
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        ResumeLayout(false);
    }
}
