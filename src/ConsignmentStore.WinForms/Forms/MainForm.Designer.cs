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
    private Panel pnlSidebar = null!;
    private Label lblAppBrand = null!;
    private Label lblAppSubBrand = null!;
    private Button btnNavDashboard = null!;
    private Button btnNavSellers = null!;
    private Button btnNavInventory = null!;
    private Button btnNavSales = null!;
    private Button btnNavPayouts = null!;
    private Button btnNavReports = null!;
    private Button btnNavAbout = null!;
    private Panel pnlMain = null!;
    private Panel pnlHeader = null!;
    private Label lblScreenTitle = null!;
    private Label lblDbBadge = null!;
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
        pnlSidebar = new Panel();
        btnNavAbout = new Button();
        btnNavReports = new Button();
        btnNavPayouts = new Button();
        btnNavSales = new Button();
        btnNavInventory = new Button();
        btnNavSellers = new Button();
        btnNavDashboard = new Button();
        lblAppSubBrand = new Label();
        lblAppBrand = new Label();
        pnlMain = new Panel();
        pnlContent = new Panel();
        pnlHeader = new Panel();
        lblDbBadge = new Label();
        lblScreenTitle = new Label();
        statusStrip = new StatusStrip();
        lblStatusMessage = new ToolStripStatusLabel();
        lblStatusDb = new ToolStripStatusLabel();
        menuStrip.SuspendLayout();
        pnlSidebar.SuspendLayout();
        pnlMain.SuspendLayout();
        pnlHeader.SuspendLayout();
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
        menuStrip.Size = new Size(1240, 24);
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

        // pnlSidebar
        pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
        pnlSidebar.Controls.Add(btnNavAbout);
        pnlSidebar.Controls.Add(btnNavReports);
        pnlSidebar.Controls.Add(btnNavPayouts);
        pnlSidebar.Controls.Add(btnNavSales);
        pnlSidebar.Controls.Add(btnNavInventory);
        pnlSidebar.Controls.Add(btnNavSellers);
        pnlSidebar.Controls.Add(btnNavDashboard);
        pnlSidebar.Controls.Add(lblAppSubBrand);
        pnlSidebar.Controls.Add(lblAppBrand);
        pnlSidebar.Dock = DockStyle.Left;
        pnlSidebar.Location = new Point(0, 24);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Padding = new Padding(10, 14, 10, 14);
        pnlSidebar.Size = new Size(205, 714);
        pnlSidebar.TabIndex = 1;

        // lblAppBrand
        lblAppBrand.AutoSize = true;
        lblAppBrand.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblAppBrand.ForeColor = Color.White;
        lblAppBrand.Location = new Point(14, 16);
        lblAppBrand.Name = "lblAppBrand";
        lblAppBrand.Size = new Size(156, 21);
        lblAppBrand.TabIndex = 0;
        lblAppBrand.Text = "Consignment Store";

        // lblAppSubBrand
        lblAppSubBrand.AutoSize = true;
        lblAppSubBrand.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblAppSubBrand.ForeColor = Color.FromArgb(148, 163, 184);
        lblAppSubBrand.Location = new Point(15, 39);
        lblAppSubBrand.Name = "lblAppSubBrand";
        lblAppSubBrand.Size = new Size(140, 15);
        lblAppSubBrand.TabIndex = 1;
        lblAppSubBrand.Text = "Sales & Payout System";

        // btnNavDashboard
        btnNavDashboard.FlatAppearance.BorderSize = 0;
        btnNavDashboard.FlatStyle = FlatStyle.Flat;
        btnNavDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnNavDashboard.ForeColor = Color.White;
        btnNavDashboard.Location = new Point(10, 78);
        btnNavDashboard.Name = "btnNavDashboard";
        btnNavDashboard.Padding = new Padding(10, 0, 0, 0);
        btnNavDashboard.Size = new Size(185, 40);
        btnNavDashboard.TabIndex = 2;
        btnNavDashboard.Text = "Dashboard";
        btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft;
        btnNavDashboard.UseVisualStyleBackColor = false;
        btnNavDashboard.Click += NavDashboard_Click;

        // btnNavSellers
        btnNavSellers.FlatAppearance.BorderSize = 0;
        btnNavSellers.FlatStyle = FlatStyle.Flat;
        btnNavSellers.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnNavSellers.ForeColor = Color.White;
        btnNavSellers.Location = new Point(10, 124);
        btnNavSellers.Name = "btnNavSellers";
        btnNavSellers.Padding = new Padding(10, 0, 0, 0);
        btnNavSellers.Size = new Size(185, 40);
        btnNavSellers.TabIndex = 3;
        btnNavSellers.Text = "Sellers";
        btnNavSellers.TextAlign = ContentAlignment.MiddleLeft;
        btnNavSellers.UseVisualStyleBackColor = false;
        btnNavSellers.Click += NavSellers_Click;

        // btnNavInventory
        btnNavInventory.FlatAppearance.BorderSize = 0;
        btnNavInventory.FlatStyle = FlatStyle.Flat;
        btnNavInventory.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnNavInventory.ForeColor = Color.White;
        btnNavInventory.Location = new Point(10, 170);
        btnNavInventory.Name = "btnNavInventory";
        btnNavInventory.Padding = new Padding(10, 0, 0, 0);
        btnNavInventory.Size = new Size(185, 40);
        btnNavInventory.TabIndex = 4;
        btnNavInventory.Text = "Inventory";
        btnNavInventory.TextAlign = ContentAlignment.MiddleLeft;
        btnNavInventory.UseVisualStyleBackColor = false;
        btnNavInventory.Click += NavInventory_Click;

        // btnNavSales
        btnNavSales.FlatAppearance.BorderSize = 0;
        btnNavSales.FlatStyle = FlatStyle.Flat;
        btnNavSales.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnNavSales.ForeColor = Color.White;
        btnNavSales.Location = new Point(10, 216);
        btnNavSales.Name = "btnNavSales";
        btnNavSales.Padding = new Padding(10, 0, 0, 0);
        btnNavSales.Size = new Size(185, 40);
        btnNavSales.TabIndex = 5;
        btnNavSales.Text = "Sales";
        btnNavSales.TextAlign = ContentAlignment.MiddleLeft;
        btnNavSales.UseVisualStyleBackColor = false;
        btnNavSales.Click += NavSales_Click;

        // btnNavPayouts
        btnNavPayouts.FlatAppearance.BorderSize = 0;
        btnNavPayouts.FlatStyle = FlatStyle.Flat;
        btnNavPayouts.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnNavPayouts.ForeColor = Color.White;
        btnNavPayouts.Location = new Point(10, 262);
        btnNavPayouts.Name = "btnNavPayouts";
        btnNavPayouts.Padding = new Padding(10, 0, 0, 0);
        btnNavPayouts.Size = new Size(185, 40);
        btnNavPayouts.TabIndex = 6;
        btnNavPayouts.Text = "Payouts";
        btnNavPayouts.TextAlign = ContentAlignment.MiddleLeft;
        btnNavPayouts.UseVisualStyleBackColor = false;
        btnNavPayouts.Click += NavPayouts_Click;

        // btnNavReports
        btnNavReports.FlatAppearance.BorderSize = 0;
        btnNavReports.FlatStyle = FlatStyle.Flat;
        btnNavReports.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        btnNavReports.ForeColor = Color.White;
        btnNavReports.Location = new Point(10, 308);
        btnNavReports.Name = "btnNavReports";
        btnNavReports.Padding = new Padding(10, 0, 0, 0);
        btnNavReports.Size = new Size(185, 40);
        btnNavReports.TabIndex = 7;
        btnNavReports.Text = "Reports";
        btnNavReports.TextAlign = ContentAlignment.MiddleLeft;
        btnNavReports.UseVisualStyleBackColor = false;
        btnNavReports.Click += NavReports_Click;

        // btnNavAbout
        btnNavAbout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnNavAbout.BackColor = Color.FromArgb(51, 65, 85);
        btnNavAbout.FlatAppearance.BorderSize = 0;
        btnNavAbout.FlatStyle = FlatStyle.Flat;
        btnNavAbout.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        btnNavAbout.ForeColor = Color.FromArgb(226, 232, 240);
        btnNavAbout.Location = new Point(10, 664);
        btnNavAbout.Name = "btnNavAbout";
        btnNavAbout.Size = new Size(185, 34);
        btnNavAbout.TabIndex = 8;
        btnNavAbout.Text = "About / Database Info";
        btnNavAbout.UseVisualStyleBackColor = false;
        btnNavAbout.Click += AboutToolStripMenuItem_Click;

        // pnlMain
        pnlMain.Controls.Add(pnlContent);
        pnlMain.Controls.Add(pnlHeader);
        pnlMain.Dock = DockStyle.Fill;
        pnlMain.Location = new Point(205, 24);
        pnlMain.Name = "pnlMain";
        pnlMain.Size = new Size(1035, 714);
        pnlMain.TabIndex = 2;

        // pnlHeader
        pnlHeader.BackColor = Color.White;
        pnlHeader.BorderStyle = BorderStyle.FixedSingle;
        pnlHeader.Controls.Add(lblDbBadge);
        pnlHeader.Controls.Add(lblScreenTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(16, 10, 16, 10);
        pnlHeader.Size = new Size(1035, 52);
        pnlHeader.TabIndex = 0;

        // lblScreenTitle
        lblScreenTitle.AutoSize = true;
        lblScreenTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
        lblScreenTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblScreenTitle.Location = new Point(16, 12);
        lblScreenTitle.Name = "lblScreenTitle";
        lblScreenTitle.Size = new Size(112, 25);
        lblScreenTitle.TabIndex = 0;
        lblScreenTitle.Text = "Dashboard";

        // lblDbBadge
        lblDbBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblDbBadge.AutoSize = true;
        lblDbBadge.BackColor = Color.FromArgb(254, 243, 199);
        lblDbBadge.BorderStyle = BorderStyle.FixedSingle;
        lblDbBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblDbBadge.ForeColor = Color.FromArgb(146, 64, 14);
        lblDbBadge.Location = new Point(820, 16);
        lblDbBadge.Name = "lblDbBadge";
        lblDbBadge.Padding = new Padding(6, 2, 6, 2);
        lblDbBadge.Size = new Size(195, 21);
        lblDbBadge.TabIndex = 1;
        lblDbBadge.Text = "Custom / Demo Database";
        lblDbBadge.Visible = false;

        // pnlContent
        pnlContent.BackColor = Color.FromArgb(248, 250, 252);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 52);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(14);
        pnlContent.Size = new Size(1035, 662);
        pnlContent.TabIndex = 1;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[]
        {
            lblStatusMessage,
            lblStatusDb,
        });
        statusStrip.Location = new Point(0, 738);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1240, 22);
        statusStrip.TabIndex = 3;
        statusStrip.Text = "Status Strip";

        // lblStatusMessage
        lblStatusMessage.Name = "lblStatusMessage";
        lblStatusMessage.Size = new Size(1080, 17);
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
        ClientSize = new Size(1240, 760);
        Controls.Add(pnlMain);
        Controls.Add(pnlSidebar);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(1040, 680);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Consignment Store Sales and Payout System";
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        pnlSidebar.ResumeLayout(false);
        pnlSidebar.PerformLayout();
        pnlMain.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
