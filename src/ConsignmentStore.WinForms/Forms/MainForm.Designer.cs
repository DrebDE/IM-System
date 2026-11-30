namespace ConsignmentStore.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip = null!;
    private ToolStripMenuItem fileToolStripMenuItem = null!;
    private ToolStripMenuItem refreshToolStripMenuItem = null!;
    private ToolStripSeparator fileSeparator = null!;
    private ToolStripMenuItem exitToolStripMenuItem = null!;
    private ToolStripMenuItem navigateToolStripMenuItem = null!;
    private ToolStripMenuItem dashboardToolStripMenuItem = null!;
    private ToolStripMenuItem sellersToolStripMenuItem = null!;
    private ToolStripMenuItem inventoryToolStripMenuItem = null!;
    private ToolStripMenuItem salesToolStripMenuItem = null!;
    private ToolStripMenuItem payoutsToolStripMenuItem = null!;
    private ToolStripMenuItem reportsToolStripMenuItem = null!;
    private ToolStripMenuItem helpToolStripMenuItem = null!;
    private ToolStripMenuItem aboutToolStripMenuItem = null!;
    private Panel pnlNav = null!;
    private Button btnNavDashboard = null!;
    private Button btnNavSellers = null!;
    private Button btnNavInventory = null!;
    private Button btnNavSales = null!;
    private Button btnNavPayouts = null!;
    private Button btnNavReports = null!;
    private Label lblDbNotice = null!;
    private Button btnNavAbout = null!;
    private Panel pnlContent = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatusMessage = null!;
    private ToolStripStatusLabel lblStatusDb = null!;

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
        menuStrip = new MenuStrip();
        fileToolStripMenuItem = new ToolStripMenuItem();
        refreshToolStripMenuItem = new ToolStripMenuItem();
        fileSeparator = new ToolStripSeparator();
        exitToolStripMenuItem = new ToolStripMenuItem();
        navigateToolStripMenuItem = new ToolStripMenuItem();
        dashboardToolStripMenuItem = new ToolStripMenuItem();
        sellersToolStripMenuItem = new ToolStripMenuItem();
        inventoryToolStripMenuItem = new ToolStripMenuItem();
        salesToolStripMenuItem = new ToolStripMenuItem();
        payoutsToolStripMenuItem = new ToolStripMenuItem();
        reportsToolStripMenuItem = new ToolStripMenuItem();
        helpToolStripMenuItem = new ToolStripMenuItem();
        aboutToolStripMenuItem = new ToolStripMenuItem();
        pnlNav = new Panel();
        btnNavAbout = new Button();
        lblDbNotice = new Label();
        btnNavReports = new Button();
        btnNavPayouts = new Button();
        btnNavSales = new Button();
        btnNavInventory = new Button();
        btnNavSellers = new Button();
        btnNavDashboard = new Button();
        pnlContent = new Panel();
        statusStrip = new StatusStrip();
        lblStatusMessage = new ToolStripStatusLabel();
        lblStatusDb = new ToolStripStatusLabel();
        menuStrip.SuspendLayout();
        pnlNav.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // menuStrip
        menuStrip.Items.AddRange(new ToolStripItem[]
        {
            fileToolStripMenuItem,
            navigateToolStripMenuItem,
            helpToolStripMenuItem,
        });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1120, 24);
        menuStrip.TabIndex = 0;
        menuStrip.Text = "Main Menu";

        // fileToolStripMenuItem
        fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
        {
            refreshToolStripMenuItem,
            fileSeparator,
            exitToolStripMenuItem,
        });
        fileToolStripMenuItem.Name = "fileToolStripMenuItem";
        fileToolStripMenuItem.Size = new Size(37, 20);
        fileToolStripMenuItem.Text = "&File";

        // refreshToolStripMenuItem
        refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
        refreshToolStripMenuItem.ShortcutKeys = Keys.F5;
        refreshToolStripMenuItem.Size = new Size(155, 22);
        refreshToolStripMenuItem.Text = "&Refresh Screen";
        refreshToolStripMenuItem.Click += RefreshToolStripMenuItem_Click;

        // fileSeparator
        fileSeparator.Name = "fileSeparator";
        fileSeparator.Size = new Size(152, 6);

        // exitToolStripMenuItem
        exitToolStripMenuItem.Name = "exitToolStripMenuItem";
        exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
        exitToolStripMenuItem.Size = new Size(155, 22);
        exitToolStripMenuItem.Text = "E&xit";
        exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;

        // navigateToolStripMenuItem
        navigateToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
        {
            dashboardToolStripMenuItem,
            sellersToolStripMenuItem,
            inventoryToolStripMenuItem,
            salesToolStripMenuItem,
            payoutsToolStripMenuItem,
            reportsToolStripMenuItem,
        });
        navigateToolStripMenuItem.Name = "navigateToolStripMenuItem";
        navigateToolStripMenuItem.Size = new Size(67, 20);
        navigateToolStripMenuItem.Text = "&Navigate";

        // dashboardToolStripMenuItem
        dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
        dashboardToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D1;
        dashboardToolStripMenuItem.Size = new Size(180, 22);
        dashboardToolStripMenuItem.Text = "&Dashboard";
        dashboardToolStripMenuItem.Click += NavDashboard_Click;

        // sellersToolStripMenuItem
        sellersToolStripMenuItem.Name = "sellersToolStripMenuItem";
        sellersToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D2;
        sellersToolStripMenuItem.Size = new Size(180, 22);
        sellersToolStripMenuItem.Text = "&Sellers";
        sellersToolStripMenuItem.Click += NavSellers_Click;

        // inventoryToolStripMenuItem
        inventoryToolStripMenuItem.Name = "inventoryToolStripMenuItem";
        inventoryToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D3;
        inventoryToolStripMenuItem.Size = new Size(180, 22);
        inventoryToolStripMenuItem.Text = "&Inventory";
        inventoryToolStripMenuItem.Click += NavInventory_Click;

        // salesToolStripMenuItem
        salesToolStripMenuItem.Name = "salesToolStripMenuItem";
        salesToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D4;
        salesToolStripMenuItem.Size = new Size(180, 22);
        salesToolStripMenuItem.Text = "Sa&les";
        salesToolStripMenuItem.Click += NavSales_Click;

        // payoutsToolStripMenuItem
        payoutsToolStripMenuItem.Name = "payoutsToolStripMenuItem";
        payoutsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D5;
        payoutsToolStripMenuItem.Size = new Size(180, 22);
        payoutsToolStripMenuItem.Text = "&Payouts";
        payoutsToolStripMenuItem.Click += NavPayouts_Click;

        // reportsToolStripMenuItem
        reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
        reportsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D6;
        reportsToolStripMenuItem.Size = new Size(180, 22);
        reportsToolStripMenuItem.Text = "&Reports";
        reportsToolStripMenuItem.Click += NavReports_Click;

        // helpToolStripMenuItem
        helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[]
        {
            aboutToolStripMenuItem,
        });
        helpToolStripMenuItem.Name = "helpToolStripMenuItem";
        helpToolStripMenuItem.Size = new Size(44, 20);
        helpToolStripMenuItem.Text = "&Help";

        // aboutToolStripMenuItem
        aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
        aboutToolStripMenuItem.Size = new Size(210, 22);
        aboutToolStripMenuItem.Text = "&About / Database Path...";
        aboutToolStripMenuItem.Click += AboutToolStripMenuItem_Click;

        // pnlNav
        pnlNav.BorderStyle = BorderStyle.FixedSingle;
        pnlNav.Controls.Add(btnNavAbout);
        pnlNav.Controls.Add(lblDbNotice);
        pnlNav.Controls.Add(btnNavReports);
        pnlNav.Controls.Add(btnNavPayouts);
        pnlNav.Controls.Add(btnNavSales);
        pnlNav.Controls.Add(btnNavInventory);
        pnlNav.Controls.Add(btnNavSellers);
        pnlNav.Controls.Add(btnNavDashboard);
        pnlNav.Dock = DockStyle.Top;
        pnlNav.Location = new Point(0, 24);
        pnlNav.Name = "pnlNav";
        pnlNav.Size = new Size(1120, 42);
        pnlNav.TabIndex = 1;

        // btnNavDashboard
        btnNavDashboard.Location = new Point(8, 6);
        btnNavDashboard.Name = "btnNavDashboard";
        btnNavDashboard.Size = new Size(92, 28);
        btnNavDashboard.TabIndex = 0;
        btnNavDashboard.Text = "Dashboard";
        btnNavDashboard.UseVisualStyleBackColor = true;
        btnNavDashboard.Click += NavDashboard_Click;

        // btnNavSellers
        btnNavSellers.Location = new Point(106, 6);
        btnNavSellers.Name = "btnNavSellers";
        btnNavSellers.Size = new Size(92, 28);
        btnNavSellers.TabIndex = 1;
        btnNavSellers.Text = "Sellers";
        btnNavSellers.UseVisualStyleBackColor = true;
        btnNavSellers.Click += NavSellers_Click;

        // btnNavInventory
        btnNavInventory.Location = new Point(204, 6);
        btnNavInventory.Name = "btnNavInventory";
        btnNavInventory.Size = new Size(92, 28);
        btnNavInventory.TabIndex = 2;
        btnNavInventory.Text = "Inventory";
        btnNavInventory.UseVisualStyleBackColor = true;
        btnNavInventory.Click += NavInventory_Click;

        // btnNavSales
        btnNavSales.Location = new Point(302, 6);
        btnNavSales.Name = "btnNavSales";
        btnNavSales.Size = new Size(92, 28);
        btnNavSales.TabIndex = 3;
        btnNavSales.Text = "Sales";
        btnNavSales.UseVisualStyleBackColor = true;
        btnNavSales.Click += NavSales_Click;

        // btnNavPayouts
        btnNavPayouts.Location = new Point(400, 6);
        btnNavPayouts.Name = "btnNavPayouts";
        btnNavPayouts.Size = new Size(92, 28);
        btnNavPayouts.TabIndex = 4;
        btnNavPayouts.Text = "Payouts";
        btnNavPayouts.UseVisualStyleBackColor = true;
        btnNavPayouts.Click += NavPayouts_Click;

        // btnNavReports
        btnNavReports.Location = new Point(498, 6);
        btnNavReports.Name = "btnNavReports";
        btnNavReports.Size = new Size(92, 28);
        btnNavReports.TabIndex = 5;
        btnNavReports.Text = "Reports";
        btnNavReports.UseVisualStyleBackColor = true;
        btnNavReports.Click += NavReports_Click;

        // lblDbNotice
        lblDbNotice.AutoSize = true;
        lblDbNotice.Location = new Point(606, 13);
        lblDbNotice.Name = "lblDbNotice";
        lblDbNotice.Size = new Size(0, 15);
        lblDbNotice.TabIndex = 6;
        lblDbNotice.Visible = false;

        // btnNavAbout
        btnNavAbout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNavAbout.Location = new Point(1024, 6);
        btnNavAbout.Name = "btnNavAbout";
        btnNavAbout.Size = new Size(86, 28);
        btnNavAbout.TabIndex = 7;
        btnNavAbout.Text = "About...";
        btnNavAbout.UseVisualStyleBackColor = true;
        btnNavAbout.Click += AboutToolStripMenuItem_Click;

        // pnlContent
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 66);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(8);
        pnlContent.Size = new Size(1120, 632);
        pnlContent.TabIndex = 2;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[]
        {
            lblStatusMessage,
            lblStatusDb,
        });
        statusStrip.Location = new Point(0, 698);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1120, 22);
        statusStrip.TabIndex = 3;
        statusStrip.Text = "Status Strip";

        // lblStatusMessage
        lblStatusMessage.Name = "lblStatusMessage";
        lblStatusMessage.Size = new Size(960, 17);
        lblStatusMessage.Spring = true;
        lblStatusMessage.Text = "Ready";
        lblStatusMessage.TextAlign = ContentAlignment.MiddleLeft;

        // lblStatusDb
        lblStatusDb.Name = "lblStatusDb";
        lblStatusDb.Size = new Size(145, 17);
        lblStatusDb.Text = "Database: consignment.db";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 720);
        Controls.Add(pnlContent);
        Controls.Add(pnlNav);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(960, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consignment Store Sales and Payout System";
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        pnlNav.ResumeLayout(false);
        pnlNav.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
