namespace PrintShop
{
    partial class OrderForm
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
            lblCustomer = new Label();
            cmbCustomer = new ComboBox();
            lblKind = new Label();
            cmbKind = new ComboBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            panelFormat = new Panel();
            lblFormat = new Label();
            cmbFormat = new ComboBox();
            panelSize = new Panel();
            lblWidth = new Label();
            txtWidth = new TextBox();
            lblHeight = new Label();
            txtHeight = new TextBox();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            lblItems = new Label();
            lstItems = new ListBox();
            lblPrice = new Label();
            btnSave = new Button();
            panelFormat.SuspendLayout();
            panelSize.SuspendLayout();
            SuspendLayout();
            //
            // lblCustomer
            //
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(16, 12);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(61, 23);
            lblCustomer.Text = "Клиент";
            //
            // cmbCustomer
            //
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Location = new Point(16, 36);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(348, 31);
            cmbCustomer.TabIndex = 0;
            //
            // lblKind
            //
            lblKind.AutoSize = true;
            lblKind.Location = new Point(16, 76);
            lblKind.Name = "lblKind";
            lblKind.Size = new Size(113, 23);
            lblKind.Text = "Что печатаем";
            //
            // cmbKind
            //
            cmbKind.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKind.Items.AddRange(new object[] { "Визитки", "Листовки", "Баннер" });
            cmbKind.Location = new Point(16, 100);
            cmbKind.Name = "cmbKind";
            cmbKind.Size = new Size(348, 31);
            cmbKind.TabIndex = 1;
            cmbKind.SelectedIndexChanged += cmbKind_SelectedIndexChanged;
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(16, 140);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(87, 23);
            lblQuantity.Text = "Тираж, шт.";
            //
            // txtQuantity
            //
            txtQuantity.Location = new Point(16, 164);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(348, 30);
            txtQuantity.TabIndex = 2;
            txtQuantity.Text = "100";
            //
            // panelFormat
            //
            panelFormat.Controls.Add(lblFormat);
            panelFormat.Controls.Add(cmbFormat);
            panelFormat.Location = new Point(16, 204);
            panelFormat.Name = "panelFormat";
            panelFormat.Size = new Size(348, 64);
            panelFormat.TabIndex = 3;
            //
            // lblFormat
            //
            lblFormat.AutoSize = true;
            lblFormat.Location = new Point(0, 0);
            lblFormat.Name = "lblFormat";
            lblFormat.Size = new Size(68, 23);
            lblFormat.Text = "Формат";
            //
            // cmbFormat
            //
            cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormat.Items.AddRange(new object[] { "A4", "A5", "A6" });
            cmbFormat.Location = new Point(0, 24);
            cmbFormat.Name = "cmbFormat";
            cmbFormat.Size = new Size(348, 31);
            cmbFormat.TabIndex = 0;
            //
            // panelSize
            //
            panelSize.Controls.Add(lblWidth);
            panelSize.Controls.Add(txtWidth);
            panelSize.Controls.Add(lblHeight);
            panelSize.Controls.Add(txtHeight);
            panelSize.Location = new Point(16, 204);
            panelSize.Name = "panelSize";
            panelSize.Size = new Size(348, 64);
            panelSize.TabIndex = 4;
            //
            // lblWidth
            //
            lblWidth.AutoSize = true;
            lblWidth.Location = new Point(0, 0);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(85, 23);
            lblWidth.Text = "Ширина, м";
            //
            // txtWidth
            //
            txtWidth.Location = new Point(0, 24);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(160, 30);
            txtWidth.TabIndex = 0;
            txtWidth.Text = "1";
            //
            // lblHeight
            //
            lblHeight.AutoSize = true;
            lblHeight.Location = new Point(188, 0);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(83, 23);
            lblHeight.Text = "Высота, м";
            //
            // txtHeight
            //
            txtHeight.Location = new Point(188, 24);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(160, 30);
            txtHeight.TabIndex = 1;
            txtHeight.Text = "1";
            //
            // btnAddItem
            //
            btnAddItem.BackColor = Color.FromArgb(30, 132, 73);
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(16, 278);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(170, 34);
            btnAddItem.TabIndex = 5;
            btnAddItem.Text = "Добавить в заказ";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            //
            // btnRemoveItem
            //
            btnRemoveItem.BackColor = Color.FromArgb(122, 135, 150);
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Location = new Point(194, 278);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(170, 34);
            btnRemoveItem.TabIndex = 6;
            btnRemoveItem.Text = "Убрать позицию";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            //
            // lblItems
            //
            lblItems.AutoSize = true;
            lblItems.Location = new Point(16, 324);
            lblItems.Name = "lblItems";
            lblItems.Size = new Size(129, 23);
            lblItems.Text = "Позиции заказа";
            //
            // lstItems
            //
            lstItems.Location = new Point(16, 348);
            lstItems.Name = "lstItems";
            lstItems.Size = new Size(348, 104);
            lstItems.TabIndex = 7;
            //
            // lblPrice
            //
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPrice.Location = new Point(16, 462);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(140, 23);
            lblPrice.Text = "Итого: 0,00 сом";
            //
            // btnSave
            //
            btnSave.BackColor = Color.FromArgb(47, 93, 138);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(204, 496);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 36);
            btnSave.TabIndex = 8;
            btnSave.Text = "Сохранить заказ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            //
            // OrderForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(380, 548);
            Controls.Add(lblCustomer);
            Controls.Add(cmbCustomer);
            Controls.Add(lblKind);
            Controls.Add(cmbKind);
            Controls.Add(lblQuantity);
            Controls.Add(txtQuantity);
            Controls.Add(panelFormat);
            Controls.Add(panelSize);
            Controls.Add(btnAddItem);
            Controls.Add(btnRemoveItem);
            Controls.Add(lblItems);
            Controls.Add(lstItems);
            Controls.Add(lblPrice);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Новый заказ";
            panelFormat.ResumeLayout(false);
            panelFormat.PerformLayout();
            panelSize.ResumeLayout(false);
            panelSize.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCustomer;
        private ComboBox cmbCustomer;
        private Label lblKind;
        private ComboBox cmbKind;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Panel panelFormat;
        private Label lblFormat;
        private ComboBox cmbFormat;
        private Panel panelSize;
        private Label lblWidth;
        private TextBox txtWidth;
        private Label lblHeight;
        private TextBox txtHeight;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private Label lblItems;
        private ListBox lstItems;
        private Label lblPrice;
        private Button btnSave;
    }
}
