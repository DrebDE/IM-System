namespace ConsignmentStore.WinForms.Views;

partial class SellersView
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlLeft;
    private GroupBox grpSellerInfo;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblCommission;
    private TextBox txtCommission;
    private Label lblRateNote;
    private GroupBox grpActions;
    private Button btnAddSeller;
    private Button btnUpdateSeller;
    private Button btnToggleActive;
    private Button btnClearFields;
    private GroupBox grpSelectedBalance;
    private Label lblSelectedSellerName;
    private Label lblSelectedBalance;
    private Label lblSelectedStatus;
    private Panel pnlRight;
    private Panel pnlSearch;
    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnShowAll;
    private CheckBox chkIncludeInactive;
    private SplitContainer splitRight;
    private Label lblNoSellers;
    private DataGridView gridSellers;
    private TabControl tabSellerDetails;
    private TabPage tabInventory;
    private Label lblNoSellerItems;
    private DataGridView gridSellerInventory;
    private TabPage tabSales;
    private Label lblNoSellerSales;
    private DataGridView gridSellerSales;
    private TabPage tabPayouts;
    private Label lblNoSellerPayouts;
    private DataGridView gridSellerPayouts;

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
        grpSelectedBalance = new GroupBox();
        lblSelectedStatus = new Label();
        lblSelectedBalance = new Label();
        lblSelectedSellerName = new Label();
        grpActions = new GroupBox();
        btnClearFields = new Button();
        btnToggleActive = new Button();
        btnUpdateSeller = new Button();
        btnAddSeller = new Button();
        grpSellerInfo = new GroupBox();
        lblRateNote = new Label();
        txtCommission = new TextBox();
        lblCommission = new Label();
        txtEmail = new TextBox();
        lblEmail = new Label();
        txtPhone = new TextBox();
        lblPhone = new Label();
        txtFullName = new TextBox();
        lblFullName = new Label();
        pnlRight = new Panel();
        splitRight = new SplitContainer();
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
        pnlSearch = new Panel();
        chkIncludeInactive = new CheckBox();
        btnShowAll = new Button();
        btnSearch = new Button();
        txtSearch = new TextBox();
        lblSearch = new Label();
        pnlLeft.SuspendLayout();
        grpSelectedBalance.SuspendLayout();
        grpActions.SuspendLayout();
        grpSellerInfo.SuspendLayout();
        pnlRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitRight).BeginInit();
        splitRight.Panel1.SuspendLayout();
        splitRight.Panel2.SuspendLayout();
        splitRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellers).BeginInit();
        tabSellerDetails.SuspendLayout();
        tabInventory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellerInventory).BeginInit();
        tabSales.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellerSales).BeginInit();
        tabPayouts.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSellerPayouts).BeginInit();
        pnlSearch.SuspendLayout();
        SuspendLayout();

        // pnlLeft
        pnlLeft.Controls.Add(grpSelectedBalance);
        pnlLeft.Controls.Add(grpActions);
        pnlLeft.Controls.Add(grpSellerInfo);
        pnlLeft.Dock = DockStyle.Left;
        pnlLeft.Location = new Point(0, 0);
        pnlLeft.Name = "pnlLeft";
        pnlLeft.Padding = new Padding(0, 0, 10, 0);
        pnlLeft.Size = new Size(315, 620);
        pnlLeft.TabIndex = 0;

        // grpSellerInfo
        grpSellerInfo.Controls.Add(lblRateNote);
        grpSellerInfo.Controls.Add(txtCommission);
        grpSellerInfo.Controls.Add(lblCommission);
        grpSellerInfo.Controls.Add(txtEmail);
        grpSellerInfo.Controls.Add(lblEmail);
        grpSellerInfo.Controls.Add(txtPhone);
        grpSellerInfo.Controls.Add(lblPhone);
        grpSellerInfo.Controls.Add(txtFullName);
        grpSellerInfo.Controls.Add(lblFullName);
        grpSellerInfo.Location = new Point(0, 4);
        grpSellerInfo.Name = "grpSellerInfo";
        grpSellerInfo.Size = new Size(304, 272);
        grpSellerInfo.TabIndex = 0;
        grpSellerInfo.TabStop = false;
        grpSellerInfo.Text = "Seller Information";

        // lblFullName
        lblFullName.AutoSize = true;
        lblFullName.Location = new Point(12, 24);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(65, 15);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "Full Name:*";

        // txtFullName
        txtFullName.Location = new Point(12, 42);
        txtFullName.MaxLength = 100;
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(278, 23);
        txtFullName.TabIndex = 1;

        // lblPhone
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(12, 74);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(44, 15);
        lblPhone.TabIndex = 2;
        lblPhone.Text = "Phone:";

        // txtPhone
        txtPhone.Location = new Point(12, 92);
        txtPhone.MaxLength = 30;
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(278, 23);
        txtPhone.TabIndex = 3;

        // lblEmail
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(12, 124);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(39, 15);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Email:";

        // txtEmail
        txtEmail.Location = new Point(12, 142);
        txtEmail.MaxLength = 254;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(278, 23);
        txtEmail.TabIndex = 5;

        // lblCommission
        lblCommission.AutoSize = true;
        lblCommission.Location = new Point(12, 174);
        lblCommission.Name = "lblCommission";
        lblCommission.Size = new Size(155, 15);
        lblCommission.TabIndex = 6;
        lblCommission.Text = "Default Commission Rate (%):*";

        // txtCommission
        txtCommission.Location = new Point(12, 192);
        txtCommission.MaxLength = 10;
        txtCommission.Name = "txtCommission";
        txtCommission.Size = new Size(125, 23);
        txtCommission.TabIndex = 7;
        txtCommission.Text = "20.00";

        // lblRateNote
        lblRateNote.ForeColor = SystemColors.GrayText;
        lblRateNote.Location = new Point(12, 224);
        lblRateNote.Name = "lblRateNote";
        lblRateNote.Size = new Size(278, 38);
        lblRateNote.TabIndex = 8;
        lblRateNote.Text = "0% to 100% (max 2 decimals). Changing a default rate only affects new listings.";

        // grpActions
        grpActions.Controls.Add(btnClearFields);
        grpActions.Controls.Add(btnToggleActive);
        grpActions.Controls.Add(btnUpdateSeller);
        grpActions.Controls.Add(btnAddSeller);
        grpActions.Location = new Point(0, 284);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(304, 114);
        grpActions.TabIndex = 1;
        grpActions.TabStop = false;
        grpActions.Text = "Actions";

        // btnAddSeller
        btnAddSeller.Location = new Point(12, 24);
        btnAddSeller.Name = "btnAddSeller";
        btnAddSeller.Size = new Size(134, 34);
        btnAddSeller.TabIndex = 0;
        btnAddSeller.Text = "Add Seller";
        btnAddSeller.UseVisualStyleBackColor = true;
        btnAddSeller.Click += BtnAddSeller_Click;

        // btnUpdateSeller
        btnUpdateSeller.Enabled = false;
        btnUpdateSeller.Location = new Point(156, 24);
        btnUpdateSeller.Name = "btnUpdateSeller";
        btnUpdateSeller.Size = new Size(134, 34);
        btnUpdateSeller.TabIndex = 1;
        btnUpdateSeller.Text = "Update Seller";
        btnUpdateSeller.UseVisualStyleBackColor = true;
        btnUpdateSeller.Click += BtnUpdateSeller_Click;

        // btnToggleActive
        btnToggleActive.Enabled = false;
        btnToggleActive.Location = new Point(12, 66);
        btnToggleActive.Name = "btnToggleActive";
        btnToggleActive.Size = new Size(134, 34);
        btnToggleActive.TabIndex = 2;
        btnToggleActive.Text = "Deactivate";
        btnToggleActive.UseVisualStyleBackColor = true;
        btnToggleActive.Click += BtnToggleActive_Click;

        // btnClearFields
        btnClearFields.Location = new Point(156, 66);
        btnClearFields.Name = "btnClearFields";
        btnClearFields.Size = new Size(134, 34);
        btnClearFields.TabIndex = 3;
        btnClearFields.Text = "Clear Fields";
        btnClearFields.UseVisualStyleBackColor = true;
        btnClearFields.Click += BtnClearFields_Click;

        // grpSelectedBalance
        grpSelectedBalance.Controls.Add(lblSelectedStatus);
        grpSelectedBalance.Controls.Add(lblSelectedBalance);
        grpSelectedBalance.Controls.Add(lblSelectedSellerName);
        grpSelectedBalance.Location = new Point(0, 406);
        grpSelectedBalance.Name = "grpSelectedBalance";
        grpSelectedBalance.Size = new Size(304, 108);
        grpSelectedBalance.TabIndex = 2;
        grpSelectedBalance.TabStop = false;
        grpSelectedBalance.Text = "Selected Seller Balance";

        // lblSelectedSellerName
        lblSelectedSellerName.AutoSize = true;
        lblSelectedSellerName.Location = new Point(12, 26);
        lblSelectedSellerName.Name = "lblSelectedSellerName";
        lblSelectedSellerName.Size = new Size(105, 15);
        lblSelectedSellerName.TabIndex = 0;
        lblSelectedSellerName.Text = "No seller selected";

        // lblSelectedBalance
        lblSelectedBalance.AutoSize = true;
        lblSelectedBalance.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblSelectedBalance.Location = new Point(12, 50);
        lblSelectedBalance.Name = "lblSelectedBalance";
        lblSelectedBalance.Size = new Size(155, 19);
        lblSelectedBalance.TabIndex = 1;
        lblSelectedBalance.Text = "Unpaid Balance: $0.00";

        // lblSelectedStatus
        lblSelectedStatus.AutoSize = true;
        lblSelectedStatus.ForeColor = SystemColors.GrayText;
        lblSelectedStatus.Location = new Point(12, 76);
        lblSelectedStatus.Name = "lblSelectedStatus";
        lblSelectedStatus.Size = new Size(218, 15);
        lblSelectedStatus.TabIndex = 2;
        lblSelectedStatus.Text = "Click a seller row to edit or view history.";

        // pnlRight
        pnlRight.Controls.Add(splitRight);
        pnlRight.Controls.Add(pnlSearch);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(315, 0);
        pnlRight.Name = "pnlRight";
        pnlRight.Size = new Size(805, 620);
        pnlRight.TabIndex = 1;

        // pnlSearch
        pnlSearch.Controls.Add(chkIncludeInactive);
        pnlSearch.Controls.Add(btnShowAll);
        pnlSearch.Controls.Add(btnSearch);
        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Controls.Add(lblSearch);
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Location = new Point(0, 0);
        pnlSearch.Name = "pnlSearch";
        pnlSearch.Size = new Size(805, 56);
        pnlSearch.TabIndex = 0;

        // lblSearch
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(2, 4);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(146, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search by Name or Phone";

        // txtSearch
        txtSearch.Location = new Point(2, 23);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(340, 23);
        txtSearch.TabIndex = 1;
        txtSearch.KeyDown += TxtSearch_KeyDown;

        // btnSearch
        btnSearch.Location = new Point(350, 21);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(86, 27);
        btnSearch.TabIndex = 2;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += BtnSearch_Click;

        // btnShowAll
        btnShowAll.Location = new Point(442, 21);
        btnShowAll.Name = "btnShowAll";
        btnShowAll.Size = new Size(86, 27);
        btnShowAll.TabIndex = 3;
        btnShowAll.Text = "Show All";
        btnShowAll.UseVisualStyleBackColor = true;
        btnShowAll.Click += BtnShowAll_Click;

        // chkIncludeInactive
        chkIncludeInactive.AutoSize = true;
        chkIncludeInactive.Checked = true;
        chkIncludeInactive.CheckState = CheckState.Checked;
        chkIncludeInactive.Location = new Point(542, 25);
        chkIncludeInactive.Name = "chkIncludeInactive";
        chkIncludeInactive.Size = new Size(110, 19);
        chkIncludeInactive.TabIndex = 4;
        chkIncludeInactive.Text = "Include Inactive";
        chkIncludeInactive.UseVisualStyleBackColor = true;
        chkIncludeInactive.CheckedChanged += ChkIncludeInactive_CheckedChanged;

        // splitRight
        splitRight.Dock = DockStyle.Fill;
        splitRight.Location = new Point(0, 56);
        splitRight.Name = "splitRight";
        splitRight.Orientation = Orientation.Horizontal;
        splitRight.Panel1MinSize = 150;
        splitRight.Panel2MinSize = 170;
        splitRight.Size = new Size(805, 564);
        splitRight.SplitterDistance = 280;
        splitRight.SplitterWidth = 6;
        splitRight.TabIndex = 1;

        // splitRight.Panel1
        splitRight.Panel1.Controls.Add(lblNoSellers);
        splitRight.Panel1.Controls.Add(gridSellers);

        // gridSellers
        gridSellers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellers.Dock = DockStyle.Fill;
        gridSellers.Location = new Point(0, 0);
        gridSellers.Name = "gridSellers";
        gridSellers.Size = new Size(805, 280);
        gridSellers.TabIndex = 0;
        gridSellers.CellClick += GridSellers_CellClick;

        // lblNoSellers
        lblNoSellers.BackColor = SystemColors.Window;
        lblNoSellers.Dock = DockStyle.Fill;
        lblNoSellers.ForeColor = SystemColors.GrayText;
        lblNoSellers.Location = new Point(0, 0);
        lblNoSellers.Name = "lblNoSellers";
        lblNoSellers.Size = new Size(805, 280);
        lblNoSellers.TabIndex = 1;
        lblNoSellers.Text = "No sellers found. Enter seller details on the left and click Add Seller.";
        lblNoSellers.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellers.Visible = false;

        // splitRight.Panel2
        splitRight.Panel2.Controls.Add(tabSellerDetails);

        // tabSellerDetails
        tabSellerDetails.Controls.Add(tabInventory);
        tabSellerDetails.Controls.Add(tabSales);
        tabSellerDetails.Controls.Add(tabPayouts);
        tabSellerDetails.Dock = DockStyle.Fill;
        tabSellerDetails.Location = new Point(0, 0);
        tabSellerDetails.Name = "tabSellerDetails";
        tabSellerDetails.SelectedIndex = 0;
        tabSellerDetails.Size = new Size(805, 278);
        tabSellerDetails.TabIndex = 0;

        // tabInventory
        tabInventory.Controls.Add(lblNoSellerItems);
        tabInventory.Controls.Add(gridSellerInventory);
        tabInventory.Location = new Point(4, 24);
        tabInventory.Name = "tabInventory";
        tabInventory.Padding = new Padding(4);
        tabInventory.Size = new Size(797, 250);
        tabInventory.TabIndex = 0;
        tabInventory.Text = "Inventory (0)";
        tabInventory.UseVisualStyleBackColor = true;

        // gridSellerInventory
        gridSellerInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellerInventory.Dock = DockStyle.Fill;
        gridSellerInventory.Location = new Point(4, 4);
        gridSellerInventory.Name = "gridSellerInventory";
        gridSellerInventory.Size = new Size(789, 242);
        gridSellerInventory.TabIndex = 0;

        // lblNoSellerItems
        lblNoSellerItems.BackColor = SystemColors.Window;
        lblNoSellerItems.Dock = DockStyle.Fill;
        lblNoSellerItems.ForeColor = SystemColors.GrayText;
        lblNoSellerItems.Location = new Point(4, 4);
        lblNoSellerItems.Name = "lblNoSellerItems";
        lblNoSellerItems.Size = new Size(789, 242);
        lblNoSellerItems.TabIndex = 1;
        lblNoSellerItems.Text = "No inventory items for this seller.";
        lblNoSellerItems.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellerItems.Visible = false;

        // tabSales
        tabSales.Controls.Add(lblNoSellerSales);
        tabSales.Controls.Add(gridSellerSales);
        tabSales.Location = new Point(4, 24);
        tabSales.Name = "tabSales";
        tabSales.Padding = new Padding(4);
        tabSales.Size = new Size(797, 250);
        tabSales.TabIndex = 1;
        tabSales.Text = "Sales (0)";
        tabSales.UseVisualStyleBackColor = true;

        // gridSellerSales
        gridSellerSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellerSales.Dock = DockStyle.Fill;
        gridSellerSales.Location = new Point(4, 4);
        gridSellerSales.Name = "gridSellerSales";
        gridSellerSales.Size = new Size(789, 242);
        gridSellerSales.TabIndex = 0;

        // lblNoSellerSales
        lblNoSellerSales.BackColor = SystemColors.Window;
        lblNoSellerSales.Dock = DockStyle.Fill;
        lblNoSellerSales.ForeColor = SystemColors.GrayText;
        lblNoSellerSales.Location = new Point(4, 4);
        lblNoSellerSales.Name = "lblNoSellerSales";
        lblNoSellerSales.Size = new Size(789, 242);
        lblNoSellerSales.TabIndex = 1;
        lblNoSellerSales.Text = "No recorded sales for this seller.";
        lblNoSellerSales.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellerSales.Visible = false;

        // tabPayouts
        tabPayouts.Controls.Add(lblNoSellerPayouts);
        tabPayouts.Controls.Add(gridSellerPayouts);
        tabPayouts.Location = new Point(4, 24);
        tabPayouts.Name = "tabPayouts";
        tabPayouts.Padding = new Padding(4);
        tabPayouts.Size = new Size(797, 250);
        tabPayouts.TabIndex = 2;
        tabPayouts.Text = "Payout History (0)";
        tabPayouts.UseVisualStyleBackColor = true;

        // gridSellerPayouts
        gridSellerPayouts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSellerPayouts.Dock = DockStyle.Fill;
        gridSellerPayouts.Location = new Point(4, 4);
        gridSellerPayouts.Name = "gridSellerPayouts";
        gridSellerPayouts.Size = new Size(789, 242);
        gridSellerPayouts.TabIndex = 0;

        // lblNoSellerPayouts
        lblNoSellerPayouts.BackColor = SystemColors.Window;
        lblNoSellerPayouts.Dock = DockStyle.Fill;
        lblNoSellerPayouts.ForeColor = SystemColors.GrayText;
        lblNoSellerPayouts.Location = new Point(4, 4);
        lblNoSellerPayouts.Name = "lblNoSellerPayouts";
        lblNoSellerPayouts.Size = new Size(789, 242);
        lblNoSellerPayouts.TabIndex = 1;
        lblNoSellerPayouts.Text = "No recorded payouts for this seller.";
        lblNoSellerPayouts.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSellerPayouts.Visible = false;

        // SellersView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(pnlRight);
        Controls.Add(pnlLeft);
        Name = "SellersView";
        Size = new Size(1120, 620);
        pnlLeft.ResumeLayout(false);
        grpSelectedBalance.ResumeLayout(false);
        grpSelectedBalance.PerformLayout();
        grpActions.ResumeLayout(false);
        grpSellerInfo.ResumeLayout(false);
        grpSellerInfo.PerformLayout();
        pnlRight.ResumeLayout(false);
        splitRight.Panel1.ResumeLayout(false);
        splitRight.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitRight).EndInit();
        splitRight.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellers).EndInit();
        tabSellerDetails.ResumeLayout(false);
        tabInventory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellerInventory).EndInit();
        tabSales.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellerSales).EndInit();
        tabPayouts.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSellerPayouts).EndInit();
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        ResumeLayout(false);
    }
}
