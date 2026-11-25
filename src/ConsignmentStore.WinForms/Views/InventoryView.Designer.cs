namespace ConsignmentStore.WinForms.Views;

partial class InventoryView
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlFilters = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblSellerFilter = null!;
    private ComboBox cmbSellerFilter = null!;
    private Label lblCategoryFilter = null!;
    private ComboBox cmbCategoryFilter = null!;
    private Label lblStatusFilter = null!;
    private ComboBox cmbStatusFilter = null!;
    private Button btnApplyFilters = null!;
    private Button btnClearFilters = null!;
    private Panel pnlActions = null!;
    private Button btnAddItem = null!;
    private Button btnEditItem = null!;
    private Button btnWithdrawItem = null!;
    private Button btnSellItem = null!;
    private Label lblItemSummary = null!;
    private Panel pnlGridHost = null!;
    private Label lblNoItems = null!;
    private DataGridView gridItems = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlFilters = new Panel();
        btnClearFilters = new Button();
        btnApplyFilters = new Button();
        cmbStatusFilter = new ComboBox();
        lblStatusFilter = new Label();
        cmbCategoryFilter = new ComboBox();
        lblCategoryFilter = new Label();
        cmbSellerFilter = new ComboBox();
        lblSellerFilter = new Label();
        txtSearch = new TextBox();
        lblSearch = new Label();
        pnlActions = new Panel();
        lblItemSummary = new Label();
        btnSellItem = new Button();
        btnWithdrawItem = new Button();
        btnEditItem = new Button();
        btnAddItem = new Button();
        pnlGridHost = new Panel();
        lblNoItems = new Label();
        gridItems = new DataGridView();
        pnlFilters.SuspendLayout();
        pnlActions.SuspendLayout();
        pnlGridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridItems).BeginInit();
        SuspendLayout();

        // pnlFilters
        pnlFilters.BackColor = Color.White;
        pnlFilters.BorderStyle = BorderStyle.FixedSingle;
        pnlFilters.Controls.Add(btnClearFilters);
        pnlFilters.Controls.Add(btnApplyFilters);
        pnlFilters.Controls.Add(cmbStatusFilter);
        pnlFilters.Controls.Add(lblStatusFilter);
        pnlFilters.Controls.Add(cmbCategoryFilter);
        pnlFilters.Controls.Add(lblCategoryFilter);
        pnlFilters.Controls.Add(cmbSellerFilter);
        pnlFilters.Controls.Add(lblSellerFilter);
        pnlFilters.Controls.Add(txtSearch);
        pnlFilters.Controls.Add(lblSearch);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Size = new Size(1000, 62);
        pnlFilters.TabIndex = 0;

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 8);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(92, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Code or Name:";

        // txtSearch
        txtSearch.Location = new Point(12, 26);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Item code or name...";
        txtSearch.Size = new Size(195, 23);
        txtSearch.TabIndex = 1;
        txtSearch.KeyDown += TxtSearch_KeyDown;

        // lblSellerFilter
        lblSellerFilter.AutoSize = true;
        lblSellerFilter.Location = new Point(217, 8);
        lblSellerFilter.Name = "lblSellerFilter";
        lblSellerFilter.Size = new Size(38, 15);
        lblSellerFilter.TabIndex = 2;
        lblSellerFilter.Text = "Seller:";

        // cmbSellerFilter
        cmbSellerFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSellerFilter.FormattingEnabled = true;
        cmbSellerFilter.Location = new Point(217, 26);
        cmbSellerFilter.Name = "cmbSellerFilter";
        cmbSellerFilter.Size = new Size(185, 23);
        cmbSellerFilter.TabIndex = 3;
        cmbSellerFilter.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

        // lblCategoryFilter
        lblCategoryFilter.AutoSize = true;
        lblCategoryFilter.Location = new Point(412, 8);
        lblCategoryFilter.Name = "lblCategoryFilter";
        lblCategoryFilter.Size = new Size(58, 15);
        lblCategoryFilter.TabIndex = 4;
        lblCategoryFilter.Text = "Category:";

        // cmbCategoryFilter
        cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategoryFilter.FormattingEnabled = true;
        cmbCategoryFilter.Location = new Point(412, 26);
        cmbCategoryFilter.Name = "cmbCategoryFilter";
        cmbCategoryFilter.Size = new Size(155, 23);
        cmbCategoryFilter.TabIndex = 5;
        cmbCategoryFilter.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

        // lblStatusFilter
        lblStatusFilter.AutoSize = true;
        lblStatusFilter.Location = new Point(577, 8);
        lblStatusFilter.Name = "lblStatusFilter";
        lblStatusFilter.Size = new Size(42, 15);
        lblStatusFilter.TabIndex = 6;
        lblStatusFilter.Text = "Status:";

        // cmbStatusFilter
        cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatusFilter.FormattingEnabled = true;
        cmbStatusFilter.Location = new Point(577, 26);
        cmbStatusFilter.Name = "cmbStatusFilter";
        cmbStatusFilter.Size = new Size(125, 23);
        cmbStatusFilter.TabIndex = 7;
        cmbStatusFilter.SelectedIndexChanged += FilterCombo_SelectedIndexChanged;

        // btnApplyFilters
        btnApplyFilters.Location = new Point(714, 24);
        btnApplyFilters.Name = "btnApplyFilters";
        btnApplyFilters.Size = new Size(76, 27);
        btnApplyFilters.TabIndex = 8;
        btnApplyFilters.Text = "Search";
        btnApplyFilters.UseVisualStyleBackColor = true;
        btnApplyFilters.Click += BtnApplyFilters_Click;

        // btnClearFilters
        btnClearFilters.Location = new Point(796, 24);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Size = new Size(68, 27);
        btnClearFilters.TabIndex = 9;
        btnClearFilters.Text = "Clear";
        btnClearFilters.UseVisualStyleBackColor = true;
        btnClearFilters.Click += BtnClearFilters_Click;

        // pnlActions
        pnlActions.Dock = DockStyle.Top;
        pnlActions.Location = new Point(0, 62);
        pnlActions.Name = "pnlActions";
        pnlActions.Padding = new Padding(0, 8, 0, 8);
        pnlActions.Size = new Size(1000, 46);
        pnlActions.TabIndex = 1;

        // btnAddItem
        btnAddItem.Location = new Point(0, 9);
        btnAddItem.Name = "btnAddItem";
        btnAddItem.Size = new Size(106, 28);
        btnAddItem.TabIndex = 0;
        btnAddItem.Text = "Add Item...";
        btnAddItem.UseVisualStyleBackColor = true;
        btnAddItem.Click += BtnAddItem_Click;

        // btnEditItem
        btnEditItem.Location = new Point(112, 9);
        btnEditItem.Name = "btnEditItem";
        btnEditItem.Size = new Size(106, 28);
        btnEditItem.TabIndex = 1;
        btnEditItem.Text = "Edit Item...";
        btnEditItem.UseVisualStyleBackColor = true;
        btnEditItem.Click += BtnEditItem_Click;

        // btnWithdrawItem
        btnWithdrawItem.Location = new Point(224, 9);
        btnWithdrawItem.Name = "btnWithdrawItem";
        btnWithdrawItem.Size = new Size(116, 28);
        btnWithdrawItem.TabIndex = 2;
        btnWithdrawItem.Text = "Withdraw Item";
        btnWithdrawItem.UseVisualStyleBackColor = true;
        btnWithdrawItem.Click += BtnWithdrawItem_Click;

        // btnSellItem
        btnSellItem.Location = new Point(346, 9);
        btnSellItem.Name = "btnSellItem";
        btnSellItem.Size = new Size(116, 28);
        btnSellItem.TabIndex = 3;
        btnSellItem.Text = "Sell Item...";
        btnSellItem.UseVisualStyleBackColor = true;
        btnSellItem.Click += BtnSellItem_Click;

        // lblItemSummary
        lblItemSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblItemSummary.AutoSize = true;
        lblItemSummary.ForeColor = SystemColors.GrayText;
        lblItemSummary.Location = new Point(740, 16);
        lblItemSummary.Name = "lblItemSummary";
        lblItemSummary.Size = new Size(245, 15);
        lblItemSummary.TabIndex = 4;
        lblItemSummary.Text = "0 items shown";
        lblItemSummary.TextAlign = ContentAlignment.MiddleRight;

        // pnlGridHost
        pnlGridHost.Controls.Add(lblNoItems);
        pnlGridHost.Controls.Add(gridItems);
        pnlGridHost.Dock = DockStyle.Fill;
        pnlGridHost.Location = new Point(0, 108);
        pnlGridHost.Name = "pnlGridHost";
        pnlGridHost.Size = new Size(1000, 522);
        pnlGridHost.TabIndex = 2;

        // gridItems
        gridItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridItems.Dock = DockStyle.Fill;
        gridItems.Location = new Point(0, 0);
        gridItems.Name = "gridItems";
        gridItems.Size = new Size(1000, 522);
        gridItems.TabIndex = 0;
        gridItems.SelectionChanged += GridItems_SelectionChanged;
        gridItems.CellDoubleClick += GridItems_CellDoubleClick;

        // lblNoItems
        lblNoItems.BackColor = Color.White;
        lblNoItems.Dock = DockStyle.Fill;
        lblNoItems.ForeColor = SystemColors.GrayText;
        lblNoItems.Location = new Point(0, 0);
        lblNoItems.Name = "lblNoItems";
        lblNoItems.Size = new Size(1000, 522);
        lblNoItems.TabIndex = 1;
        lblNoItems.Text = "No inventory items match the current filters.";
        lblNoItems.TextAlign = ContentAlignment.MiddleCenter;
        lblNoItems.Visible = false;

        // InventoryView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(pnlGridHost);
        Controls.Add(pnlActions);
        Controls.Add(pnlFilters);
        Name = "InventoryView";
        Size = new Size(1000, 630);
        pnlFilters.ResumeLayout(false);
        pnlFilters.PerformLayout();
        pnlActions.ResumeLayout(false);
        pnlActions.PerformLayout();
        pnlGridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridItems).EndInit();
        ResumeLayout(false);
    }
}
