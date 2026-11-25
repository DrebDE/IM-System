namespace ConsignmentStore.WinForms.Views;

partial class ReportsView
{
    private System.ComponentModel.IContainer components = null;
    private TabControl tabReports = null!;

    // Tab 1: Sales Summary
    private TabPage tabSalesSummary = null!;
    private Panel pnlSalesControls = null!;
    private Label lblSalesFrom = null!;
    private DateTimePicker dtpSalesFrom = null!;
    private Label lblSalesTo = null!;
    private DateTimePicker dtpSalesTo = null!;
    private Button btnRunSalesReport = null!;
    private Button btnSalesToday = null!;
    private Button btnSales7Days = null!;
    private Button btnSalesThisMonth = null!;
    private Button btnSales30Days = null!;
    private Panel pnlSalesTotals = null!;
    private Label lblSalesTotalsText = null!;
    private Panel pnlSalesGridHost = null!;
    private Label lblNoSalesReport = null!;
    private DataGridView gridSalesReport = null!;

    // Tab 2: Outstanding Balances
    private TabPage tabBalances = null!;
    private Panel pnlBalancesHeader = null!;
    private Label lblBalancesTotals = null!;
    private CheckBox chkFilterUnpaidBySeller = null!;
    private Button btnRefreshBalances = null!;
    private SplitContainer splitBalances = null!;
    private GroupBox grpBalancesBySeller = null!;
    private Label lblNoBalancesSellers = null!;
    private DataGridView gridBalancesSellers = null!;
    private GroupBox grpBalancesBySale = null!;
    private Label lblNoBalancesSales = null!;
    private DataGridView gridBalancesSales = null!;

    // Tab 3: Payout History
    private TabPage tabPayoutHistory = null!;
    private Panel pnlPayoutControls = null!;
    private Label lblPayoutFrom = null!;
    private DateTimePicker dtpPayoutFrom = null!;
    private Label lblPayoutTo = null!;
    private DateTimePicker dtpPayoutTo = null!;
    private Label lblPayoutSeller = null!;
    private ComboBox cmbPayoutSeller = null!;
    private Button btnRunPayoutReport = null!;
    private Panel pnlPayoutTotals = null!;
    private Label lblPayoutTotalsText = null!;
    private SplitContainer splitPayoutReport = null!;
    private GroupBox grpPayoutReportList = null!;
    private Label lblNoPayoutReport = null!;
    private DataGridView gridPayoutReport = null!;
    private GroupBox grpPayoutIncludedSales = null!;
    private Label lblNoPayoutIncluded = null!;
    private DataGridView gridPayoutIncludedSales = null!;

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
        tabReports = new TabControl();
        tabSalesSummary = new TabPage();
        pnlSalesGridHost = new Panel();
        lblNoSalesReport = new Label();
        gridSalesReport = new DataGridView();
        pnlSalesTotals = new Panel();
        lblSalesTotalsText = new Label();
        pnlSalesControls = new Panel();
        btnSales30Days = new Button();
        btnSalesThisMonth = new Button();
        btnSales7Days = new Button();
        btnSalesToday = new Button();
        btnRunSalesReport = new Button();
        dtpSalesTo = new DateTimePicker();
        lblSalesTo = new Label();
        dtpSalesFrom = new DateTimePicker();
        lblSalesFrom = new Label();
        tabBalances = new TabPage();
        splitBalances = new SplitContainer();
        grpBalancesBySeller = new GroupBox();
        lblNoBalancesSellers = new Label();
        gridBalancesSellers = new DataGridView();
        grpBalancesBySale = new GroupBox();
        lblNoBalancesSales = new Label();
        gridBalancesSales = new DataGridView();
        pnlBalancesHeader = new Panel();
        btnRefreshBalances = new Button();
        chkFilterUnpaidBySeller = new CheckBox();
        lblBalancesTotals = new Label();
        tabPayoutHistory = new TabPage();
        splitPayoutReport = new SplitContainer();
        grpPayoutReportList = new GroupBox();
        lblNoPayoutReport = new Label();
        gridPayoutReport = new DataGridView();
        grpPayoutIncludedSales = new GroupBox();
        lblNoPayoutIncluded = new Label();
        gridPayoutIncludedSales = new DataGridView();
        pnlPayoutTotals = new Panel();
        lblPayoutTotalsText = new Label();
        pnlPayoutControls = new Panel();
        btnRunPayoutReport = new Button();
        cmbPayoutSeller = new ComboBox();
        lblPayoutSeller = new Label();
        dtpPayoutTo = new DateTimePicker();
        lblPayoutTo = new Label();
        dtpPayoutFrom = new DateTimePicker();
        lblPayoutFrom = new Label();
        tabReports.SuspendLayout();
        tabSalesSummary.SuspendLayout();
        pnlSalesGridHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSalesReport).BeginInit();
        pnlSalesTotals.SuspendLayout();
        pnlSalesControls.SuspendLayout();
        tabBalances.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitBalances).BeginInit();
        splitBalances.Panel1.SuspendLayout();
        splitBalances.Panel2.SuspendLayout();
        splitBalances.SuspendLayout();
        grpBalancesBySeller.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridBalancesSellers).BeginInit();
        grpBalancesBySale.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridBalancesSales).BeginInit();
        pnlBalancesHeader.SuspendLayout();
        tabPayoutHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitPayoutReport).BeginInit();
        splitPayoutReport.Panel1.SuspendLayout();
        splitPayoutReport.Panel2.SuspendLayout();
        splitPayoutReport.SuspendLayout();
        grpPayoutReportList.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPayoutReport).BeginInit();
        grpPayoutIncludedSales.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPayoutIncludedSales).BeginInit();
        pnlPayoutTotals.SuspendLayout();
        pnlPayoutControls.SuspendLayout();
        SuspendLayout();

        // tabReports
        tabReports.Controls.Add(tabSalesSummary);
        tabReports.Controls.Add(tabBalances);
        tabReports.Controls.Add(tabPayoutHistory);
        tabReports.Dock = DockStyle.Fill;
        tabReports.Location = new Point(0, 0);
        tabReports.Name = "tabReports";
        tabReports.SelectedIndex = 0;
        tabReports.Size = new Size(1000, 630);
        tabReports.TabIndex = 0;
        tabReports.SelectedIndexChanged += TabReports_SelectedIndexChanged;

        // ===== Tab 1: Sales Summary =====
        tabSalesSummary.BackColor = Color.FromArgb(248, 250, 252);
        tabSalesSummary.Controls.Add(pnlSalesGridHost);
        tabSalesSummary.Controls.Add(pnlSalesTotals);
        tabSalesSummary.Controls.Add(pnlSalesControls);
        tabSalesSummary.Location = new Point(4, 24);
        tabSalesSummary.Name = "tabSalesSummary";
        tabSalesSummary.Padding = new Padding(8);
        tabSalesSummary.Size = new Size(992, 602);
        tabSalesSummary.TabIndex = 0;
        tabSalesSummary.Text = "Sales Summary";

        // pnlSalesControls
        pnlSalesControls.BackColor = Color.White;
        pnlSalesControls.BorderStyle = BorderStyle.FixedSingle;
        pnlSalesControls.Controls.Add(btnSales30Days);
        pnlSalesControls.Controls.Add(btnSalesThisMonth);
        pnlSalesControls.Controls.Add(btnSales7Days);
        pnlSalesControls.Controls.Add(btnSalesToday);
        pnlSalesControls.Controls.Add(btnRunSalesReport);
        pnlSalesControls.Controls.Add(dtpSalesTo);
        pnlSalesControls.Controls.Add(lblSalesTo);
        pnlSalesControls.Controls.Add(dtpSalesFrom);
        pnlSalesControls.Controls.Add(lblSalesFrom);
        pnlSalesControls.Dock = DockStyle.Top;
        pnlSalesControls.Location = new Point(8, 8);
        pnlSalesControls.Name = "pnlSalesControls";
        pnlSalesControls.Size = new Size(976, 52);
        pnlSalesControls.TabIndex = 0;

        // lblSalesFrom
        lblSalesFrom.AutoSize = true;
        lblSalesFrom.Location = new Point(12, 17);
        lblSalesFrom.Name = "lblSalesFrom";
        lblSalesFrom.Size = new Size(102, 15);
        lblSalesFrom.TabIndex = 0;
        lblSalesFrom.Text = "From (local date):";

        // dtpSalesFrom
        dtpSalesFrom.Format = DateTimePickerFormat.Short;
        dtpSalesFrom.Location = new Point(118, 13);
        dtpSalesFrom.Name = "dtpSalesFrom";
        dtpSalesFrom.Size = new Size(112, 23);
        dtpSalesFrom.TabIndex = 1;

        // lblSalesTo
        lblSalesTo.AutoSize = true;
        lblSalesTo.Location = new Point(240, 17);
        lblSalesTo.Name = "lblSalesTo";
        lblSalesTo.Size = new Size(88, 15);
        lblSalesTo.TabIndex = 2;
        lblSalesTo.Text = "To (inclusive):";

        // dtpSalesTo
        dtpSalesTo.Format = DateTimePickerFormat.Short;
        dtpSalesTo.Location = new Point(332, 13);
        dtpSalesTo.Name = "dtpSalesTo";
        dtpSalesTo.Size = new Size(112, 23);
        dtpSalesTo.TabIndex = 3;

        // btnRunSalesReport
        btnRunSalesReport.Location = new Point(456, 11);
        btnRunSalesReport.Name = "btnRunSalesReport";
        btnRunSalesReport.Size = new Size(96, 28);
        btnRunSalesReport.TabIndex = 4;
        btnRunSalesReport.Text = "Run Report";
        btnRunSalesReport.UseVisualStyleBackColor = true;
        btnRunSalesReport.Click += BtnRunSalesReport_Click;

        // btnSalesToday
        btnSalesToday.Location = new Point(574, 11);
        btnSalesToday.Name = "btnSalesToday";
        btnSalesToday.Size = new Size(66, 28);
        btnSalesToday.TabIndex = 5;
        btnSalesToday.Text = "Today";
        btnSalesToday.UseVisualStyleBackColor = true;
        btnSalesToday.Click += BtnSalesToday_Click;

        // btnSales7Days
        btnSales7Days.Location = new Point(646, 11);
        btnSales7Days.Name = "btnSales7Days";
        btnSales7Days.Size = new Size(86, 28);
        btnSales7Days.TabIndex = 6;
        btnSales7Days.Text = "Last 7 Days";
        btnSales7Days.UseVisualStyleBackColor = true;
        btnSales7Days.Click += BtnSales7Days_Click;

        // btnSalesThisMonth
        btnSalesThisMonth.Location = new Point(738, 11);
        btnSalesThisMonth.Name = "btnSalesThisMonth";
        btnSalesThisMonth.Size = new Size(86, 28);
        btnSalesThisMonth.TabIndex = 7;
        btnSalesThisMonth.Text = "This Month";
        btnSalesThisMonth.UseVisualStyleBackColor = true;
        btnSalesThisMonth.Click += BtnSalesThisMonth_Click;

        // btnSales30Days
        btnSales30Days.Location = new Point(830, 11);
        btnSales30Days.Name = "btnSales30Days";
        btnSales30Days.Size = new Size(94, 28);
        btnSales30Days.TabIndex = 8;
        btnSales30Days.Text = "Last 30 Days";
        btnSales30Days.UseVisualStyleBackColor = true;
        btnSales30Days.Click += BtnSales30Days_Click;

        // pnlSalesTotals
        pnlSalesTotals.BackColor = Color.FromArgb(241, 245, 249);
        pnlSalesTotals.BorderStyle = BorderStyle.FixedSingle;
        pnlSalesTotals.Controls.Add(lblSalesTotalsText);
        pnlSalesTotals.Dock = DockStyle.Top;
        pnlSalesTotals.Location = new Point(8, 60);
        pnlSalesTotals.Name = "pnlSalesTotals";
        pnlSalesTotals.Size = new Size(976, 40);
        pnlSalesTotals.TabIndex = 1;

        // lblSalesTotalsText
        lblSalesTotalsText.AutoSize = true;
        lblSalesTotalsText.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblSalesTotalsText.Location = new Point(12, 11);
        lblSalesTotalsText.Name = "lblSalesTotalsText";
        lblSalesTotalsText.Size = new Size(460, 17);
        lblSalesTotalsText.TabIndex = 0;
        lblSalesTotalsText.Text = "Sales: 0  |  Gross Sales: $0.00  |  Store Commission: $0.00  |  Seller Earnings: $0.00";

        // pnlSalesGridHost
        pnlSalesGridHost.Controls.Add(lblNoSalesReport);
        pnlSalesGridHost.Controls.Add(gridSalesReport);
        pnlSalesGridHost.Dock = DockStyle.Fill;
        pnlSalesGridHost.Location = new Point(8, 100);
        pnlSalesGridHost.Name = "pnlSalesGridHost";
        pnlSalesGridHost.Padding = new Padding(0, 8, 0, 0);
        pnlSalesGridHost.Size = new Size(976, 494);
        pnlSalesGridHost.TabIndex = 2;

        // gridSalesReport
        gridSalesReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridSalesReport.Dock = DockStyle.Fill;
        gridSalesReport.Location = new Point(0, 8);
        gridSalesReport.Name = "gridSalesReport";
        gridSalesReport.Size = new Size(976, 486);
        gridSalesReport.TabIndex = 0;

        // lblNoSalesReport
        lblNoSalesReport.BackColor = Color.White;
        lblNoSalesReport.Dock = DockStyle.Fill;
        lblNoSalesReport.ForeColor = SystemColors.GrayText;
        lblNoSalesReport.Location = new Point(0, 8);
        lblNoSalesReport.Name = "lblNoSalesReport";
        lblNoSalesReport.Size = new Size(976, 486);
        lblNoSalesReport.TabIndex = 1;
        lblNoSalesReport.Text = "No sales were found in the selected date range.";
        lblNoSalesReport.TextAlign = ContentAlignment.MiddleCenter;
        lblNoSalesReport.Visible = false;

        // ===== Tab 2: Outstanding Balances =====
        tabBalances.BackColor = Color.FromArgb(248, 250, 252);
        tabBalances.Controls.Add(splitBalances);
        tabBalances.Controls.Add(pnlBalancesHeader);
        tabBalances.Location = new Point(4, 24);
        tabBalances.Name = "tabBalances";
        tabBalances.Padding = new Padding(8);
        tabBalances.Size = new Size(992, 602);
        tabBalances.TabIndex = 1;
        tabBalances.Text = "Outstanding Balances";

        // pnlBalancesHeader
        pnlBalancesHeader.BackColor = Color.White;
        pnlBalancesHeader.BorderStyle = BorderStyle.FixedSingle;
        pnlBalancesHeader.Controls.Add(btnRefreshBalances);
        pnlBalancesHeader.Controls.Add(chkFilterUnpaidBySeller);
        pnlBalancesHeader.Controls.Add(lblBalancesTotals);
        pnlBalancesHeader.Dock = DockStyle.Top;
        pnlBalancesHeader.Location = new Point(8, 8);
        pnlBalancesHeader.Name = "pnlBalancesHeader";
        pnlBalancesHeader.Size = new Size(976, 48);
        pnlBalancesHeader.TabIndex = 0;

        // lblBalancesTotals
        lblBalancesTotals.AutoSize = true;
        lblBalancesTotals.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
        lblBalancesTotals.ForeColor = Color.FromArgb(180, 83, 9);
        lblBalancesTotals.Location = new Point(12, 14);
        lblBalancesTotals.Name = "lblBalancesTotals";
        lblBalancesTotals.Size = new Size(340, 19);
        lblBalancesTotals.TabIndex = 0;
        lblBalancesTotals.Text = "Total Owed to Sellers: $0.00 (0 sellers, 0 unpaid sales)";

        // chkFilterUnpaidBySeller
        chkFilterUnpaidBySeller.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        chkFilterUnpaidBySeller.AutoSize = true;
        chkFilterUnpaidBySeller.Location = new Point(666, 15);
        chkFilterUnpaidBySeller.Name = "chkFilterUnpaidBySeller";
        chkFilterUnpaidBySeller.Size = new Size(202, 19);
        chkFilterUnpaidBySeller.TabIndex = 1;
        chkFilterUnpaidBySeller.Text = "Show unpaid sales for selected seller";
        chkFilterUnpaidBySeller.UseVisualStyleBackColor = true;
        chkFilterUnpaidBySeller.CheckedChanged += ChkFilterUnpaidBySeller_CheckedChanged;

        // btnRefreshBalances
        btnRefreshBalances.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshBalances.Location = new Point(878, 10);
        btnRefreshBalances.Name = "btnRefreshBalances";
        btnRefreshBalances.Size = new Size(86, 28);
        btnRefreshBalances.TabIndex = 2;
        btnRefreshBalances.Text = "Refresh";
        btnRefreshBalances.UseVisualStyleBackColor = true;
        btnRefreshBalances.Click += BtnRefreshBalances_Click;

        // splitBalances
        splitBalances.Dock = DockStyle.Fill;
        splitBalances.Location = new Point(8, 56);
        splitBalances.Name = "splitBalances";
        splitBalances.Orientation = Orientation.Horizontal;
        splitBalances.Panel1MinSize = 150;
        splitBalances.Panel2MinSize = 160;
        splitBalances.Size = new Size(976, 538);
        splitBalances.SplitterDistance = 240;
        splitBalances.SplitterWidth = 6;
        splitBalances.TabIndex = 1;

        // splitBalances.Panel1
        splitBalances.Panel1.Controls.Add(grpBalancesBySeller);
        splitBalances.Panel1.Padding = new Padding(0, 8, 0, 0);

        // grpBalancesBySeller
        grpBalancesBySeller.Controls.Add(lblNoBalancesSellers);
        grpBalancesBySeller.Controls.Add(gridBalancesSellers);
        grpBalancesBySeller.Dock = DockStyle.Fill;
        grpBalancesBySeller.Location = new Point(0, 8);
        grpBalancesBySeller.Name = "grpBalancesBySeller";
        grpBalancesBySeller.Padding = new Padding(8);
        grpBalancesBySeller.Size = new Size(976, 232);
        grpBalancesBySeller.TabIndex = 0;
        grpBalancesBySeller.TabStop = false;
        grpBalancesBySeller.Text = "Breakdown by Seller (Including Inactive Sellers)";

        // gridBalancesSellers
        gridBalancesSellers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridBalancesSellers.Dock = DockStyle.Fill;
        gridBalancesSellers.Location = new Point(8, 24);
        gridBalancesSellers.Name = "gridBalancesSellers";
        gridBalancesSellers.Size = new Size(960, 200);
        gridBalancesSellers.TabIndex = 0;
        gridBalancesSellers.SelectionChanged += GridBalancesSellers_SelectionChanged;

        // lblNoBalancesSellers
        lblNoBalancesSellers.BackColor = Color.White;
        lblNoBalancesSellers.Dock = DockStyle.Fill;
        lblNoBalancesSellers.ForeColor = SystemColors.GrayText;
        lblNoBalancesSellers.Location = new Point(8, 24);
        lblNoBalancesSellers.Name = "lblNoBalancesSellers";
        lblNoBalancesSellers.Size = new Size(960, 200);
        lblNoBalancesSellers.TabIndex = 1;
        lblNoBalancesSellers.Text = "There are no outstanding balances owed to sellers.";
        lblNoBalancesSellers.TextAlign = ContentAlignment.MiddleCenter;
        lblNoBalancesSellers.Visible = false;

        // splitBalances.Panel2
        splitBalances.Panel2.Controls.Add(grpBalancesBySale);

        // grpBalancesBySale
        grpBalancesBySale.Controls.Add(lblNoBalancesSales);
        grpBalancesBySale.Controls.Add(gridBalancesSales);
        grpBalancesBySale.Dock = DockStyle.Fill;
        grpBalancesBySale.Location = new Point(0, 0);
        grpBalancesBySale.Name = "grpBalancesBySale";
        grpBalancesBySale.Padding = new Padding(8);
        grpBalancesBySale.Size = new Size(976, 292);
        grpBalancesBySale.TabIndex = 0;
        grpBalancesBySale.TabStop = false;
        grpBalancesBySale.Text = "Breakdown by Unpaid Sale";

        // gridBalancesSales
        gridBalancesSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridBalancesSales.Dock = DockStyle.Fill;
        gridBalancesSales.Location = new Point(8, 24);
        gridBalancesSales.Name = "gridBalancesSales";
        gridBalancesSales.Size = new Size(960, 260);
        gridBalancesSales.TabIndex = 0;

        // lblNoBalancesSales
        lblNoBalancesSales.BackColor = Color.White;
        lblNoBalancesSales.Dock = DockStyle.Fill;
        lblNoBalancesSales.ForeColor = SystemColors.GrayText;
        lblNoBalancesSales.Location = new Point(8, 24);
        lblNoBalancesSales.Name = "lblNoBalancesSales";
        lblNoBalancesSales.Size = new Size(960, 260);
        lblNoBalancesSales.TabIndex = 1;
        lblNoBalancesSales.Text = "There are no unpaid sales.";
        lblNoBalancesSales.TextAlign = ContentAlignment.MiddleCenter;
        lblNoBalancesSales.Visible = false;

        // ===== Tab 3: Payout History =====
        tabPayoutHistory.BackColor = Color.FromArgb(248, 250, 252);
        tabPayoutHistory.Controls.Add(splitPayoutReport);
        tabPayoutHistory.Controls.Add(pnlPayoutTotals);
        tabPayoutHistory.Controls.Add(pnlPayoutControls);
        tabPayoutHistory.Location = new Point(4, 24);
        tabPayoutHistory.Name = "tabPayoutHistory";
        tabPayoutHistory.Padding = new Padding(8);
        tabPayoutHistory.Size = new Size(992, 602);
        tabPayoutHistory.TabIndex = 2;
        tabPayoutHistory.Text = "Payout History";

        // pnlPayoutControls
        pnlPayoutControls.BackColor = Color.White;
        pnlPayoutControls.BorderStyle = BorderStyle.FixedSingle;
        pnlPayoutControls.Controls.Add(btnRunPayoutReport);
        pnlPayoutControls.Controls.Add(cmbPayoutSeller);
        pnlPayoutControls.Controls.Add(lblPayoutSeller);
        pnlPayoutControls.Controls.Add(dtpPayoutTo);
        pnlPayoutControls.Controls.Add(lblPayoutTo);
        pnlPayoutControls.Controls.Add(dtpPayoutFrom);
        pnlPayoutControls.Controls.Add(lblPayoutFrom);
        pnlPayoutControls.Dock = DockStyle.Top;
        pnlPayoutControls.Location = new Point(8, 8);
        pnlPayoutControls.Name = "pnlPayoutControls";
        pnlPayoutControls.Size = new Size(976, 52);
        pnlPayoutControls.TabIndex = 0;

        // lblPayoutFrom
        lblPayoutFrom.AutoSize = true;
        lblPayoutFrom.Location = new Point(12, 17);
        lblPayoutFrom.Name = "lblPayoutFrom";
        lblPayoutFrom.Size = new Size(102, 15);
        lblPayoutFrom.TabIndex = 0;
        lblPayoutFrom.Text = "From (local date):";

        // dtpPayoutFrom
        dtpPayoutFrom.Format = DateTimePickerFormat.Short;
        dtpPayoutFrom.Location = new Point(118, 13);
        dtpPayoutFrom.Name = "dtpPayoutFrom";
        dtpPayoutFrom.Size = new Size(112, 23);
        dtpPayoutFrom.TabIndex = 1;

        // lblPayoutTo
        lblPayoutTo.AutoSize = true;
        lblPayoutTo.Location = new Point(240, 17);
        lblPayoutTo.Name = "lblPayoutTo";
        lblPayoutTo.Size = new Size(88, 15);
        lblPayoutTo.TabIndex = 2;
        lblPayoutTo.Text = "To (inclusive):";

        // dtpPayoutTo
        dtpPayoutTo.Format = DateTimePickerFormat.Short;
        dtpPayoutTo.Location = new Point(332, 13);
        dtpPayoutTo.Name = "dtpPayoutTo";
        dtpPayoutTo.Size = new Size(112, 23);
        dtpPayoutTo.TabIndex = 3;

        // lblPayoutSeller
        lblPayoutSeller.AutoSize = true;
        lblPayoutSeller.Location = new Point(458, 17);
        lblPayoutSeller.Name = "lblPayoutSeller";
        lblPayoutSeller.Size = new Size(38, 15);
        lblPayoutSeller.TabIndex = 4;
        lblPayoutSeller.Text = "Seller:";

        // cmbPayoutSeller
        cmbPayoutSeller.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPayoutSeller.FormattingEnabled = true;
        cmbPayoutSeller.Location = new Point(502, 13);
        cmbPayoutSeller.Name = "cmbPayoutSeller";
        cmbPayoutSeller.Size = new Size(205, 23);
        cmbPayoutSeller.TabIndex = 5;

        // btnRunPayoutReport
        btnRunPayoutReport.Location = new Point(720, 11);
        btnRunPayoutReport.Name = "btnRunPayoutReport";
        btnRunPayoutReport.Size = new Size(96, 28);
        btnRunPayoutReport.TabIndex = 6;
        btnRunPayoutReport.Text = "Run Report";
        btnRunPayoutReport.UseVisualStyleBackColor = true;
        btnRunPayoutReport.Click += BtnRunPayoutReport_Click;

        // pnlPayoutTotals
        pnlPayoutTotals.BackColor = Color.FromArgb(241, 245, 249);
        pnlPayoutTotals.BorderStyle = BorderStyle.FixedSingle;
        pnlPayoutTotals.Controls.Add(lblPayoutTotalsText);
        pnlPayoutTotals.Dock = DockStyle.Top;
        pnlPayoutTotals.Location = new Point(8, 60);
        pnlPayoutTotals.Name = "pnlPayoutTotals";
        pnlPayoutTotals.Size = new Size(976, 40);
        pnlPayoutTotals.TabIndex = 1;

        // lblPayoutTotalsText
        lblPayoutTotalsText.AutoSize = true;
        lblPayoutTotalsText.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblPayoutTotalsText.Location = new Point(12, 11);
        lblPayoutTotalsText.Name = "lblPayoutTotalsText";
        lblPayoutTotalsText.Size = new Size(240, 17);
        lblPayoutTotalsText.TabIndex = 0;
        lblPayoutTotalsText.Text = "Payouts: 0  |  Total Paid: $0.00";

        // splitPayoutReport
        splitPayoutReport.Dock = DockStyle.Fill;
        splitPayoutReport.Location = new Point(8, 100);
        splitPayoutReport.Name = "splitPayoutReport";
        splitPayoutReport.Orientation = Orientation.Horizontal;
        splitPayoutReport.Panel1MinSize = 150;
        splitPayoutReport.Panel2MinSize = 140;
        splitPayoutReport.Size = new Size(976, 494);
        splitPayoutReport.SplitterDistance = 265;
        splitPayoutReport.SplitterWidth = 6;
        splitPayoutReport.TabIndex = 2;

        // splitPayoutReport.Panel1
        splitPayoutReport.Panel1.Controls.Add(grpPayoutReportList);
        splitPayoutReport.Panel1.Padding = new Padding(0, 8, 0, 0);

        // grpPayoutReportList
        grpPayoutReportList.Controls.Add(lblNoPayoutReport);
        grpPayoutReportList.Controls.Add(gridPayoutReport);
        grpPayoutReportList.Dock = DockStyle.Fill;
        grpPayoutReportList.Location = new Point(0, 8);
        grpPayoutReportList.Name = "grpPayoutReportList";
        grpPayoutReportList.Padding = new Padding(8);
        grpPayoutReportList.Size = new Size(976, 257);
        grpPayoutReportList.TabIndex = 0;
        grpPayoutReportList.TabStop = false;
        grpPayoutReportList.Text = "Payouts in Date Range";

        // gridPayoutReport
        gridPayoutReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridPayoutReport.Dock = DockStyle.Fill;
        gridPayoutReport.Location = new Point(8, 24);
        gridPayoutReport.Name = "gridPayoutReport";
        gridPayoutReport.Size = new Size(960, 225);
        gridPayoutReport.TabIndex = 0;
        gridPayoutReport.SelectionChanged += GridPayoutReport_SelectionChanged;

        // lblNoPayoutReport
        lblNoPayoutReport.BackColor = Color.White;
        lblNoPayoutReport.Dock = DockStyle.Fill;
        lblNoPayoutReport.ForeColor = SystemColors.GrayText;
        lblNoPayoutReport.Location = new Point(8, 24);
        lblNoPayoutReport.Name = "lblNoPayoutReport";
        lblNoPayoutReport.Size = new Size(960, 225);
        lblNoPayoutReport.TabIndex = 1;
        lblNoPayoutReport.Text = "No payouts were found in the selected date range.";
        lblNoPayoutReport.TextAlign = ContentAlignment.MiddleCenter;
        lblNoPayoutReport.Visible = false;

        // splitPayoutReport.Panel2
        splitPayoutReport.Panel2.Controls.Add(grpPayoutIncludedSales);

        // grpPayoutIncludedSales
        grpPayoutIncludedSales.Controls.Add(lblNoPayoutIncluded);
        grpPayoutIncludedSales.Controls.Add(gridPayoutIncludedSales);
        grpPayoutIncludedSales.Dock = DockStyle.Fill;
        grpPayoutIncludedSales.Location = new Point(0, 0);
        grpPayoutIncludedSales.Name = "grpPayoutIncludedSales";
        grpPayoutIncludedSales.Padding = new Padding(8);
        grpPayoutIncludedSales.Size = new Size(976, 223);
        grpPayoutIncludedSales.TabIndex = 0;
        grpPayoutIncludedSales.TabStop = false;
        grpPayoutIncludedSales.Text = "Included Sales for Selected Payout";

        // gridPayoutIncludedSales
        gridPayoutIncludedSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridPayoutIncludedSales.Dock = DockStyle.Fill;
        gridPayoutIncludedSales.Location = new Point(8, 24);
        gridPayoutIncludedSales.Name = "gridPayoutIncludedSales";
        gridPayoutIncludedSales.Size = new Size(960, 191);
        gridPayoutIncludedSales.TabIndex = 0;

        // lblNoPayoutIncluded
        lblNoPayoutIncluded.BackColor = Color.White;
        lblNoPayoutIncluded.Dock = DockStyle.Fill;
        lblNoPayoutIncluded.ForeColor = SystemColors.GrayText;
        lblNoPayoutIncluded.Location = new Point(8, 24);
        lblNoPayoutIncluded.Name = "lblNoPayoutIncluded";
        lblNoPayoutIncluded.Size = new Size(960, 191);
        lblNoPayoutIncluded.TabIndex = 1;
        lblNoPayoutIncluded.Text = "Select a payout above to view its included sales.";
        lblNoPayoutIncluded.TextAlign = ContentAlignment.MiddleCenter;
        lblNoPayoutIncluded.Visible = false;

        // ReportsView
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        Controls.Add(tabReports);
        Name = "ReportsView";
        Size = new Size(1000, 630);
        tabReports.ResumeLayout(false);
        tabSalesSummary.ResumeLayout(false);
        pnlSalesGridHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridSalesReport).EndInit();
        pnlSalesTotals.ResumeLayout(false);
        pnlSalesTotals.PerformLayout();
        pnlSalesControls.ResumeLayout(false);
        pnlSalesControls.PerformLayout();
        tabBalances.ResumeLayout(false);
        splitBalances.Panel1.ResumeLayout(false);
        splitBalances.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitBalances).EndInit();
        splitBalances.ResumeLayout(false);
        grpBalancesBySeller.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridBalancesSellers).EndInit();
        grpBalancesBySale.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridBalancesSales).EndInit();
        pnlBalancesHeader.ResumeLayout(false);
        pnlBalancesHeader.PerformLayout();
        tabPayoutHistory.ResumeLayout(false);
        splitPayoutReport.Panel1.ResumeLayout(false);
        splitPayoutReport.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitPayoutReport).EndInit();
        splitPayoutReport.ResumeLayout(false);
        grpPayoutReportList.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPayoutReport).EndInit();
        grpPayoutIncludedSales.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPayoutIncludedSales).EndInit();
        pnlPayoutTotals.ResumeLayout(false);
        pnlPayoutTotals.PerformLayout();
        pnlPayoutControls.ResumeLayout(false);
        pnlPayoutControls.PerformLayout();
        ResumeLayout(false);
    }
}
