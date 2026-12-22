namespace PrintShop
{
    partial class CustomerForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblType = new Label();
            cmbType = new ComboBox();
            lblName = new Label();
            txtName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            //
            // lblType
            //
            lblType.AutoSize = true;
            lblType.Location = new Point(16, 12);
            lblType.Name = "lblType";
            lblType.Size = new Size(104, 23);
            lblType.Text = "Тип клиента";
            //
            // cmbType
            //
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.AddRange(new object[] { "Физ. лицо", "Организация" });
            cmbType.Location = new Point(16, 36);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(288, 31);
            cmbType.TabIndex = 0;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(16, 76);
            lblName.Name = "lblName";
            lblName.Size = new Size(145, 23);
            lblName.Text = "Имя или название";
            //
            // txtName
            //
            txtName.Location = new Point(16, 100);
            txtName.Name = "txtName";
            txtName.Size = new Size(288, 30);
            txtName.TabIndex = 1;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(16, 140);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(77, 23);
            lblPhone.Text = "Телефон";
            //
            // txtPhone
            //
            txtPhone.Location = new Point(16, 164);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(288, 30);
            txtPhone.TabIndex = 2;
            //
            // btnSave
            //
            btnSave.BackColor = Color.FromArgb(47, 93, 138);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(184, 210);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 36);
            btnSave.TabIndex = 3;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            //
            // CustomerForm
            //
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(320, 262);
            Controls.Add(lblType);
            Controls.Add(cmbType);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CustomerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Новый клиент";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblType;
        private ComboBox cmbType;
        private Label lblName;
        private TextBox txtName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Button btnSave;
    }
}
