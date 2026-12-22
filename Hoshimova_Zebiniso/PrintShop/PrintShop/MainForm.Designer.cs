namespace PrintShop
{
    partial class MainForm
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            tabControl = new TabControl();
            tabOrders = new TabPage();
            tabCustomers = new TabPage();
            tabReport = new TabPage();
            btnNewOrder = new Button();
            btnNextStatus = new Button();
            btnCancelOrder = new Button();
            btnDeleteOrder = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblPayment = new Label();
            txtPayment = new TextBox();
            btnAddPayment = new Button();
            gridOrders = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            colCustomer = new DataGridViewTextBoxColumn();
            colProducts = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colPaid = new DataGridViewTextBoxColumn();
            colDebt = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            lblTotal = new Label();
            btnAddCustomer = new Button();
            btnDeleteCustomer = new Button();
            gridCustomers = new DataGridView();
            colType = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            lblReport = new Label();
            gridReport = new DataGridView();
            colKind = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colRevenue = new DataGridViewTextBoxColumn();
            tabControl.SuspendLayout();
            tabOrders.SuspendLayout();
            tabCustomers.SuspendLayout();
            tabReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridReport).BeginInit();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl.Controls.Add(tabOrders);
            tabControl.Controls.Add(tabCustomers);
            tabControl.Controls.Add(tabReport);
            tabControl.Location = new Point(8, 8);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1006, 544);
            tabControl.TabIndex = 0;
            // 
            // tabOrders
            // 
            tabOrders.Controls.Add(btnNewOrder);
            tabOrders.Controls.Add(btnNextStatus);
            tabOrders.Controls.Add(btnCancelOrder);
            tabOrders.Controls.Add(btnDeleteOrder);
            tabOrders.Controls.Add(lblSearch);
            tabOrders.Controls.Add(txtSearch);
            tabOrders.Controls.Add(lblPayment);
            tabOrders.Controls.Add(txtPayment);
            tabOrders.Controls.Add(btnAddPayment);
            tabOrders.Controls.Add(gridOrders);
            tabOrders.Controls.Add(lblTotal);
            tabOrders.Location = new Point(4, 32);
            tabOrders.Name = "tabOrders";
            tabOrders.Padding = new Padding(3);
            tabOrders.Size = new Size(998, 508);
            tabOrders.TabIndex = 0;
            tabOrders.Text = "Заказы";
            tabOrders.UseVisualStyleBackColor = true;
            // 
            // tabCustomers
            // 
            tabCustomers.Controls.Add(btnAddCustomer);
            tabCustomers.Controls.Add(btnDeleteCustomer);
            tabCustomers.Controls.Add(gridCustomers);
            tabCustomers.Location = new Point(4, 32);
            tabCustomers.Name = "tabCustomers";
            tabCustomers.Padding = new Padding(3);
            tabCustomers.Size = new Size(998, 508);
            tabCustomers.TabIndex = 1;
            tabCustomers.Text = "Клиенты";
            tabCustomers.UseVisualStyleBackColor = true;
            // 
            // tabReport
            // 
            tabReport.Controls.Add(lblReport);
            tabReport.Controls.Add(gridReport);
            tabReport.Location = new Point(4, 32);
            tabReport.Name = "tabReport";
            tabReport.Padding = new Padding(3);
            tabReport.Size = new Size(998, 508);
            tabReport.TabIndex = 2;
            tabReport.Text = "Отчёт";
            tabReport.UseVisualStyleBackColor = true;
            // 
            // btnNewOrder
            // 
            btnNewOrder.BackColor = Color.FromArgb(47, 93, 138);
            btnNewOrder.FlatStyle = FlatStyle.Flat;
            btnNewOrder.ForeColor = Color.White;
            btnNewOrder.Location = new Point(8, 8);
            btnNewOrder.Name = "btnNewOrder";
            btnNewOrder.Size = new Size(130, 34);
            btnNewOrder.TabIndex = 0;
            btnNewOrder.Text = "Новый заказ";
            btnNewOrder.UseVisualStyleBackColor = false;
            btnNewOrder.Click += btnNewOrder_Click;
            // 
            // btnNextStatus
            // 
            btnNextStatus.BackColor = Color.FromArgb(47, 93, 138);
            btnNextStatus.FlatStyle = FlatStyle.Flat;
            btnNextStatus.ForeColor = Color.White;
            btnNextStatus.Location = new Point(144, 8);
            btnNextStatus.Name = "btnNextStatus";
            btnNextStatus.Size = new Size(150, 34);
            btnNextStatus.TabIndex = 1;
            btnNextStatus.Text = "Следующий этап";
            btnNextStatus.UseVisualStyleBackColor = false;
            btnNextStatus.Click += btnNextStatus_Click;
            // 
            // btnCancelOrder
            // 
            btnCancelOrder.BackColor = Color.FromArgb(192, 57, 43);
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(300, 8);
            btnCancelOrder.Name = "btnCancelOrder";
            btnCancelOrder.Size = new Size(150, 34);
            btnCancelOrder.TabIndex = 2;
            btnCancelOrder.Text = "Отменить заказ";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;
            // 
            // btnDeleteOrder
            // 
            btnDeleteOrder.BackColor = Color.FromArgb(123, 36, 28);
            btnDeleteOrder.FlatStyle = FlatStyle.Flat;
            btnDeleteOrder.ForeColor = Color.White;
            btnDeleteOrder.Location = new Point(456, 8);
            btnDeleteOrder.Name = "btnDeleteOrder";
            btnDeleteOrder.Size = new Size(140, 34);
            btnDeleteOrder.TabIndex = 3;
            btnDeleteOrder.Text = "Удалить заказ";
            btnDeleteOrder.UseVisualStyleBackColor = false;
            btnDeleteOrder.Click += btnDeleteOrder_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(8, 55);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(140, 23);
            lblSearch.Text = "Поиск по клиенту:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(152, 52);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 30);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblPayment
            // 
            lblPayment.AutoSize = true;
            lblPayment.Location = new Point(380, 55);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(140, 23);
            lblPayment.Text = "Сумма оплаты:";
            // 
            // txtPayment
            // 
            txtPayment.Location = new Point(500, 52);
            txtPayment.Name = "txtPayment";
            txtPayment.Size = new Size(100, 30);
            txtPayment.TabIndex = 5;
            // 
            // btnAddPayment
            // 
            btnAddPayment.BackColor = Color.FromArgb(30, 132, 73);
            btnAddPayment.FlatStyle = FlatStyle.Flat;
            btnAddPayment.ForeColor = Color.White;
            btnAddPayment.Location = new Point(608, 50);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(150, 34);
            btnAddPayment.TabIndex = 6;
            btnAddPayment.Text = "Принять оплату";
            btnAddPayment.UseVisualStyleBackColor = false;
            btnAddPayment.Click += btnAddPayment_Click;
            // 
            // gridOrders
            // 
            gridOrders.AllowUserToAddRows = false;
            gridOrders.AllowUserToDeleteRows = false;
            gridOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridOrders.BackgroundColor = Color.White;
            gridOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridOrders.Columns.AddRange(new DataGridViewColumn[] { colId, colDate, colCustomer, colProducts, colPrice, colPaid, colDebt, colStatus });
            gridOrders.Location = new Point(8, 94);
            gridOrders.MultiSelect = false;
            gridOrders.Name = "gridOrders";
            gridOrders.ReadOnly = true;
            gridOrders.RowHeadersVisible = false;
            gridOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridOrders.Size = new Size(982, 372);
            gridOrders.TabIndex = 7;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "№";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 45;
            // 
            // colDate
            // 
            colDate.DataPropertyName = "CreatedAt";
            dataGridViewCellStyle1.Format = "dd.MM.yyyy";
            colDate.DefaultCellStyle = dataGridViewCellStyle1;
            colDate.HeaderText = "Дата";
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            colDate.Width = 95;
            // 
            // colCustomer
            // 
            colCustomer.DataPropertyName = "CustomerName";
            colCustomer.HeaderText = "Клиент";
            colCustomer.Name = "colCustomer";
            colCustomer.ReadOnly = true;
            colCustomer.Width = 160;
            // 
            // colProducts
            // 
            colProducts.DataPropertyName = "ProductText";
            colProducts.HeaderText = "Изделия";
            colProducts.Name = "colProducts";
            colProducts.ReadOnly = true;
            colProducts.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            dataGridViewCellStyle2.Format = "N2";
            colPrice.DefaultCellStyle = dataGridViewCellStyle2;
            colPrice.HeaderText = "Цена, сом";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            colPrice.Width = 95;
            // 
            // colPaid
            // 
            colPaid.DataPropertyName = "PaidAmount";
            dataGridViewCellStyle3.Format = "N2";
            colPaid.DefaultCellStyle = dataGridViewCellStyle3;
            colPaid.HeaderText = "Оплачено";
            colPaid.Name = "colPaid";
            colPaid.ReadOnly = true;
            colPaid.Width = 95;
            // 
            // colDebt
            // 
            colDebt.DataPropertyName = "Debt";
            dataGridViewCellStyle4.Format = "N2";
            colDebt.DefaultCellStyle = dataGridViewCellStyle4;
            colDebt.HeaderText = "Долг";
            colDebt.Name = "colDebt";
            colDebt.ReadOnly = true;
            colDebt.Width = 90;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "StatusName";
            colStatus.HeaderText = "Статус";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 90;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.Location = new Point(8, 474);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(140, 23);
            lblTotal.Text = "";
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.BackColor = Color.FromArgb(47, 93, 138);
            btnAddCustomer.FlatStyle = FlatStyle.Flat;
            btnAddCustomer.ForeColor = Color.White;
            btnAddCustomer.Location = new Point(8, 8);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(160, 34);
            btnAddCustomer.TabIndex = 0;
            btnAddCustomer.Text = "Добавить клиента";
            btnAddCustomer.UseVisualStyleBackColor = false;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // btnDeleteCustomer
            // 
            btnDeleteCustomer.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteCustomer.FlatStyle = FlatStyle.Flat;
            btnDeleteCustomer.ForeColor = Color.White;
            btnDeleteCustomer.Location = new Point(174, 8);
            btnDeleteCustomer.Name = "btnDeleteCustomer";
            btnDeleteCustomer.Size = new Size(160, 34);
            btnDeleteCustomer.TabIndex = 1;
            btnDeleteCustomer.Text = "Удалить клиента";
            btnDeleteCustomer.UseVisualStyleBackColor = false;
            btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            // 
            // gridCustomers
            // 
            gridCustomers.AllowUserToAddRows = false;
            gridCustomers.AllowUserToDeleteRows = false;
            gridCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridCustomers.BackgroundColor = Color.White;
            gridCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridCustomers.Columns.AddRange(new DataGridViewColumn[] { colType, colName, colPhone });
            gridCustomers.Location = new Point(8, 50);
            gridCustomers.MultiSelect = false;
            gridCustomers.Name = "gridCustomers";
            gridCustomers.ReadOnly = true;
            gridCustomers.RowHeadersVisible = false;
            gridCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCustomers.Size = new Size(982, 450);
            gridCustomers.TabIndex = 2;
            // 
            // colType
            // 
            colType.DataPropertyName = "TypeName";
            colType.HeaderText = "Тип";
            colType.Name = "colType";
            colType.ReadOnly = true;
            colType.Width = 120;
            // 
            // colName
            // 
            colName.DataPropertyName = "Name";
            colName.HeaderText = "Имя / название";
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            // 
            // colPhone
            // 
            colPhone.DataPropertyName = "Phone";
            colPhone.HeaderText = "Телефон";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            colPhone.Width = 180;
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReport.Location = new Point(8, 10);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(140, 23);
            lblReport.Text = "";
            // 
            // gridReport
            // 
            gridReport.AllowUserToAddRows = false;
            gridReport.AllowUserToDeleteRows = false;
            gridReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridReport.BackgroundColor = Color.White;
            gridReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridReport.Columns.AddRange(new DataGridViewColumn[] { colKind, colQuantity, colRevenue });
            gridReport.Location = new Point(8, 44);
            gridReport.MultiSelect = false;
            gridReport.Name = "gridReport";
            gridReport.ReadOnly = true;
            gridReport.RowHeadersVisible = false;
            gridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridReport.Size = new Size(982, 456);
            gridReport.TabIndex = 0;
            // 
            // colKind
            // 
            colKind.DataPropertyName = "Kind";
            colKind.HeaderText = "Вид продукции";
            colKind.Name = "colKind";
            colKind.ReadOnly = true;
            colKind.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "Напечатано, шт.";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 160;
            // 
            // colRevenue
            // 
            colRevenue.DataPropertyName = "Revenue";
            dataGridViewCellStyle5.Format = "N2";
            colRevenue.DefaultCellStyle = dataGridViewCellStyle5;
            colRevenue.HeaderText = "Выручка, сом";
            colRevenue.Name = "colRevenue";
            colRevenue.ReadOnly = true;
            colRevenue.Width = 160;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1022, 560);
            Controls.Add(tabControl);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Типография";
            tabControl.ResumeLayout(false);
            tabOrders.ResumeLayout(false);
            tabOrders.PerformLayout();
            tabCustomers.ResumeLayout(false);
            tabReport.ResumeLayout(false);
            tabReport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridOrders).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridReport).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl;
        private TabPage tabOrders;
        private TabPage tabCustomers;
        private TabPage tabReport;
        private Button btnNewOrder;
        private Button btnNextStatus;
        private Button btnCancelOrder;
        private Button btnDeleteOrder;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblPayment;
        private TextBox txtPayment;
        private Button btnAddPayment;
        private DataGridView gridOrders;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colDate;
        private DataGridViewTextBoxColumn colCustomer;
        private DataGridViewTextBoxColumn colProducts;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colPaid;
        private DataGridViewTextBoxColumn colDebt;
        private DataGridViewTextBoxColumn colStatus;
        private Label lblTotal;
        private Button btnAddCustomer;
        private Button btnDeleteCustomer;
        private DataGridView gridCustomers;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
        private Label lblReport;
        private DataGridView gridReport;
        private DataGridViewTextBoxColumn colKind;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colRevenue;
    }
}
