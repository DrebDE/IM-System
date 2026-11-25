namespace ConsignmentStore.WinForms.Forms;

partial class AboutDialog
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle = null!;
    private Label lblVersion = null!;
    private Label lblDescription = null!;
    private GroupBox grpDatabase = null!;
    private Label lblModeCaption = null!;
    private Label lblModeValue = null!;
    private Label lblActivePathCaption = null!;
    private TextBox txtActivePath = null!;
    private Label lblDefaultPathCaption = null!;
    private TextBox txtDefaultPath = null!;
    private Button btnCopyPath = null!;
    private Button btnOpenFolder = null!;
    private Label lblCopyStatus = null!;
    private Button btnClose = null!;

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
        lblTitle = new Label();
        lblVersion = new Label();
        lblDescription = new Label();
        grpDatabase = new GroupBox();
        lblModeCaption = new Label();
        lblModeValue = new Label();
        lblActivePathCaption = new Label();
        txtActivePath = new TextBox();
        lblDefaultPathCaption = new Label();
        txtDefaultPath = new TextBox();
        btnCopyPath = new Button();
        btnOpenFolder = new Button();
        lblCopyStatus = new Label();
        btnClose = new Button();
        grpDatabase.SuspendLayout();
        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.Location = new Point(18, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(375, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Consignment Store Sales and Payout System";

        // lblVersion
        lblVersion.AutoSize = true;
        lblVersion.ForeColor = SystemColors.GrayText;
        lblVersion.Location = new Point(20, 44);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new Size(175, 15);
        lblVersion.TabIndex = 1;
        lblVersion.Text = "Version 1.0.0 (.NET 10 / SQLite)";

        // lblDescription
        lblDescription.Location = new Point(20, 68);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(540, 36);
        lblDescription.TabIndex = 2;
        lblDescription.Text = "Manage consignment sellers, inventory listings, sales with commission calculations, seller balances, payouts, and reports (single store, USD).";

        // grpDatabase
        grpDatabase.Controls.Add(lblCopyStatus);
        grpDatabase.Controls.Add(btnOpenFolder);
        grpDatabase.Controls.Add(btnCopyPath);
        grpDatabase.Controls.Add(txtDefaultPath);
        grpDatabase.Controls.Add(lblDefaultPathCaption);
        grpDatabase.Controls.Add(txtActivePath);
        grpDatabase.Controls.Add(lblActivePathCaption);
        grpDatabase.Controls.Add(lblModeValue);
        grpDatabase.Controls.Add(lblModeCaption);
        grpDatabase.Location = new Point(20, 114);
        grpDatabase.Name = "grpDatabase";
        grpDatabase.Size = new Size(544, 198);
        grpDatabase.TabIndex = 3;
        grpDatabase.TabStop = false;
        grpDatabase.Text = "SQLite Database";

        // lblModeCaption
        lblModeCaption.AutoSize = true;
        lblModeCaption.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblModeCaption.Location = new Point(14, 26);
        lblModeCaption.Name = "lblModeCaption";
        lblModeCaption.Size = new Size(44, 15);
        lblModeCaption.TabIndex = 0;
        lblModeCaption.Text = "Mode:";

        // lblModeValue
        lblModeValue.AutoSize = true;
        lblModeValue.Location = new Point(66, 26);
        lblModeValue.Name = "lblModeValue";
        lblModeValue.Size = new Size(195, 15);
        lblModeValue.TabIndex = 1;
        lblModeValue.Text = "Default store database (Local AppData)";

        // lblActivePathCaption
        lblActivePathCaption.AutoSize = true;
        lblActivePathCaption.Location = new Point(14, 52);
        lblActivePathCaption.Name = "lblActivePathCaption";
        lblActivePathCaption.Size = new Size(125, 15);
        lblActivePathCaption.TabIndex = 2;
        lblActivePathCaption.Text = "Active database file:";

        // txtActivePath
        txtActivePath.Location = new Point(14, 71);
        txtActivePath.Name = "txtActivePath";
        txtActivePath.ReadOnly = true;
        txtActivePath.Size = new Size(514, 23);
        txtActivePath.TabIndex = 3;

        // lblDefaultPathCaption
        lblDefaultPathCaption.AutoSize = true;
        lblDefaultPathCaption.Location = new Point(14, 102);
        lblDefaultPathCaption.Name = "lblDefaultPathCaption";
        lblDefaultPathCaption.Size = new Size(146, 15);
        lblDefaultPathCaption.TabIndex = 4;
        lblDefaultPathCaption.Text = "Default database location:";

        // txtDefaultPath
        txtDefaultPath.Location = new Point(14, 121);
        txtDefaultPath.Name = "txtDefaultPath";
        txtDefaultPath.ReadOnly = true;
        txtDefaultPath.Size = new Size(514, 23);
        txtDefaultPath.TabIndex = 5;

        // btnCopyPath
        btnCopyPath.Location = new Point(14, 156);
        btnCopyPath.Name = "btnCopyPath";
        btnCopyPath.Size = new Size(118, 28);
        btnCopyPath.TabIndex = 6;
        btnCopyPath.Text = "Copy Active Path";
        btnCopyPath.UseVisualStyleBackColor = true;
        btnCopyPath.Click += BtnCopyPath_Click;

        // btnOpenFolder
        btnOpenFolder.Location = new Point(140, 156);
        btnOpenFolder.Name = "btnOpenFolder";
        btnOpenFolder.Size = new Size(118, 28);
        btnOpenFolder.TabIndex = 7;
        btnOpenFolder.Text = "Open Folder";
        btnOpenFolder.UseVisualStyleBackColor = true;
        btnOpenFolder.Click += BtnOpenFolder_Click;

        // lblCopyStatus
        lblCopyStatus.AutoSize = true;
        lblCopyStatus.ForeColor = Color.FromArgb(22, 101, 52);
        lblCopyStatus.Location = new Point(268, 163);
        lblCopyStatus.Name = "lblCopyStatus";
        lblCopyStatus.Size = new Size(0, 15);
        lblCopyStatus.TabIndex = 8;

        // btnClose
        btnClose.DialogResult = DialogResult.OK;
        btnClose.Location = new Point(474, 324);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(90, 30);
        btnClose.TabIndex = 4;
        btnClose.Text = "Close";
        btnClose.UseVisualStyleBackColor = true;

        // AboutDialog
        AcceptButton = btnClose;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(584, 370);
        Controls.Add(btnClose);
        Controls.Add(grpDatabase);
        Controls.Add(lblDescription);
        Controls.Add(lblVersion);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AboutDialog";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "About Consignment Store";
        grpDatabase.ResumeLayout(false);
        grpDatabase.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
