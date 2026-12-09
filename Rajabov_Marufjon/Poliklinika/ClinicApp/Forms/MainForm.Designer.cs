#nullable disable
namespace ClinicApp;

partial class MainForm
{
    /// <summary>Required designer variable.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Clean up any resources being used.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        menuStripMain = new MenuStrip();
        miFile = new ToolStripMenuItem();
        miSave = new ToolStripMenuItem();
        miSeparator = new ToolStripSeparator();
        miExit = new ToolStripMenuItem();
        miHelp = new ToolStripMenuItem();
        miAbout = new ToolStripMenuItem();
        statusStripMain = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        tabMain = new TabControl();
        tabDoctors = new TabPage();
        dgvDoctors = new DataGridView();
        panelDoctorsBottom = new Panel();
        btnAddDoctor = new Button();
        btnEditDoctor = new Button();
        btnRemoveDoctor = new Button();
        tabPatients = new TabPage();
        dgvPatients = new DataGridView();
        panelPatientsTop = new Panel();
        lblSearch = new Label();
        txtSearch = new TextBox();
        panelPatientsBottom = new Panel();
        btnAddPatient = new Button();
        btnEditPatient = new Button();
        btnRemovePatient = new Button();
        tabAppointments = new TabPage();
        dgvAppointments = new DataGridView();
        panelAppointmentsTop = new Panel();
        chkOnlyActive = new CheckBox();
        panelAppointmentsBottom = new Panel();
        btnBook = new Button();
        btnCancelAppointment = new Button();
        menuStripMain.SuspendLayout();
        statusStripMain.SuspendLayout();
        tabMain.SuspendLayout();
        tabDoctors.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvDoctors).BeginInit();
        panelDoctorsBottom.SuspendLayout();
        tabPatients.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPatients).BeginInit();
        panelPatientsTop.SuspendLayout();
        panelPatientsBottom.SuspendLayout();
        tabAppointments.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
        panelAppointmentsTop.SuspendLayout();
        panelAppointmentsBottom.SuspendLayout();
        SuspendLayout();
        // 
        // menuStripMain
        // 
        menuStripMain.Items.AddRange(new ToolStripItem[] { miFile, miHelp });
        menuStripMain.Location = new Point(0, 0);
        menuStripMain.Name = "menuStripMain";
        menuStripMain.Size = new Size(1000, 24);
        menuStripMain.TabIndex = 0;
        // 
        // miFile
        // 
        miFile.DropDownItems.AddRange(new ToolStripItem[] { miSave, miSeparator, miExit });
        miFile.Name = "miFile";
        miFile.Size = new Size(48, 20);
        miFile.Text = "Файл";
        // 
        // miSave
        // 
        miSave.Name = "miSave";
        miSave.ShortcutKeys = Keys.Control | Keys.S;
        miSave.Size = new Size(133, 22);
        miSave.Text = "Сохранить";
        miSave.Click += miSave_Click;
        // 
        // miSeparator
        // 
        miSeparator.Name = "miSeparator";
        miSeparator.Size = new Size(130, 6);
        // 
        // miExit
        // 
        miExit.Name = "miExit";
        miExit.Size = new Size(133, 22);
        miExit.Text = "Выход";
        miExit.Click += miExit_Click;
        // 
        // miHelp
        // 
        miHelp.DropDownItems.AddRange(new ToolStripItem[] { miAbout });
        miHelp.Name = "miHelp";
        miHelp.Size = new Size(65, 20);
        miHelp.Text = "Справка";
        // 
        // miAbout
        // 
        miAbout.Name = "miAbout";
        miAbout.Size = new Size(149, 22);
        miAbout.Text = "О программе";
        miAbout.Click += miAbout_Click;
        // 
        // statusStripMain
        // 
        statusStripMain.Items.AddRange(new ToolStripItem[] { lblStatus });
        statusStripMain.Location = new Point(0, 558);
        statusStripMain.Name = "statusStripMain";
        statusStripMain.Size = new Size(1000, 22);
        statusStripMain.TabIndex = 2;
        // 
        // lblStatus
        // 
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(45, 17);
        lblStatus.Text = "Готово";
        // 
        // tabMain
        // 
        tabMain.Controls.Add(tabDoctors);
        tabMain.Controls.Add(tabPatients);
        tabMain.Controls.Add(tabAppointments);
        tabMain.Dock = DockStyle.Fill;
        tabMain.Location = new Point(0, 24);
        tabMain.Name = "tabMain";
        tabMain.SelectedIndex = 0;
        tabMain.Size = new Size(1000, 534);
        tabMain.TabIndex = 1;
        // 
        // tabDoctors
        // 
        tabDoctors.Controls.Add(dgvDoctors);
        tabDoctors.Controls.Add(panelDoctorsBottom);
        tabDoctors.Location = new Point(4, 24);
        tabDoctors.Name = "tabDoctors";
        tabDoctors.Padding = new Padding(3);
        tabDoctors.Size = new Size(992, 506);
        tabDoctors.TabIndex = 0;
        tabDoctors.Text = "Врачи";
        tabDoctors.UseVisualStyleBackColor = true;
        // 
        // dgvDoctors
        // 
        dgvDoctors.AllowUserToAddRows = false;
        dgvDoctors.AllowUserToDeleteRows = false;
        dgvDoctors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDoctors.BackgroundColor = SystemColors.Window;
        dgvDoctors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDoctors.Dock = DockStyle.Fill;
        dgvDoctors.Location = new Point(3, 3);
        dgvDoctors.MultiSelect = false;
        dgvDoctors.Name = "dgvDoctors";
        dgvDoctors.ReadOnly = true;
        dgvDoctors.RowHeadersVisible = false;
        dgvDoctors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDoctors.Size = new Size(986, 452);
        dgvDoctors.TabIndex = 0;
        // 
        // panelDoctorsBottom
        // 
        panelDoctorsBottom.Controls.Add(btnAddDoctor);
        panelDoctorsBottom.Controls.Add(btnEditDoctor);
        panelDoctorsBottom.Controls.Add(btnRemoveDoctor);
        panelDoctorsBottom.Dock = DockStyle.Bottom;
        panelDoctorsBottom.Location = new Point(3, 455);
        panelDoctorsBottom.Name = "panelDoctorsBottom";
        panelDoctorsBottom.Size = new Size(986, 48);
        panelDoctorsBottom.TabIndex = 1;
        // 
        // btnAddDoctor
        // 
        btnAddDoctor.Location = new Point(10, 9);
        btnAddDoctor.Name = "btnAddDoctor";
        btnAddDoctor.Size = new Size(150, 30);
        btnAddDoctor.TabIndex = 0;
        btnAddDoctor.Text = "Добавить врача";
        btnAddDoctor.UseVisualStyleBackColor = true;
        btnAddDoctor.Click += btnAddDoctor_Click;
        // 
        // btnEditDoctor
        // 
        btnEditDoctor.Location = new Point(170, 9);
        btnEditDoctor.Name = "btnEditDoctor";
        btnEditDoctor.Size = new Size(150, 30);
        btnEditDoctor.TabIndex = 1;
        btnEditDoctor.Text = "Изменить врача";
        btnEditDoctor.UseVisualStyleBackColor = true;
        btnEditDoctor.Click += btnEditDoctor_Click;
        // 
        // btnRemoveDoctor
        // 
        btnRemoveDoctor.Location = new Point(330, 9);
        btnRemoveDoctor.Name = "btnRemoveDoctor";
        btnRemoveDoctor.Size = new Size(150, 30);
        btnRemoveDoctor.TabIndex = 2;
        btnRemoveDoctor.Text = "Удалить врача";
        btnRemoveDoctor.UseVisualStyleBackColor = true;
        btnRemoveDoctor.Click += btnRemoveDoctor_Click;
        // 
        // tabPatients
        // 
        tabPatients.Controls.Add(dgvPatients);
        tabPatients.Controls.Add(panelPatientsTop);
        tabPatients.Controls.Add(panelPatientsBottom);
        tabPatients.Location = new Point(4, 24);
        tabPatients.Name = "tabPatients";
        tabPatients.Padding = new Padding(3);
        tabPatients.Size = new Size(992, 506);
        tabPatients.TabIndex = 1;
        tabPatients.Text = "Пациенты";
        tabPatients.UseVisualStyleBackColor = true;
        // 
        // dgvPatients
        // 
        dgvPatients.AllowUserToAddRows = false;
        dgvPatients.AllowUserToDeleteRows = false;
        dgvPatients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPatients.BackgroundColor = SystemColors.Window;
        dgvPatients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPatients.Dock = DockStyle.Fill;
        dgvPatients.Location = new Point(3, 47);
        dgvPatients.MultiSelect = false;
        dgvPatients.Name = "dgvPatients";
        dgvPatients.ReadOnly = true;
        dgvPatients.RowHeadersVisible = false;
        dgvPatients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPatients.Size = new Size(986, 408);
        dgvPatients.TabIndex = 1;
        // 
        // panelPatientsTop
        // 
        panelPatientsTop.Controls.Add(lblSearch);
        panelPatientsTop.Controls.Add(txtSearch);
        panelPatientsTop.Dock = DockStyle.Top;
        panelPatientsTop.Location = new Point(3, 3);
        panelPatientsTop.Name = "panelPatientsTop";
        panelPatientsTop.Size = new Size(986, 44);
        panelPatientsTop.TabIndex = 0;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(10, 13);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(48, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Поиск:";
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(70, 10);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "ФИО или телефон";
        txtSearch.Size = new Size(300, 23);
        txtSearch.TabIndex = 1;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // panelPatientsBottom
        // 
        panelPatientsBottom.Controls.Add(btnAddPatient);
        panelPatientsBottom.Controls.Add(btnEditPatient);
        panelPatientsBottom.Controls.Add(btnRemovePatient);
        panelPatientsBottom.Dock = DockStyle.Bottom;
        panelPatientsBottom.Location = new Point(3, 455);
        panelPatientsBottom.Name = "panelPatientsBottom";
        panelPatientsBottom.Size = new Size(986, 48);
        panelPatientsBottom.TabIndex = 2;
        // 
        // btnAddPatient
        // 
        btnAddPatient.Location = new Point(10, 9);
        btnAddPatient.Name = "btnAddPatient";
        btnAddPatient.Size = new Size(160, 30);
        btnAddPatient.TabIndex = 0;
        btnAddPatient.Text = "Добавить пациента";
        btnAddPatient.UseVisualStyleBackColor = true;
        btnAddPatient.Click += btnAddPatient_Click;
        // 
        // btnEditPatient
        // 
        btnEditPatient.Location = new Point(180, 9);
        btnEditPatient.Name = "btnEditPatient";
        btnEditPatient.Size = new Size(160, 30);
        btnEditPatient.TabIndex = 1;
        btnEditPatient.Text = "Изменить пациента";
        btnEditPatient.UseVisualStyleBackColor = true;
        btnEditPatient.Click += btnEditPatient_Click;
        // 
        // btnRemovePatient
        // 
        btnRemovePatient.Location = new Point(350, 9);
        btnRemovePatient.Name = "btnRemovePatient";
        btnRemovePatient.Size = new Size(160, 30);
        btnRemovePatient.TabIndex = 2;
        btnRemovePatient.Text = "Удалить пациента";
        btnRemovePatient.UseVisualStyleBackColor = true;
        btnRemovePatient.Click += btnRemovePatient_Click;
        // 
        // tabAppointments
        // 
        tabAppointments.Controls.Add(dgvAppointments);
        tabAppointments.Controls.Add(panelAppointmentsTop);
        tabAppointments.Controls.Add(panelAppointmentsBottom);
        tabAppointments.Location = new Point(4, 24);
        tabAppointments.Name = "tabAppointments";
        tabAppointments.Padding = new Padding(3);
        tabAppointments.Size = new Size(992, 506);
        tabAppointments.TabIndex = 2;
        tabAppointments.Text = "Записи";
        tabAppointments.UseVisualStyleBackColor = true;
        // 
        // dgvAppointments
        // 
        dgvAppointments.AllowUserToAddRows = false;
        dgvAppointments.AllowUserToDeleteRows = false;
        dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAppointments.BackgroundColor = SystemColors.Window;
        dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAppointments.Dock = DockStyle.Fill;
        dgvAppointments.Location = new Point(3, 47);
        dgvAppointments.MultiSelect = false;
        dgvAppointments.Name = "dgvAppointments";
        dgvAppointments.ReadOnly = true;
        dgvAppointments.RowHeadersVisible = false;
        dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAppointments.Size = new Size(986, 408);
        dgvAppointments.TabIndex = 1;
        // 
        // panelAppointmentsTop
        // 
        panelAppointmentsTop.Controls.Add(chkOnlyActive);
        panelAppointmentsTop.Dock = DockStyle.Top;
        panelAppointmentsTop.Location = new Point(3, 3);
        panelAppointmentsTop.Name = "panelAppointmentsTop";
        panelAppointmentsTop.Size = new Size(986, 44);
        panelAppointmentsTop.TabIndex = 0;
        // 
        // chkOnlyActive
        // 
        chkOnlyActive.AutoSize = true;
        chkOnlyActive.Location = new Point(10, 12);
        chkOnlyActive.Name = "chkOnlyActive";
        chkOnlyActive.Size = new Size(118, 19);
        chkOnlyActive.TabIndex = 0;
        chkOnlyActive.Text = "Только активные";
        chkOnlyActive.UseVisualStyleBackColor = true;
        chkOnlyActive.CheckedChanged += chkOnlyActive_CheckedChanged;
        // 
        // panelAppointmentsBottom
        // 
        panelAppointmentsBottom.Controls.Add(btnBook);
        panelAppointmentsBottom.Controls.Add(btnCancelAppointment);
        panelAppointmentsBottom.Dock = DockStyle.Bottom;
        panelAppointmentsBottom.Location = new Point(3, 455);
        panelAppointmentsBottom.Name = "panelAppointmentsBottom";
        panelAppointmentsBottom.Size = new Size(986, 48);
        panelAppointmentsBottom.TabIndex = 2;
        // 
        // btnBook
        // 
        btnBook.Location = new Point(10, 9);
        btnBook.Name = "btnBook";
        btnBook.Size = new Size(170, 30);
        btnBook.TabIndex = 0;
        btnBook.Text = "Записать на приём";
        btnBook.UseVisualStyleBackColor = true;
        btnBook.Click += btnBook_Click;
        // 
        // btnCancelAppointment
        // 
        btnCancelAppointment.Location = new Point(190, 9);
        btnCancelAppointment.Name = "btnCancelAppointment";
        btnCancelAppointment.Size = new Size(170, 30);
        btnCancelAppointment.TabIndex = 1;
        btnCancelAppointment.Text = "Отменить запись";
        btnCancelAppointment.UseVisualStyleBackColor = true;
        btnCancelAppointment.Click += btnCancelAppointment_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 540);
        Controls.Add(tabMain);
        Controls.Add(statusStripMain);
        Controls.Add(menuStripMain);
        MainMenuStrip = menuStripMain;
        MinimumSize = new Size(820, 460);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Поликлиника";
        Load += MainForm_Load;
        menuStripMain.ResumeLayout(false);
        menuStripMain.PerformLayout();
        statusStripMain.ResumeLayout(false);
        statusStripMain.PerformLayout();
        tabMain.ResumeLayout(false);
        tabDoctors.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvDoctors).EndInit();
        panelDoctorsBottom.ResumeLayout(false);
        tabPatients.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPatients).EndInit();
        panelPatientsTop.ResumeLayout(false);
        panelPatientsTop.PerformLayout();
        panelPatientsBottom.ResumeLayout(false);
        tabAppointments.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
        panelAppointmentsTop.ResumeLayout(false);
        panelAppointmentsTop.PerformLayout();
        panelAppointmentsBottom.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStripMain;
    private ToolStripMenuItem miFile;
    private ToolStripMenuItem miSave;
    private ToolStripSeparator miSeparator;
    private ToolStripMenuItem miExit;
    private ToolStripMenuItem miHelp;
    private ToolStripMenuItem miAbout;
    private StatusStrip statusStripMain;
    private ToolStripStatusLabel lblStatus;
    private TabControl tabMain;
    private TabPage tabDoctors;
    private DataGridView dgvDoctors;
    private Panel panelDoctorsBottom;
    private Button btnAddDoctor;
    private Button btnEditDoctor;
    private Button btnRemoveDoctor;
    private TabPage tabPatients;
    private DataGridView dgvPatients;
    private Panel panelPatientsTop;
    private Label lblSearch;
    private TextBox txtSearch;
    private Panel panelPatientsBottom;
    private Button btnAddPatient;
    private Button btnEditPatient;
    private Button btnRemovePatient;
    private TabPage tabAppointments;
    private DataGridView dgvAppointments;
    private Panel panelAppointmentsTop;
    private CheckBox chkOnlyActive;
    private Panel panelAppointmentsBottom;
    private Button btnBook;
    private Button btnCancelAppointment;
}
