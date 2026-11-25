namespace ConsignmentStore.WinForms.Forms;

partial class SellerEditDialog
{
    private System.ComponentModel.IContainer components = null;
    private Label lblFullName = null!;
    private TextBox txtFullName = null!;
    private Label lblPhone = null!;
    private TextBox txtPhone = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblCommission = null!;
    private TextBox txtCommission = null!;
    private Label lblPercentHint = null!;
    private Label lblRateNote = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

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
        lblFullName = new Label();
        txtFullName = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblCommission = new Label();
        txtCommission = new TextBox();
        lblPercentHint = new Label();
        lblRateNote = new Label();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        // lblFullName
        lblFullName.AutoSize = true;
        lblFullName.Location = new Point(20, 22);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(71, 15);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "Full Name:*";

        // txtFullName
        txtFullName.Location = new Point(165, 19);
        txtFullName.MaxLength = 100;
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(275, 23);
        txtFullName.TabIndex = 1;

        // lblPhone
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(20, 58);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(44, 15);
        lblPhone.TabIndex = 2;
        lblPhone.Text = "Phone:";

        // txtPhone
        txtPhone.Location = new Point(165, 55);
        txtPhone.MaxLength = 30;
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "Optional (e.g. 555-010-1001)";
        txtPhone.Size = new Size(275, 23);
        txtPhone.TabIndex = 3;

        // lblEmail
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(20, 94);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(39, 15);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Email:";

        // txtEmail
        txtEmail.Location = new Point(165, 91);
        txtEmail.MaxLength = 254;
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "Optional (e.g. seller@example.com)";
        txtEmail.Size = new Size(275, 23);
        txtEmail.TabIndex = 5;

        // lblCommission
        lblCommission.AutoSize = true;
        lblCommission.Location = new Point(20, 130);
        lblCommission.Name = "lblCommission";
        lblCommission.Size = new Size(134, 15);
        lblCommission.TabIndex = 6;
        lblCommission.Text = "Default Commission:*";

        // txtCommission
        txtCommission.Location = new Point(165, 127);
        txtCommission.MaxLength = 10;
        txtCommission.Name = "txtCommission";
        txtCommission.Size = new Size(110, 23);
        txtCommission.TabIndex = 7;
        txtCommission.Text = "20.00";

        // lblPercentHint
        lblPercentHint.AutoSize = true;
        lblPercentHint.ForeColor = SystemColors.GrayText;
        lblPercentHint.Location = new Point(282, 130);
        lblPercentHint.Name = "lblPercentHint";
        lblPercentHint.Size = new Size(158, 15);
        lblPercentHint.TabIndex = 8;
        lblPercentHint.Text = "% (0.00 to 100.00, max 2 dec.)";

        // lblRateNote
        lblRateNote.ForeColor = SystemColors.GrayText;
        lblRateNote.Location = new Point(20, 162);
        lblRateNote.Name = "lblRateNote";
        lblRateNote.Size = new Size(420, 34);
        lblRateNote.TabIndex = 9;
        lblRateNote.Text = "Changing a seller's default commission rate only affects new listings. Existing items and past sales keep their rates.";

        // btnSave
        btnSave.Location = new Point(250, 210);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(92, 30);
        btnSave.TabIndex = 10;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;

        // btnCancel
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(348, 210);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(92, 30);
        btnCancel.TabIndex = 11;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;

        // SellerEditDialog
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(460, 256);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(lblRateNote);
        Controls.Add(lblPercentHint);
        Controls.Add(txtCommission);
        Controls.Add(lblCommission);
        Controls.Add(txtEmail);
        Controls.Add(lblEmail);
        Controls.Add(txtPhone);
        Controls.Add(lblPhone);
        Controls.Add(txtFullName);
        Controls.Add(lblFullName);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SellerEditDialog";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add Seller";
        ResumeLayout(false);
        PerformLayout();
    }
}
