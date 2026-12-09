#nullable disable
namespace ClinicApp;

partial class PatientEditForm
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
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblBirthDate = new Label();
        dtpBirthDate = new DateTimePicker();
        btnOk = new Button();
        btnCancel = new Button();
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
        txtFullName.Location = new Point(130, 22);
        txtFullName.Name = "txtFullName";
        txtFullName.PlaceholderText = "Фамилия Имя Отчество";
        txtFullName.Size = new Size(300, 23);
        txtFullName.TabIndex = 1;
        // 
        // lblPhone
        // 
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(20, 65);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(59, 15);
        lblPhone.TabIndex = 2;
        lblPhone.Text = "Телефон:";
        // 
        // txtPhone
        // 
        txtPhone.Location = new Point(130, 62);
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "только цифры";
        txtPhone.Size = new Size(300, 23);
        txtPhone.TabIndex = 3;
        // 
        // lblBirthDate
        // 
        lblBirthDate.AutoSize = true;
        lblBirthDate.Location = new Point(20, 105);
        lblBirthDate.Name = "lblBirthDate";
        lblBirthDate.Size = new Size(93, 15);
        lblBirthDate.TabIndex = 4;
        lblBirthDate.Text = "Дата рождения:";
        // 
        // dtpBirthDate
        // 
        dtpBirthDate.Format = DateTimePickerFormat.Short;
        dtpBirthDate.Location = new Point(130, 102);
        dtpBirthDate.Name = "dtpBirthDate";
        dtpBirthDate.Size = new Size(150, 23);
        dtpBirthDate.TabIndex = 5;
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
        // PatientEditForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(460, 200);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        Controls.Add(dtpBirthDate);
        Controls.Add(lblBirthDate);
        Controls.Add(txtPhone);
        Controls.Add(lblPhone);
        Controls.Add(txtFullName);
        Controls.Add(lblFullName);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PatientEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Пациент";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblPhone;
    private TextBox txtPhone;
    private Label lblBirthDate;
    private DateTimePicker dtpBirthDate;
    private Button btnOk;
    private Button btnCancel;
}
