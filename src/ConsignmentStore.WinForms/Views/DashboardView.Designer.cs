namespace ConsignmentStore.WinForms.Views;

partial class DashboardView
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel tblKpis = null!;
    private Panel cardAvailable = null!;
    private Label lblAvailableTitle = null!;
    private Label lblAvailableValue = null!;
    private Label lblAvailableSub = null!;
    private Panel cardSoldToday = null!;
    private Label lblSoldTodayTitle = null!;
    private Label lblSoldTodayValue = null!;
    private Label lblSoldTodaySub = null!;
    private Panel cardGrossToday = null!;
    private Label lblGrossTodayTitle = null!;
    private Label lblGrossTodayValue = null!;
    private Label lblGrossTodaySub = null!;
    private Panel cardOwed = null!;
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
        tblKpis = new TableLayoutPanel();
        cardAvailable = new Panel();
        lblAvailableSub = new Label();
        lblAvailableValue = new Label();
        lblAvailableTitle = new Label();
        cardSoldToday = new Panel();
        lblSoldTodaySub = new Label();
        lblSoldTodayValue = new Label();
        lblSoldTodayTitle = new Label();
        cardGrossToday = new Panel();
        lblGrossTodaySub = new Label();
        lblGrossTodayValue = new Label();
        lblGrossTodayTitle = new Label();
        cardOwed = new Panel();
        lblOwedSub = new Label();
        lblOwedValue = new Label();
        lblOwedTitle = new Label();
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
        tblKpis.SuspendLayout();
        cardAvailable.SuspendLayout();
        cardSoldToday.SuspendLayout();
        cardGrossToday.SuspendLayout();
        cardOwed.SuspendLayout();
        pnlQuickActions.SuspendLayout();
        grpRecentSales.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridRecentSales).BeginInit();
        SuspendLayout();

        // tblKpis
        tblKpis.ColumnCount = 4;
        tblKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblKpis.Controls.Add(cardAvailable, 0, 0);
        tblKpis.Controls.Add(cardSoldToday, 1, 0);
        tblKpis.Controls.Add(cardGrossToday, 2, 0);
        tblKpis.Controls.Add(cardOwed, 3, 0);
        tblKpis.Dock = DockStyle.Top;
        tblKpis.Location = new Point(0, 0);
        tblKpis.Name = "tblKpis";
        tblKpis.RowCount = 1;
        tblKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblKpis.Size = new Size(1000, 114);
        tblKpis.TabIndex = 0;

        // cardAvailable
        cardAvailable.BackColor = Color.White;
        cardAvailable.BorderStyle = BorderStyle.FixedSingle;
        cardAvailable.Controls.Add(lblAvailableSub);
        cardAvailable.Controls.Add(lblAvailableValue);
        cardAvailable.Controls.Add(lblAvailableTitle);
        cardAvailable.Dock = DockStyle.Fill;
        cardAvailable.Location = new Point(0, 0);
        cardAvailable.Margin = new Padding(0, 0, 8, 8);
        cardAvailable.Name = "cardAvailable";
        cardAvailable.Padding = new Padding(14, 10, 14, 10);
        cardAvailable.Size = new Size(242, 106);
        cardAvailable.TabIndex = 0;

        // lblAvailableTitle
        lblAvailableTitle.AutoSize = true;
        lblAvailableTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblAvailableTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblAvailableTitle.Location = new Point(14, 12);
        lblAvailableTitle.Name = "lblAvailableTitle";
        lblAvailableTitle.Size = new Size(118, 15);
        lblAvailableTitle.TabIndex = 0;
        lblAvailableTitle.Text = "Available Inventory";

        // lblAvailableValue
        lblAvailableValue.AutoSize = true;
        lblAvailableValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
        lblAvailableValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblAvailableValue.Location = new Point(12, 34);
        lblAvailableValue.Name = "lblAvailableValue";
        lblAvailableValue.Size = new Size(31, 37);
        lblAvailableValue.TabIndex = 1;
        lblAvailableValue.Text = "0";

        // lblAvailableSub
        lblAvailableSub.AutoSize = true;
        lblAvailableSub.ForeColor = SystemColors.GrayText;
        lblAvailableSub.Location = new Point(14, 76);
        lblAvailableSub.Name = "lblAvailableSub";
        lblAvailableSub.Size = new Size(116, 15);
        lblAvailableSub.TabIndex = 2;
        lblAvailableSub.Text = "Items currently listed";

        // cardSoldToday
        cardSoldToday.BackColor = Color.White;
        cardSoldToday.BorderStyle = BorderStyle.FixedSingle;
        cardSoldToday.Controls.Add(lblSoldTodaySub);
        cardSoldToday.Controls.Add(lblSoldTodayValue);
        cardSoldToday.Controls.Add(lblSoldTodayTitle);
        cardSoldToday.Dock = DockStyle.Fill;
        cardSoldToday.Location = new Point(254, 0);
        cardSoldToday.Margin = new Padding(4, 0, 8, 8);
        cardSoldToday.Name = "cardSoldToday";
        cardSoldToday.Padding = new Padding(14, 10, 14, 10);
        cardSoldToday.Size = new Size(238, 106);
        cardSoldToday.TabIndex = 1;

        // lblSoldTodayTitle
        lblSoldTodayTitle.AutoSize = true;
        lblSoldTodayTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblSoldTodayTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblSoldTodayTitle.Location = new Point(14, 12);
        lblSoldTodayTitle.Name = "lblSoldTodayTitle";
        lblSoldTodayTitle.Size = new Size(104, 15);
        lblSoldTodayTitle.TabIndex = 0;
        lblSoldTodayTitle.Text = "Items Sold Today";

        // lblSoldTodayValue
        lblSoldTodayValue.AutoSize = true;
        lblSoldTodayValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
        lblSoldTodayValue.ForeColor = Color.FromArgb(15, 23, 42);
        lblSoldTodayValue.Location = new Point(12, 34);
        lblSoldTodayValue.Name = "lblSoldTodayValue";
        lblSoldTodayValue.Size = new Size(31, 37);
        lblSoldTodayValue.TabIndex = 1;
        lblSoldTodayValue.Text = "0";

        // lblSoldTodaySub
        lblSoldTodaySub.AutoSize = true;
        lblSoldTodaySub.ForeColor = SystemColors.GrayText;
        lblSoldTodaySub.Location = new Point(14, 76);
        lblSoldTodaySub.Name = "lblSoldTodaySub";
        lblSoldTodaySub.Size = new Size(103, 15);
        lblSoldTodaySub.TabIndex = 2;
        lblSoldTodaySub.Text = "Local calendar day";

        // cardGrossToday
        cardGrossToday.BackColor = Color.White;
        cardGrossToday.BorderStyle = BorderStyle.FixedSingle;
        cardGrossToday.Controls.Add(lblGrossTodaySub);
        cardGrossToday.Controls.Add(lblGrossTodayValue);
        cardGrossToday.Controls.Add(lblGrossTodayTitle);
        cardGrossToday.Dock = DockStyle.Fill;
        cardGrossToday.Location = new Point(504, 0);
        cardGrossToday.Margin = new Padding(4, 0, 8, 8);
        cardGrossToday.Name = "cardGrossToday";
        cardGrossToday.Padding = new Padding(14, 10, 14, 10);
        cardGrossToday.Size = new Size(238, 106);
        cardGrossToday.TabIndex = 2;

        // lblGrossTodayTitle
        lblGrossTodayTitle.AutoSize = true;
        lblGrossTodayTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblGrossTodayTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblGrossTodayTitle.Location = new Point(14, 12);
        lblGrossTodayTitle.Name = "lblGrossTodayTitle";
        lblGrossTodayTitle.Size = new Size(117, 15);
        lblGrossTodayTitle.TabIndex = 0;
        lblGrossTodayTitle.Text = "Today's Gross Sales";

        // lblGrossTodayValue
        lblGrossTodayValue.AutoSize = true;
        lblGrossTodayValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
        lblGrossTodayValue.ForeColor = Color.FromArgb(22, 101, 52);
        lblGrossTodayValue.Location = new Point(12, 34);
        lblGrossTodayValue.Name = "lblGrossTodayValue";
        lblGrossTodayValue.Size = new Size(84, 37);
        lblGrossTodayValue.TabIndex = 1;
        lblGrossTodayValue.Text = "$0.00";

        // lblGrossTodaySub
        lblGrossTodaySub.AutoSize = true;
        lblGrossTodaySub.ForeColor = SystemColors.GrayText;
        lblGrossTodaySub.Location = new Point(14, 76);
        lblGrossTodaySub.Name = "lblGrossTodaySub";
        lblGrossTodaySub.Size = new Size(115, 15);
        lblGrossTodaySub.TabIndex = 2;
        lblGrossTodaySub.Text = "Total sales recorded";

        // cardOwed
        cardOwed.BackColor = Color.White;
        cardOwed.BorderStyle = BorderStyle.FixedSingle;
        cardOwed.Controls.Add(lblOwedSub);
        cardOwed.Controls.Add(lblOwedValue);
        cardOwed.Controls.Add(lblOwedTitle);
        cardOwed.Dock = DockStyle.Fill;
        cardOwed.Location = new Point(754, 0);
        cardOwed.Margin = new Padding(4, 0, 0, 8);
        cardOwed.Name = "cardOwed";
        cardOwed.Padding = new Padding(14, 10, 14, 10);
        cardOwed.Size = new Size(246, 106);
        cardOwed.TabIndex = 3;

        // lblOwedTitle
        lblOwedTitle.AutoSize = true;
        lblOwedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblOwedTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblOwedTitle.Location = new Point(14, 12);
        lblOwedTitle.Name = "lblOwedTitle";
        lblOwedTitle.Size = new Size(125, 15);
        lblOwedTitle.TabIndex = 0;
        lblOwedTitle.Text = "Total Owed to Sellers";

        // lblOwedValue
        lblOwedValue.AutoSize = true;
        lblOwedValue.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point);
        lblOwedValue.ForeColor = Color.FromArgb(180, 83, 9);
        lblOwedValue.Location = new Point(12, 34);
        lblOwedValue.Name = "lblOwedValue";
        lblOwedValue.Size = new Size(84, 37);
        lblOwedValue.TabIndex = 1;
        lblOwedValue.Text = "$0.00";

        // lblOwedSub
        lblOwedSub.AutoSize = true;
        lblOwedSub.ForeColor = SystemColors.GrayText;
        lblOwedSub.Location = new Point(14, 76);
        lblOwedSub.Name = "lblOwedSub";
        lblOwedSub.Size = new Size(103, 15);
        lblOwedSub.TabIndex = 2;
        lblOwedSub.Text = "0 sellers with balance";

        // pnlQuickActions
        pnlQuickActions.BackColor = Color.White;
        pnlQuickActions.BorderStyle = BorderStyle.FixedSingle;
        pnlQuickActions.Controls.Add(btnRefresh);
        pnlQuickActions.Controls.Add(btnGoReports);
        pnlQuickActions.Controls.Add(btnGoPayouts);
        pnlQuickActions.Controls.Add(btnGoSales);
        pnlQuickActions.Controls.Add(btnGoInventory);
        pnlQuickActions.Controls.Add(btnGoSellers);
        pnlQuickActions.Controls.Add(lblQuickNav);
        pnlQuickActions.Dock = DockStyle.Top;
        pnlQuickActions.Location = new Point(0, 114);
        pnlQuickActions.Name = "pnlQuickActions";
        pnlQuickActions.Padding = new Padding(12, 8, 12, 8);
        pnlQuickActions.Size = new Size(1000, 54);
        pnlQuickActions.TabIndex = 1;

        // lblQuickNav
        lblQuickNav.AutoSize = true;
        lblQuickNav.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblQuickNav.Location = new Point(14, 18);
        lblQuickNav.Name = "lblQuickNav";
        lblQuickNav.Size = new Size(104, 15);
        lblQuickNav.TabIndex = 0;
        lblQuickNav.Text = "Quick Navigation:";

        // btnGoSellers
        btnGoSellers.Location = new Point(132, 11);
        btnGoSellers.Name = "btnGoSellers";
        btnGoSellers.Size = new Size(110, 30);
        btnGoSellers.TabIndex = 1;
        btnGoSellers.Text = "Sellers";
        btnGoSellers.UseVisualStyleBackColor = true;
        btnGoSellers.Click += BtnGoSellers_Click;

        // btnGoInventory
        btnGoInventory.Location = new Point(250, 11);
        btnGoInventory.Name = "btnGoInventory";
        btnGoInventory.Size = new Size(110, 30);
        btnGoInventory.TabIndex = 2;
        btnGoInventory.Text = "Inventory";
        btnGoInventory.UseVisualStyleBackColor = true;
        btnGoInventory.Click += BtnGoInventory_Click;

        // btnGoSales
        btnGoSales.Location = new Point(368, 11);
        btnGoSales.Name = "btnGoSales";
        btnGoSales.Size = new Size(110, 30);
        btnGoSales.TabIndex = 3;
        btnGoSales.Text = "Record Sale";
        btnGoSales.UseVisualStyleBackColor = true;
        btnGoSales.Click += BtnGoSales_Click;

        // btnGoPayouts
        btnGoPayouts.Location = new Point(486, 11);
        btnGoPayouts.Name = "btnGoPayouts";
        btnGoPayouts.Size = new Size(110, 30);
        btnGoPayouts.TabIndex = 4;
        btnGoPayouts.Text = "Payouts";
        btnGoPayouts.UseVisualStyleBackColor = true;
        btnGoPayouts.Click += BtnGoPayouts_Click;

        // btnGoReports
        btnGoReports.Location = new Point(604, 11);
        btnGoReports.Name = "btnGoReports";
        btnGoReports.Size = new Size(110, 30);
        btnGoReports.TabIndex = 5;
        btnGoReports.Text = "Reports";
        btnGoReports.UseVisualStyleBackColor = true;
        btnGoReports.Click += BtnGoReports_Click;

        // btnRefresh
        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.Location = new Point(892, 11);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(92, 30);
        btnRefresh.TabIndex = 6;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += BtnRefresh_Click;

        // grpRecentSales
        grpRecentSales.Controls.Add(lblNoRecentSales);
        grpRecentSales.Controls.Add(gridRecentSales);
        grpRecentSales.Dock = DockStyle.Fill;
        grpRecentSales.Location = new Point(0, 168);
        grpRecentSales.Name = "grpRecentSales";
        grpRecentSales.Padding = new Padding(10, 12, 10, 10);
        grpRecentSales.Size = new Size(1000, 462);
        grpRecentSales.TabIndex = 2;
        grpRecentSales.TabStop = false;
        grpRecentSales.Text = "Recent Sales";

        // gridRecentSales
        gridRecentSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridRecentSales.Dock = DockStyle.Fill;
        gridRecentSales.Location = new Point(10, 28);
        gridRecentSales.Name = "gridRecentSales";
        gridRecentSales.Size = new Size(980, 424);
        gridRecentSales.TabIndex = 0;

        // lblNoRecentSales
        lblNoRecentSales.BackColor = Color.White;
        lblNoRecentSales.Dock = DockStyle.Fill;
        lblNoRecentSales.ForeColor = SystemColors.GrayText;
        lblNoRecentSales.Location = new Point(10, 28);
        lblNoRecentSales.Name = "lblNoRecentSales";
        lblNoRecentSales.Size = new Size(980, 424);
        lblNoRecentSales.TabIndex = 1;
        lblNoRecentSales.Text = "No sales have been recorded yet. Add a seller and an item, then record your first sale.";
        lblNoRecentSales.TextAlign = ContentAlignment.MiddleCenter;
        lblNoRecentSales.Visible = false;

        // DashboardView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(grpRecentSales);
        Controls.Add(pnlQuickActions);
        Controls.Add(tblKpis);
        Name = "DashboardView";
        Size = new Size(1000, 630);
        tblKpis.ResumeLayout(false);
        cardAvailable.ResumeLayout(false);
        cardAvailable.PerformLayout();
        cardSoldToday.ResumeLayout(false);
        cardSoldToday.PerformLayout();
        cardGrossToday.ResumeLayout(false);
        cardGrossToday.PerformLayout();
        cardOwed.ResumeLayout(false);
        cardOwed.PerformLayout();
        pnlQuickActions.ResumeLayout(false);
        pnlQuickActions.PerformLayout();
        grpRecentSales.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridRecentSales).EndInit();
        ResumeLayout(false);
    }
}
