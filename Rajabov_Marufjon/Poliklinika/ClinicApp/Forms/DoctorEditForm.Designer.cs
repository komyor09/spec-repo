#nullable disable
namespace ClinicApp;

partial class DoctorEditForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblFullName = new Label();
        txtFullName = new TextBox();
        lblKind = new Label();
        cmbKind = new ComboBox();
        lblCabinet = new Label();
        numCabinet = new NumericUpDown();
        btnOk = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numCabinet).BeginInit();
        SuspendLayout();
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Location = new Point(20, 25);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(37, 15);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "ФИО:";
        // 
        // txtFullName
        // 
        txtFullName.Location = new Point(150, 22);
        txtFullName.Name = "txtFullName";
        txtFullName.PlaceholderText = "Фамилия Имя Отчество";
        txtFullName.Size = new Size(280, 23);
        txtFullName.TabIndex = 1;
        // 
        // lblKind
        // 
        lblKind.AutoSize = true;
        lblKind.Location = new Point(20, 65);
        lblKind.Name = "lblKind";
        lblKind.Size = new Size(90, 15);
        lblKind.TabIndex = 2;
        lblKind.Text = "Специальность:";
        // 
        // cmbKind
        // 
        cmbKind.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKind.FormattingEnabled = true;
        cmbKind.Location = new Point(150, 62);
        cmbKind.Name = "cmbKind";
        cmbKind.Size = new Size(200, 23);
        cmbKind.TabIndex = 3;
        // 
        // lblCabinet
        // 
        lblCabinet.AutoSize = true;
        lblCabinet.Location = new Point(20, 105);
        lblCabinet.Name = "lblCabinet";
        lblCabinet.Size = new Size(62, 15);
        lblCabinet.TabIndex = 4;
        lblCabinet.Text = "Кабинет:";
        // 
        // numCabinet
        // 
        numCabinet.Location = new Point(150, 102);
        numCabinet.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        numCabinet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numCabinet.Name = "numCabinet";
        numCabinet.Size = new Size(100, 23);
        numCabinet.TabIndex = 5;
        numCabinet.Value = new decimal(new int[] { 101, 0, 0, 0 });
        // 
        // btnOk
        // 
        btnOk.Location = new Point(230, 150);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(95, 30);
        btnOk.TabIndex = 6;
        btnOk.Text = "Сохранить";
        btnOk.UseVisualStyleBackColor = true;
        btnOk.Click += btnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(335, 150);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(95, 30);
        btnCancel.TabIndex = 7;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // DoctorEditForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(460, 200);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        Controls.Add(numCabinet);
        Controls.Add(lblCabinet);
        Controls.Add(cmbKind);
        Controls.Add(lblKind);
        Controls.Add(txtFullName);
        Controls.Add(lblFullName);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "DoctorEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Врач";
        ((System.ComponentModel.ISupportInitialize)numCabinet).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblKind;
    private ComboBox cmbKind;
    private Label lblCabinet;
    private NumericUpDown numCabinet;
    private Button btnOk;
    private Button btnCancel;
}
