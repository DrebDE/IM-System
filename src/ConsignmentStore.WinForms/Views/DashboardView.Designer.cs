namespace ConsignmentStore.WinForms.Views;

partial class DashboardView
{
    private System.ComponentModel.IContainer components = null;
    private GroupBox grpSummary = null!;
    private Label lblAvailableTitle = null!;
    private Label lblAvailableValue = null!;
    private Label lblSoldTodayTitle = null!;
    private Label lblSoldTodayValue = null!;
    private Label lblSoldTodaySub = null!;
    private Label lblGrossTodayTitle = null!;
    private Label lblGrossTodayValue = null!;
    private Label lblOwedTitle = null!;
    private Label lblOwedValue = null!;
    private Label lblOwedSub = null!;
    private Panel pnlQuickActions = null!;
    private Label lblQuickNav = null!;
    private Button btnGoSellers = null!;
    private Button btnGoInventory = null!;
    private Button btnGoSales = null!;
    private Button btnGoPayouts = null!;
    private Button btnGoReports = null!;
    private Button btnRefresh = null!;
    private GroupBox grpRecentSales = null!;
    private Label lblNoRecentSales = null!;
    private DataGridView gridRecentSales = null!;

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
        grpSummary = new GroupBox();
        lblOwedSub = new Label();
        lblOwedValue = new Label();
        lblOwedTitle = new Label();
        lblGrossTodayValue = new Label();
        lblGrossTodayTitle = new Label();
        lblSoldTodaySub = new Label();
        lblSoldTodayValue = new Label();
        lblSoldTodayTitle = new Label();
        lblAvailableValue = new Label();
        lblAvailableTitle = new Label();
        pnlQuickActions = new Panel();
        btnRefresh = new Button();
        btnGoReports = new Button();
        btnGoPayouts = new Button();
        btnGoSales = new Button();
        btnGoInventory = new Button();
        btnGoSellers = new Button();
        lblQuickNav = new Label();
        grpRecentSales = new GroupBox();
        lblNoRecentSales = new Label();
        gridRecentSales = new DataGridView();
        grpSummary.SuspendLayout();
        pnlQuickActions.SuspendLayout();
        grpRecentSales.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRecentSales).BeginInit();
        SuspendLayout();

        // grpSummary
        grpSummary.Controls.Add(lblOwedSub);
        grpSummary.Controls.Add(lblOwedValue);
        grpSummary.Controls.Add(lblOwedTitle);
        grpSummary.Controls.Add(lblGrossTodayValue);
        grpSummary.Controls.Add(lblGrossTodayTitle);
        grpSummary.Controls.Add(lblSoldTodaySub);
        grpSummary.Controls.Add(lblSoldTodayValue);
        grpSummary.Controls.Add(lblSoldTodayTitle);
        grpSummary.Controls.Add(lblAvailableValue);
        grpSummary.Controls.Add(lblAvailableTitle);
        grpSummary.Dock = DockStyle.Top;
        grpSummary.Location = new Point(0, 0);
        grpSummary.Name = "grpSummary";
        grpSummary.Size = new Size(1000, 86);
        grpSummary.TabIndex = 0;
        grpSummary.TabStop = false;
        grpSummary.Text = "Store Summary";

        // lblAvailableTitle
        lblAvailableTitle.AutoSize = true;
        lblAvailableTitle.Location = new Point(14, 24);
        lblAvailableTitle.Name = "lblAvailableTitle";
        lblAvailableTitle.Size = new Size(112, 15);
        lblAvailableTitle.TabIndex = 0;
        lblAvailableTitle.Text = "Available Inventory:";

        // lblAvailableValue
        lblAvailableValue.AutoSize = true;
        lblAvailableValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblAvailableValue.Location = new Point(14, 44);
        lblAvailableValue.Name = "lblAvailableValue";
        lblAvailableValue.Size = new Size(19, 21);
        lblAvailableValue.TabIndex = 1;
        lblAvailableValue.Text = "0";

        // lblSoldTodayTitle
        lblSoldTodayTitle.AutoSize = true;
        lblSoldTodayTitle.Location = new Point(220, 24);
        lblSoldTodayTitle.Name = "lblSoldTodayTitle";
        lblSoldTodayTitle.Size = new Size(99, 15);
        lblSoldTodayTitle.TabIndex = 2;
        lblSoldTodayTitle.Text = "Items Sold Today:";

        // lblSoldTodayValue
        lblSoldTodayValue.AutoSize = true;
        lblSoldTodayValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblSoldTodayValue.Location = new Point(220, 44);
        lblSoldTodayValue.Name = "lblSoldTodayValue";
        lblSoldTodayValue.Size = new Size(19, 21);
        lblSoldTodayValue.TabIndex = 3;
        lblSoldTodayValue.Text = "0";

        // lblSoldTodaySub
        lblSoldTodaySub.AutoSize = true;
        lblSoldTodaySub.ForeColor = SystemColors.GrayText;
        lblSoldTodaySub.Location = new Point(275, 48);
        lblSoldTodaySub.Name = "lblSoldTodaySub";
        lblSoldTodaySub.Size = new Size(65, 15);
        lblSoldTodaySub.TabIndex = 4;
        lblSoldTodaySub.Text = "Local today";

        // lblGrossTodayTitle
        lblGrossTodayTitle.AutoSize = true;
        lblGrossTodayTitle.Location = new Point(460, 24);
        lblGrossTodayTitle.Name = "lblGrossTodayTitle";
        lblGrossTodayTitle.Size = new Size(112, 15);
        lblGrossTodayTitle.TabIndex = 5;
        lblGrossTodayTitle.Text = "Today's Gross Sales:";

        // lblGrossTodayValue
        lblGrossTodayValue.AutoSize = true;
        lblGrossTodayValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblGrossTodayValue.Location = new Point(460, 44);
        lblGrossTodayValue.Name = "lblGrossTodayValue";
        lblGrossTodayValue.Size = new Size(51, 21);
        lblGrossTodayValue.TabIndex = 6;
        lblGrossTodayValue.Text = "$0.00";

        // lblOwedTitle
        lblOwedTitle.AutoSize = true;
        lblOwedTitle.Location = new Point(680, 24);
        lblOwedTitle.Name = "lblOwedTitle";
        lblOwedTitle.Size = new Size(120, 15);
        lblOwedTitle.TabIndex = 7;
        lblOwedTitle.Text = "Total Owed to Sellers:";

        // lblOwedValue
        lblOwedValue.AutoSize = true;
        lblOwedValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblOwedValue.Location = new Point(680, 44);
        lblOwedValue.Name = "lblOwedValue";
        lblOwedValue.Size = new Size(51, 21);
        lblOwedValue.TabIndex = 8;
        lblOwedValue.Text = "$0.00";

        // lblOwedSub
        lblOwedSub.AutoSize = true;
        lblOwedSub.ForeColor = SystemColors.GrayText;
        lblOwedSub.Location = new Point(780, 48);
        lblOwedSub.Name = "lblOwedSub";
        lblOwedSub.Size = new Size(138, 15);
        lblOwedSub.TabIndex = 9;
        lblOwedSub.Text = "0 sellers with unpaid balance";

        // pnlQuickActions
        pnlQuickActions.Controls.Add(btnRefresh);
        pnlQuickActions.Controls.Add(btnGoReports);
        pnlQuickActions.Controls.Add(btnGoPayouts);
        pnlQuickActions.Controls.Add(btnGoSales);
        pnlQuickActions.Controls.Add(btnGoInventory);
        pnlQuickActions.Controls.Add(btnGoSellers);
        pnlQuickActions.Controls.Add(lblQuickNav);
        pnlQuickActions.Dock = DockStyle.Top;
        pnlQuickActions.Location = new Point(0, 86);
        pnlQuickActions.Name = "pnlQuickActions";
        pnlQuickActions.Size = new Size(1000, 44);
        pnlQuickActions.TabIndex = 1;

        // lblQuickNav
        lblQuickNav.AutoSize = true;
        lblQuickNav.Location = new Point(4, 15);
        lblQuickNav.Name = "lblQuickNav";
        lblQuickNav.Size = new Size(42, 15);
        lblQuickNav.TabIndex = 0;
        lblQuickNav.Text = "Go to:";

        // btnGoSellers
        btnGoSellers.Location = new Point(54, 9);
        btnGoSellers.Name = "btnGoSellers";
        btnGoSellers.Size = new Size(92, 26);
        btnGoSellers.TabIndex = 1;
        btnGoSellers.Text = "Sellers";
        btnGoSellers.UseVisualStyleBackColor = true;
        btnGoSellers.Click += BtnGoSellers_Click;

        // btnGoInventory
        btnGoInventory.Location = new Point(152, 9);
        btnGoInventory.Name = "btnGoInventory";
        btnGoInventory.Size = new Size(92, 26);
        btnGoInventory.TabIndex = 2;
        btnGoInventory.Text = "Inventory";
        btnGoInventory.UseVisualStyleBackColor = true;
        btnGoInventory.Click += BtnGoInventory_Click;

        // btnGoSales
        btnGoSales.Location = new Point(250, 9);
        btnGoSales.Name = "btnGoSales";
        btnGoSales.Size = new Size(92, 26);
        btnGoSales.TabIndex = 3;
        btnGoSales.Text = "Sales";
        btnGoSales.UseVisualStyleBackColor = true;
        btnGoSales.Click += BtnGoSales_Click;

        // btnGoPayouts
        btnGoPayouts.Location = new Point(348, 9);
        btnGoPayouts.Name = "btnGoPayouts";
        btnGoPayouts.Size = new Size(92, 26);
        btnGoPayouts.TabIndex = 4;
        btnGoPayouts.Text = "Payouts";
        btnGoPayouts.UseVisualStyleBackColor = true;
        btnGoPayouts.Click += BtnGoPayouts_Click;

        // btnGoReports
        btnGoReports.Location = new Point(446, 9);
        btnGoReports.Name = "btnGoReports";
        btnGoReports.Size = new Size(92, 26);
        btnGoReports.TabIndex = 5;
        btnGoReports.Text = "Reports";
        btnGoReports.UseVisualStyleBackColor = true;
        btnGoReports.Click += BtnGoReports_Click;

        // btnRefresh
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(906, 9);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(90, 26);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += BtnRefresh_Click;

        // grpRecentSales
        grpRecentSales.Controls.Add(lblNoRecentSales);
        grpRecentSales.Controls.Add(gridRecentSales);
        grpRecentSales.Dock = DockStyle.Fill;
        grpRecentSales.Location = new Point(0, 130);
        grpRecentSales.Name = "grpRecentSales";
        grpRecentSales.Padding = new Padding(8);
        grpRecentSales.Size = new Size(1000, 500);
        grpRecentSales.TabIndex = 2;
        grpRecentSales.TabStop = false;
        grpRecentSales.Text = "Recent Sales";

        // gridRecentSales
        gridRecentSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRecentSales.Dock = DockStyle.Fill;
        gridRecentSales.Location = new Point(8, 24);
        gridRecentSales.Name = "gridRecentSales";
        gridRecentSales.Size = new Size(984, 468);
        gridRecentSales.TabIndex = 0;

        // lblNoRecentSales
        lblNoRecentSales.BackColor = SystemColors.Window;
        lblNoRecentSales.Dock = DockStyle.Fill;
        lblNoRecentSales.ForeColor = SystemColors.GrayText;
        lblNoRecentSales.Location = new Point(8, 24);
        lblNoRecentSales.Name = "lblNoRecentSales";
        lblNoRecentSales.Size = new Size(984, 468);
        lblNoRecentSales.TabIndex = 1;
        lblNoRecentSales.Text = "No sales have been recorded yet.";
        lblNoRecentSales.TextAlign = ContentAlignment.MiddleCenter;
        lblNoRecentSales.Visible = false;

        // DashboardView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(grpRecentSales);
        Controls.Add(pnlQuickActions);
        Controls.Add(grpSummary);
        Name = "DashboardView";
        Size = new Size(1000, 630);
        grpSummary.ResumeLayout(false);
        grpSummary.PerformLayout();
        pnlQuickActions.ResumeLayout(false);
        pnlQuickActions.PerformLayout();
        grpRecentSales.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridRecentSales).EndInit();
        ResumeLayout(false);
    }
}
