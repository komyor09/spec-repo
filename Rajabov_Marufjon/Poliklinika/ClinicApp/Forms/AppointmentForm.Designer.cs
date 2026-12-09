#nullable disable
namespace ClinicApp;

partial class AppointmentForm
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
        lblPatient = new Label();
        cmbPatient = new ComboBox();
        lblDoctor = new Label();
        cmbDoctor = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblSlots = new Label();
        lstSlots = new ListBox();
        lblPrice = new Label();
        btnOk = new Button();
        btnCancel = new Button();
        SuspendLayout();
        // 
        // lblPatient
        // 
        lblPatient.AutoSize = true;
        lblPatient.Location = new Point(20, 25);
        lblPatient.Name = "lblPatient";
        lblPatient.Size = new Size(56, 15);
        lblPatient.TabIndex = 0;
        lblPatient.Text = "Пациент:";
        // 
        // cmbPatient
        // 
        cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPatient.FormattingEnabled = true;
        cmbPatient.Location = new Point(150, 22);
        cmbPatient.Name = "cmbPatient";
        cmbPatient.Size = new Size(330, 23);
        cmbPatient.TabIndex = 1;
        // 
        // lblDoctor
        // 
        lblDoctor.AutoSize = true;
        lblDoctor.Location = new Point(20, 65);
        lblDoctor.Name = "lblDoctor";
        lblDoctor.Size = new Size(41, 15);
        lblDoctor.TabIndex = 2;
        lblDoctor.Text = "Врач:";
        // 
        // cmbDoctor
        // 
        cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDoctor.FormattingEnabled = true;
        cmbDoctor.Location = new Point(150, 62);
        cmbDoctor.Name = "cmbDoctor";
        cmbDoctor.Size = new Size(330, 23);
        cmbDoctor.TabIndex = 3;
        cmbDoctor.SelectedIndexChanged += cmbDoctor_SelectedIndexChanged;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Location = new Point(20, 105);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(35, 15);
        lblDate.TabIndex = 4;
        lblDate.Text = "Дата:";
        // 
        // dtpDate
        // 
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(150, 102);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(150, 23);
        dtpDate.TabIndex = 5;
        dtpDate.ValueChanged += dtpDate_ValueChanged;
        // 
        // lblSlots
        // 
        lblSlots.AutoSize = true;
        lblSlots.Location = new Point(20, 145);
        lblSlots.Name = "lblSlots";
        lblSlots.Size = new Size(104, 15);
        lblSlots.TabIndex = 6;
        lblSlots.Text = "Свободное время:";
        // 
        // lstSlots
        // 
        lstSlots.FormattingEnabled = true;
        lstSlots.ItemHeight = 15;
        lstSlots.Location = new Point(150, 142);
        lstSlots.Name = "lstSlots";
        lstSlots.Size = new Size(150, 94);
        lstSlots.TabIndex = 7;
        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(150, 245);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(0, 15);
        lblPrice.TabIndex = 8;
        // 
        // btnOk
        // 
        btnOk.Location = new Point(265, 280);
        btnOk.Name = "btnOk";
        btnOk.Size = new Size(95, 30);
        btnOk.TabIndex = 9;
        btnOk.Text = "Записать";
        btnOk.UseVisualStyleBackColor = true;
        btnOk.Click += btnOk_Click;
        // 
        // btnCancel
        // 
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(375, 280);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(95, 30);
        btnCancel.TabIndex = 10;
        btnCancel.Text = "Отмена";
        btnCancel.UseVisualStyleBackColor = true;
        // 
        // AppointmentForm
        // 
        AcceptButton = btnOk;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(500, 330);
        Controls.Add(btnCancel);
        Controls.Add(btnOk);
        Controls.Add(lblPrice);
        Controls.Add(lstSlots);
        Controls.Add(lblSlots);
        Controls.Add(dtpDate);
        Controls.Add(lblDate);
        Controls.Add(cmbDoctor);
        Controls.Add(lblDoctor);
        Controls.Add(cmbPatient);
        Controls.Add(lblPatient);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AppointmentForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Запись на приём";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblPatient;
    private ComboBox cmbPatient;
    private Label lblDoctor;
    private ComboBox cmbDoctor;
    private Label lblDate;
    private DateTimePicker dtpDate;
    private Label lblSlots;
    private ListBox lstSlots;
    private Label lblPrice;
    private Button btnOk;
    private Button btnCancel;
}
