namespace ConsignmentStore.WinForms.Forms;

partial class ItemEditDialog
{
    private System.ComponentModel.IContainer components = null;
    private Label lblItemCode = null!;
    private TextBox txtItemCode = null!;
    private Label lblSeller = null!;
    private ComboBox cmbSeller = null!;
    private TextBox txtSellerReadOnly = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Label lblCategory = null!;
    private ComboBox cmbCategory = null!;
    private Label lblCondition = null!;
    private ComboBox cmbCondition = null!;
    private Label lblAskingPrice = null!;
    private TextBox txtAskingPrice = null!;
    private Label lblPriceHint = null!;
    private Label lblCommission = null!;
    private TextBox txtCommission = null!;
    private Label lblCommissionHint = null!;
    private Label lblSellerNote = null!;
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
        lblItemCode = new Label();
        txtItemCode = new TextBox();
        lblSeller = new Label();
        cmbSeller = new ComboBox();
        txtSellerReadOnly = new TextBox();
        lblName = new Label();
        txtName = new TextBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        lblCondition = new Label();
        cmbCondition = new ComboBox();
        lblAskingPrice = new Label();
        txtAskingPrice = new TextBox();
        lblPriceHint = new Label();
        lblCommission = new Label();
        txtCommission = new TextBox();
        lblCommissionHint = new Label();
        lblSellerNote = new Label();
        btnSave = new Button();
        btnCancel = new Button();
        SuspendLayout();

        // lblItemCode
        lblItemCode.AutoSize = true;
        lblItemCode.Location = new Point(20, 22);
        lblItemCode.Name = "lblItemCode";
        lblItemCode.Size = new Size(71, 15);
        lblItemCode.TabIndex = 0;
        lblItemCode.Text = "Item Code:*";

        // txtItemCode
        txtItemCode.Location = new Point(155, 19);
        txtItemCode.MaxLength = 40;
        txtItemCode.Name = "txtItemCode";
        txtItemCode.PlaceholderText = "Unique code (e.g. CS-1001)";
        txtItemCode.Size = new Size(295, 23);
        txtItemCode.TabIndex = 1;

        // lblSeller
        lblSeller.AutoSize = true;
        lblSeller.Location = new Point(20, 58);
        lblSeller.Name = "lblSeller";
        lblSeller.Size = new Size(44, 15);
        lblSeller.TabIndex = 2;
        lblSeller.Text = "Seller:*";

        // cmbSeller
        cmbSeller.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSeller.FormattingEnabled = true;
        cmbSeller.Location = new Point(155, 55);
        cmbSeller.Name = "cmbSeller";
        cmbSeller.Size = new Size(295, 23);
        cmbSeller.TabIndex = 3;
        cmbSeller.SelectedIndexChanged += CmbSeller_SelectedIndexChanged;

        // txtSellerReadOnly
        txtSellerReadOnly.Location = new Point(155, 55);
        txtSellerReadOnly.Name = "txtSellerReadOnly";
        txtSellerReadOnly.ReadOnly = true;
        txtSellerReadOnly.Size = new Size(295, 23);
        txtSellerReadOnly.TabIndex = 4;
        txtSellerReadOnly.Visible = false;

        // lblName
        lblName.AutoSize = true;
        lblName.Location = new Point(20, 94);
        lblName.Name = "lblName";
        lblName.Size = new Size(72, 15);
        lblName.TabIndex = 5;
        lblName.Text = "Item Name:*";

        // txtName
        txtName.Location = new Point(155, 91);
        txtName.MaxLength = 120;
        txtName.Name = "txtName";
        txtName.Size = new Size(295, 23);
        txtName.TabIndex = 6;

        // lblCategory
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(20, 130);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(63, 15);
        lblCategory.TabIndex = 7;
        lblCategory.Text = "Category:*";

        // cmbCategory
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(155, 127);
        cmbCategory.MaxLength = 60;
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(295, 23);
        cmbCategory.TabIndex = 8;

        // lblCondition
        lblCondition.AutoSize = true;
        lblCondition.Location = new Point(20, 166);
        lblCondition.Name = "lblCondition";
        lblCondition.Size = new Size(67, 15);
        lblCondition.TabIndex = 9;
        lblCondition.Text = "Condition:*";

        // cmbCondition
        cmbCondition.FormattingEnabled = true;
        cmbCondition.Location = new Point(155, 163);
        cmbCondition.MaxLength = 40;
        cmbCondition.Name = "cmbCondition";
        cmbCondition.Size = new Size(295, 23);
        cmbCondition.TabIndex = 10;

        // lblAskingPrice
        lblAskingPrice.AutoSize = true;
        lblAskingPrice.Location = new Point(20, 202);
        lblAskingPrice.Name = "lblAskingPrice";
        lblAskingPrice.Size = new Size(105, 15);
        lblAskingPrice.TabIndex = 11;
        lblAskingPrice.Text = "Asking Price ($):*";

        // txtAskingPrice
        txtAskingPrice.Location = new Point(155, 199);
        txtAskingPrice.MaxLength = 16;
        txtAskingPrice.Name = "txtAskingPrice";
        txtAskingPrice.PlaceholderText = "e.g. 50.00";
        txtAskingPrice.Size = new Size(120, 23);
        txtAskingPrice.TabIndex = 12;

        // lblPriceHint
        lblPriceHint.AutoSize = true;
        lblPriceHint.ForeColor = SystemColors.GrayText;
        lblPriceHint.Location = new Point(282, 202);
        lblPriceHint.Name = "lblPriceHint";
        lblPriceHint.Size = new Size(145, 15);
        lblPriceHint.TabIndex = 13;
        lblPriceHint.Text = "USD (> $0.00, whole cents)";

        // lblCommission
        lblCommission.AutoSize = true;
        lblCommission.Location = new Point(20, 238);
        lblCommission.Name = "lblCommission";
        lblCommission.Size = new Size(125, 15);
        lblCommission.TabIndex = 14;
        lblCommission.Text = "Commission Rate (%):*";

        // txtCommission
        txtCommission.Location = new Point(155, 235);
        txtCommission.MaxLength = 10;
        txtCommission.Name = "txtCommission";
        txtCommission.Size = new Size(120, 23);
        txtCommission.TabIndex = 15;

        // lblCommissionHint
        lblCommissionHint.AutoSize = true;
        lblCommissionHint.ForeColor = SystemColors.GrayText;
        lblCommissionHint.Location = new Point(282, 238);
        lblCommissionHint.Name = "lblCommissionHint";
        lblCommissionHint.Size = new Size(168, 15);
        lblCommissionHint.TabIndex = 16;
        lblCommissionHint.Text = "0% to 100% (max 2 decimals)";

        // lblSellerNote
        lblSellerNote.ForeColor = SystemColors.GrayText;
        lblSellerNote.Location = new Point(20, 270);
        lblSellerNote.Name = "lblSellerNote";
        lblSellerNote.Size = new Size(430, 34);
        lblSellerNote.TabIndex = 17;
        lblSellerNote.Text = "Commission rate is prefilled from the selected seller's default and can be adjusted while the item is Available.";

        // btnSave
        btnSave.Location = new Point(256, 316);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(94, 30);
        btnSave.TabIndex = 18;
        btnSave.Text = "Save";
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += BtnSave_Click;

        // btnCancel
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(356, 316);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(94, 30);
        btnCancel.TabIndex = 19;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;

        // ItemEditDialog
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(470, 362);
        Controls.Add(btnCancel);
        Controls.Add(btnSave);
        Controls.Add(lblSellerNote);
        Controls.Add(lblCommissionHint);
        Controls.Add(txtCommission);
        Controls.Add(lblCommission);
        Controls.Add(lblPriceHint);
        Controls.Add(txtAskingPrice);
        Controls.Add(lblAskingPrice);
        Controls.Add(cmbCondition);
        Controls.Add(lblCondition);
        Controls.Add(cmbCategory);
        Controls.Add(lblCategory);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Controls.Add(txtSellerReadOnly);
        Controls.Add(cmbSeller);
        Controls.Add(lblSeller);
        Controls.Add(txtItemCode);
        Controls.Add(lblItemCode);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ItemEditDialog";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add Item";
        ResumeLayout(false);
        PerformLayout();
    }
}
