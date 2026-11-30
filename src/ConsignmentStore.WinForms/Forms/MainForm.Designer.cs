namespace ConsignmentStore.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip;
    private ToolStripMenuItem fileToolStripMenuItem;
    private ToolStripMenuItem refreshToolStripMenuItem;
    private ToolStripSeparator fileSeparator;
    private ToolStripMenuItem exitToolStripMenuItem;
    private ToolStripMenuItem navigateToolStripMenuItem;
    private ToolStripMenuItem dashboardToolStripMenuItem;
    private ToolStripMenuItem sellersToolStripMenuItem;
    private ToolStripMenuItem inventoryToolStripMenuItem;
    private ToolStripMenuItem salesToolStripMenuItem;
    private ToolStripMenuItem payoutsToolStripMenuItem;
    private ToolStripMenuItem reportsToolStripMenuItem;
    private ToolStripMenuItem helpToolStripMenuItem;
    private ToolStripMenuItem aboutToolStripMenuItem;
    private TabControl tabMain;
    private TabPage tabDashboard;
    private TabPage tabSellers;
    private TabPage tabInventory;
    private TabPage tabSales;
    private TabPage tabPayouts;
    private TabPage tabReports;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatusMessage;
    private ToolStripStatusLabel lblStatusDb;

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
        tabMain = new TabControl();
        tabDashboard = new TabPage();
        tabSellers = new TabPage();
        tabInventory = new TabPage();
        tabSales = new TabPage();
        tabPayouts = new TabPage();
        tabReports = new TabPage();
        statusStrip = new StatusStrip();
        lblStatusMessage = new ToolStripStatusLabel();
        lblStatusDb = new ToolStripStatusLabel();
        menuStrip.SuspendLayout();
        tabMain.SuspendLayout();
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
        menuStrip.Size = new Size(1160, 24);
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
        refreshToolStripMenuItem.Size = new Size(165, 22);
        refreshToolStripMenuItem.Text = "&Refresh Screen";
        refreshToolStripMenuItem.Click += RefreshToolStripMenuItem_Click;

        // fileSeparator
        fileSeparator.Name = "fileSeparator";
        fileSeparator.Size = new Size(162, 6);

        // exitToolStripMenuItem
        exitToolStripMenuItem.Name = "exitToolStripMenuItem";
        exitToolStripMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
        exitToolStripMenuItem.Size = new Size(165, 22);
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
        aboutToolStripMenuItem.Size = new Size(215, 22);
        aboutToolStripMenuItem.Text = "&About / Database Path...";
        aboutToolStripMenuItem.Click += AboutToolStripMenuItem_Click;

        // tabMain
        tabMain.Controls.Add(tabDashboard);
        tabMain.Controls.Add(tabSellers);
        tabMain.Controls.Add(tabInventory);
        tabMain.Controls.Add(tabSales);
        tabMain.Controls.Add(tabPayouts);
        tabMain.Controls.Add(tabReports);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 24);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1160, 674);
        tabMain.TabIndex = 1;
        tabMain.SelectedIndexChanged += TabMain_SelectedIndexChanged;

        // tabDashboard
        tabDashboard.Location = new Point(4, 24);
        tabDashboard.Name = "tabDashboard";
        tabDashboard.Padding = new Padding(8);
        tabDashboard.Size = new Size(1152, 646);
        tabDashboard.TabIndex = 0;
        tabDashboard.Text = "Dashboard";
        tabDashboard.UseVisualStyleBackColor = true;

        // tabSellers
        tabSellers.Location = new Point(4, 24);
        tabSellers.Name = "tabSellers";
        tabSellers.Padding = new Padding(8);
        tabSellers.Size = new Size(1152, 646);
        tabSellers.TabIndex = 1;
        tabSellers.Text = "Sellers";
        tabSellers.UseVisualStyleBackColor = true;

        // tabInventory
        tabInventory.Location = new Point(4, 24);
        tabInventory.Name = "tabInventory";
        tabInventory.Padding = new Padding(8);
        tabInventory.Size = new Size(1152, 646);
        tabInventory.TabIndex = 2;
        tabInventory.Text = "Inventory";
        tabInventory.UseVisualStyleBackColor = true;

        // tabSales
        tabSales.Location = new Point(4, 24);
        tabSales.Name = "tabSales";
        tabSales.Padding = new Padding(8);
        tabSales.Size = new Size(1152, 646);
        tabSales.TabIndex = 3;
        tabSales.Text = "Sales";
        tabSales.UseVisualStyleBackColor = true;

        // tabPayouts
        tabPayouts.Location = new Point(4, 24);
        tabPayouts.Name = "tabPayouts";
        tabPayouts.Padding = new Padding(8);
        tabPayouts.Size = new Size(1152, 646);
        tabPayouts.TabIndex = 4;
        tabPayouts.Text = "Payouts";
        tabPayouts.UseVisualStyleBackColor = true;

        // tabReports
        tabReports.Location = new Point(4, 24);
        tabReports.Name = "tabReports";
        tabReports.Padding = new Padding(8);
        tabReports.Size = new Size(1152, 646);
        tabReports.TabIndex = 5;
        tabReports.Text = "Reports";
        tabReports.UseVisualStyleBackColor = true;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[]
        {
            lblStatusMessage,
            lblStatusDb,
        });
        statusStrip.Location = new Point(0, 698);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1160, 22);
        statusStrip.TabIndex = 2;
        statusStrip.Text = "Status Strip";

        // lblStatusMessage
        lblStatusMessage.Name = "lblStatusMessage";
        lblStatusMessage.Size = new Size(1000, 17);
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
        ClientSize = new Size(1160, 720);
        Controls.Add(tabMain);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(980, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consignment Store Sales and Payout System";
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        tabMain.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
