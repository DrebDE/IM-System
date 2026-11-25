namespace ConsignmentStore.WinForms.Views;

partial class SellersView
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlToolbar = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private CheckBox chkIncludeInactive = null!;
    private Button btnSearch = null!;
    private Button btnClear = null!;
    private Button btnAddSeller = null!;
    private Button btnEditSeller = null!;
    private Button btnToggleActive = null!;
    private SplitContainer splitSellers = null!;
    private Label lblNoSellers = null!;
    private DataGridView gridSellers = null!;
    private Panel pnlSellerHeader = null!;
    private Label lblSelectedSellerName = null!;
    private Label lblSelectedSellerMeta = null!;
    private Label lblSelectedBalance = null!;
    private TabControl tabSellerDetails = null!;
    private TabPage tabInventory = null!;
    private Label lblNoSellerItems = null!;
    private DataGridView gridSellerInventory = null!;
    private TabPage tabSales = null!;
    private Label lblNoSellerSales = null!;
    private DataGridView gridSellerSales = null!;
    private TabPage tabPayouts = null!;
    private Label lblNoSellerPayouts = null!;
    private DataGridView gridSellerPayouts = null!;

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
        pnlToolbar = new Panel();
        btnToggleActive = new Button();
        btnEditSeller = new Button();
        btnAddSeller = new Button();
        btnClear = new Button();
        btnSearch = new Button();
        chkIncludeInactive = new CheckBox();
        txtSearch = new TextBox();
        lblSearch = new Label();
        splitSellers = new SplitContainer();
        lblNoSellers = new Label();
        gridSellers = new DataGridView();
        tabSellerDetails = new TabControl();
        tabInventory = new TabPage();
        lblNoSellerItems = new Label();
        gridSellerInventory = new DataGridView();
        tabSales = new TabPage();
        lblNoSellerSales = new Label();
        gridSellerSales = new DataGridView();
        tabPayouts = new TabPage();
        lblNoSellerPayouts = new Label();
        gridSellerPayouts = new DataGridView();
        pnlSellerHeader = new Panel();
        lblSelectedBalance = new Label();
        lblSelectedSellerMeta = new Label();
        lblSelectedSellerName = new Label();
        pnlToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitSellers).BeginInit();
        splitSellers.Panel1.SuspendLayout();
        splitSellers.Panel2.SuspendLayout();
        splitSellers.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellers).BeginInit();
        tabSellerDetails.SuspendLayout();
        tabInventory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellerInventory).BeginInit();
        tabSales.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellerSales).BeginInit();
        tabPayouts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellerPayouts).BeginInit();
        pnlSellerHeader.SuspendLayout();
        SuspendLayout();

        // pnlToolbar
        pnlToolbar.BackColor = Color.White;
        pnlToolbar.BorderStyle = BorderStyle.FixedSingle;
        pnlToolbar.Controls.Add(btnToggleActive);
        pnlToolbar.Controls.Add(btnEditSeller);
        pnlToolbar.Controls.Add(btnAddSeller);
        pnlToolbar.Controls.Add(btnClear);
        pnlToolbar.Controls.Add(btnSearch);
        pnlToolbar.Controls.Add(chkIncludeInactive);
        pnlToolbar.Controls.Add(txtSearch);
        pnlToolbar.Controls.Add(lblSearch);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1000, 54);
        pnlToolbar.TabIndex = 0;

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 19);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(45, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search:";

        // txtSearch
        txtSearch.Location = new Point(62, 15);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Name or phone number...";
        txtSearch.Size = new Size(220, 23);
        txtSearch.TabIndex = 1;
        txtSearch.KeyDown += TxtSearch_KeyDown;

        // chkIncludeInactive
        chkIncludeInactive.AutoSize = true;
        chkIncludeInactive.Checked = true;
        chkIncludeInactive.CheckState = CheckState.Checked;
        chkIncludeInactive.Location = new Point(292, 18);
        chkIncludeInactive.Name = "chkIncludeInactive";
        chkIncludeInactive.Size = new Size(110, 19);
        chkIncludeInactive.TabIndex = 2;
        chkIncludeInactive.Text = "Include inactive";
        chkIncludeInactive.UseVisualStyleBackColor = true;
        chkIncludeInactive.CheckedChanged += ChkIncludeInactive_CheckedChanged;

        // btnSearch
        btnSearch.Location = new Point(410, 12);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(76, 28);
        btnSearch.TabIndex = 3;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;

        // btnClear
        btnClear.Location = new Point(492, 12);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(64, 28);
        btnClear.TabIndex = 4;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += BtnClear_Click;

        // btnAddSeller
        btnAddSeller.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAddSeller.Location = new Point(658, 12);
        btnAddSeller.Name = "btnAddSeller";
        btnAddSeller.Size = new Size(100, 28);
        btnAddSeller.TabIndex = 5;
        btnAddSeller.Text = "Add Seller...";
        btnAddSeller.UseVisualStyleBackColor = true;
        btnAddSeller.Click += BtnAddSeller_Click;

        // btnEditSeller
        btnEditSeller.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnEditSeller.Location = new Point(764, 12);
        btnEditSeller.Name = "btnEditSeller";
        btnEditSeller.Size = new Size(100, 28);
        btnEditSeller.TabIndex = 6;
        btnEditSeller.Text = "Edit Seller...";
        btnEditSeller.UseVisualStyleBackColor = true;
        btnEditSeller.Click += BtnEditSeller_Click;

        // btnToggleActive
        btnToggleActive.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnToggleActive.Location = new Point(870, 12);
        btnToggleActive.Name = "btnToggleActive";
        btnToggleActive.Size = new Size(116, 28);
        btnToggleActive.TabIndex = 7;
        btnToggleActive.Text = "Deactivate";
        btnToggleActive.UseVisualStyleBackColor = true;
        btnToggleActive.Click += BtnToggleActive_Click;

        // splitSellers
        splitSellers.Dock = DockStyle.Fill;
        splitSellers.Location = new Point(0, 54);
        splitSellers.Name = "splitSellers";
        splitSellers.Orientation = Orientation.Horizontal;
        splitSellers.Panel1MinSize = 140;
        splitSellers.Panel2MinSize = 180;
        splitSellers.Size = new Size(1000, 576);
        splitSellers.SplitterDistance = 250;
        splitSellers.SplitterWidth = 6;
        splitSellers.TabIndex = 1;

        // splitSellers.Panel1
        splitSellers.Panel1.Controls.Add(lblNoSellers);
        splitSellers.Panel1.Controls.Add(gridSellers);
        splitSellers.Panel1.Padding = new Padding(0, 8, 0, 0);

        // gridSellers
        gridSellers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellers.Dock = DockStyle.Fill;
        gridSellers.Location = new Point(0, 8);
        gridSellers.Name = "gridSellers";
        gridSellers.Size = new Size(1000, 242);
        gridSellers.TabIndex = 0;
        gridSellers.SelectionChanged += GridSellers_SelectionChanged;
        gridSellers.CellDoubleClick += GridSellers_CellDoubleClick;

        // lblNoSellers
        lblNoSellers.BackColor = Color.White;
        lblNoSellers.Dock = DockStyle.Fill;
        lblNoSellers.ForeColor = SystemColors.GrayText;
        lblNoSellers.Location = new Point(0, 8);
        lblNoSellers.Name = "lblNoSellers";
        lblNoSellers.Size = new Size(1000, 242);
        lblNoSellers.TabIndex = 1;
        lblNoSellers.Text = "No sellers match the current search. Click 'Add Seller...' to register a consignor.";
        lblNoSellers.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellers.Visible = false;

        // splitSellers.Panel2
        splitSellers.Panel2.Controls.Add(tabSellerDetails);
        splitSellers.Panel2.Controls.Add(pnlSellerHeader);

        // pnlSellerHeader
        pnlSellerHeader.BackColor = Color.White;
        pnlSellerHeader.BorderStyle = BorderStyle.FixedSingle;
        pnlSellerHeader.Controls.Add(lblSelectedBalance);
        pnlSellerHeader.Controls.Add(lblSelectedSellerMeta);
        pnlSellerHeader.Controls.Add(lblSelectedSellerName);
        pnlSellerHeader.Dock = DockStyle.Top;
        pnlSellerHeader.Location = new Point(0, 0);
        pnlSellerHeader.Name = "pnlSellerHeader";
        pnlSellerHeader.Size = new Size(1000, 56);
        pnlSellerHeader.TabIndex = 0;

        // lblSelectedSellerName
        lblSelectedSellerName.AutoSize = true;
        lblSelectedSellerName.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        lblSelectedSellerName.Location = new Point(12, 8);
        lblSelectedSellerName.Name = "lblSelectedSellerName";
        lblSelectedSellerName.Size = new Size(165, 20);
        lblSelectedSellerName.TabIndex = 0;
        lblSelectedSellerName.Text = "Select a seller above";

        // lblSelectedSellerMeta
        lblSelectedSellerMeta.AutoSize = true;
        lblSelectedSellerMeta.ForeColor = SystemColors.GrayText;
        lblSelectedSellerMeta.Location = new Point(13, 31);
        lblSelectedSellerMeta.Name = "lblSelectedSellerMeta";
        lblSelectedSellerMeta.Size = new Size(275, 15);
        lblSelectedSellerMeta.TabIndex = 1;
        lblSelectedSellerMeta.Text = "View seller inventory, sales, balance, and payouts.";

        // lblSelectedBalance
        lblSelectedBalance.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSelectedBalance.AutoSize = true;
        lblSelectedBalance.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblSelectedBalance.ForeColor = Color.FromArgb(180, 83, 9);
        lblSelectedBalance.Location = new Point(775, 16);
        lblSelectedBalance.Name = "lblSelectedBalance";
        lblSelectedBalance.Size = new Size(205, 21);
        lblSelectedBalance.TabIndex = 2;
        lblSelectedBalance.Text = "Unpaid Balance: $0.00";
        lblSelectedBalance.TextAlign = ContentAlignment.MiddleRight;

        // tabSellerDetails
        tabSellerDetails.Controls.Add(tabInventory);
        tabSellerDetails.Controls.Add(tabSales);
        tabSellerDetails.Controls.Add(tabPayouts);
        tabSellerDetails.Dock = DockStyle.Fill;
        tabSellerDetails.Location = new Point(0, 56);
        tabSellerDetails.Name = "tabSellerDetails";
        tabSellerDetails.SelectedIndex = 0;
        tabSellerDetails.Size = new Size(1000, 264);
        tabSellerDetails.TabIndex = 1;

        // tabInventory
        tabInventory.Controls.Add(lblNoSellerItems);
        tabInventory.Controls.Add(gridSellerInventory);
        tabInventory.Location = new Point(4, 24);
        tabInventory.Name = "tabInventory";
        tabInventory.Padding = new Padding(4);
        tabInventory.Size = new Size(992, 236);
        tabInventory.TabIndex = 0;
        tabInventory.Text = "Inventory (0)";
        tabInventory.UseVisualStyleBackColor = true;

        // gridSellerInventory
        gridSellerInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellerInventory.Dock = DockStyle.Fill;
        gridSellerInventory.Location = new Point(4, 4);
        gridSellerInventory.Name = "gridSellerInventory";
        gridSellerInventory.Size = new Size(984, 228);
        gridSellerInventory.TabIndex = 0;

        // lblNoSellerItems
        lblNoSellerItems.BackColor = Color.White;
        lblNoSellerItems.Dock = DockStyle.Fill;
        lblNoSellerItems.ForeColor = SystemColors.GrayText;
        lblNoSellerItems.Location = new Point(4, 4);
        lblNoSellerItems.Name = "lblNoSellerItems";
        lblNoSellerItems.Size = new Size(984, 228);
        lblNoSellerItems.TabIndex = 1;
        lblNoSellerItems.Text = "This seller has no inventory items yet.";
        lblNoSellerItems.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellerItems.Visible = false;

        // tabSales
        tabSales.Controls.Add(lblNoSellerSales);
        tabSales.Controls.Add(gridSellerSales);
        tabSales.Location = new Point(4, 24);
        tabSales.Name = "tabSales";
        tabSales.Padding = new Padding(4);
        tabSales.Size = new Size(992, 236);
        tabSales.TabIndex = 1;
        tabSales.Text = "Sales (0)";
        tabSales.UseVisualStyleBackColor = true;

        // gridSellerSales
        gridSellerSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellerSales.Dock = DockStyle.Fill;
        gridSellerSales.Location = new Point(4, 4);
        gridSellerSales.Name = "gridSellerSales";
        gridSellerSales.Size = new Size(984, 228);
        gridSellerSales.TabIndex = 0;

        // lblNoSellerSales
        lblNoSellerSales.BackColor = Color.White;
        lblNoSellerSales.Dock = DockStyle.Fill;
        lblNoSellerSales.ForeColor = SystemColors.GrayText;
        lblNoSellerSales.Location = new Point(4, 4);
        lblNoSellerSales.Name = "lblNoSellerSales";
        lblNoSellerSales.Size = new Size(984, 228);
        lblNoSellerSales.TabIndex = 1;
        lblNoSellerSales.Text = "This seller has no recorded sales yet.";
        lblNoSellerSales.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellerSales.Visible = false;

        // tabPayouts
        tabPayouts.Controls.Add(lblNoSellerPayouts);
        tabPayouts.Controls.Add(gridSellerPayouts);
        tabPayouts.Location = new Point(4, 24);
        tabPayouts.Name = "tabPayouts";
        tabPayouts.Padding = new Padding(4);
        tabPayouts.Size = new Size(992, 236);
        tabPayouts.TabIndex = 2;
        tabPayouts.Text = "Payout History (0)";
        tabPayouts.UseVisualStyleBackColor = true;

        // gridSellerPayouts
        gridSellerPayouts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellerPayouts.Dock = DockStyle.Fill;
        gridSellerPayouts.Location = new Point(4, 4);
        gridSellerPayouts.Name = "gridSellerPayouts";
        gridSellerPayouts.Size = new Size(984, 228);
        gridSellerPayouts.TabIndex = 0;

        // lblNoSellerPayouts
        lblNoSellerPayouts.BackColor = Color.White;
        lblNoSellerPayouts.Dock = DockStyle.Fill;
        lblNoSellerPayouts.ForeColor = SystemColors.GrayText;
        lblNoSellerPayouts.Location = new Point(4, 4);
        lblNoSellerPayouts.Name = "lblNoSellerPayouts";
        lblNoSellerPayouts.Size = new Size(984, 228);
        lblNoSellerPayouts.TabIndex = 1;
        lblNoSellerPayouts.Text = "This seller has no recorded payouts yet.";
        lblNoSellerPayouts.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellerPayouts.Visible = false;

        // SellersView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(splitSellers);
        Controls.Add(pnlToolbar);
        Name = "SellersView";
        Size = new Size(1000, 630);
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        splitSellers.Panel1.ResumeLayout(false);
        splitSellers.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitSellers).EndInit();
        splitSellers.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellers).EndInit();
        tabSellerDetails.ResumeLayout(false);
        tabInventory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellerInventory).EndInit();
        tabSales.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellerSales).EndInit();
        tabPayouts.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellerPayouts).EndInit();
        pnlSellerHeader.ResumeLayout(false);
        pnlSellerHeader.PerformLayout();
        ResumeLayout(false);
    }
}
