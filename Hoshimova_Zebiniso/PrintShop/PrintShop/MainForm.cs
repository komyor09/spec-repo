using PrintShop.Data;
using PrintShop.Models;

namespace PrintShop;

/// <summary>
/// Главное окно. Кнопки, таблицы и вкладки созданы в дизайнере (MainForm.Designer.cs),
/// а здесь — что происходит при нажатии кнопок.
/// Окно не пишет SQL само — оно вызывает репозитории.
/// </summary>
public partial class MainForm : Form
{
    private readonly CustomerRepository _customerRepo;
    private readonly OrderRepository _orderRepo;
    private readonly User _user;              // кто вошёл в программу
    private List<Order> _allOrders = new List<Order>();

    public MainForm(Database db, User user)
    {
        InitializeComponent();   // создаёт элементы окна из MainForm.Designer.cs
        _user = user;
        _customerRepo = new CustomerRepository(db);
        _orderRepo = new OrderRepository(db, _customerRepo);

        // Колонки таблиц заданы в дизайнере — не создавать их автоматически.
        gridOrders.AutoGenerateColumns = false;
        gridCustomers.AutoGenerateColumns = false;
        gridReport.AutoGenerateColumns = false;

        Text = "Типография — " + user.Login + " (" + user.RoleName + ")";

        // Менеджеру недоступны удаление и отчёт.
        if (!_user.IsAdmin)
        {
            btnDeleteOrder.Visible = false;
            btnDeleteCustomer.Visible = false;
            tabControl.TabPages.Remove(tabReport);
        }

        RefreshTables();
    }

    /// <summary>Заново загружает данные из базы и показывает их в таблицах.</summary>
    private void RefreshTables()
    {
        _allOrders = _orderRepo.GetAll();

        // Подписываемся на событие каждого заказа: при смене статуса вызовется Order_StatusChanged.
        foreach (Order order in _allOrders)
            order.StatusChanged += Order_StatusChanged;

        ShowOrders();
        gridCustomers.DataSource = _customerRepo.GetAll();

        lblTotal.Text = "Заказов: " + _allOrders.Count
            + "   Общая сумма: " + Report.TotalRevenue(_allOrders).ToString("N2") + " сом"
            + "   Долг клиентов: " + Report.TotalDebt(_allOrders).ToString("N2") + " сом";

        gridReport.DataSource = Report.RevenueByKind(_allOrders);
        lblReport.Text = "Выручка по видам продукции (без отменённых заказов). Итого: "
            + Report.TotalRevenue(_allOrders).ToString("N2") + " сом";
    }

    /// <summary>Показывает заказы с учётом строки поиска.</summary>
    private void ShowOrders()
    {
        gridOrders.DataSource = Report.Search(_allOrders, txtSearch.Text);
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        ShowOrders();
    }

    /// <summary>ОБРАБОТЧИК СОБЫТИЯ StatusChanged: сохраняем новый статус и обновляем таблицы.</summary>
    private void Order_StatusChanged(Order order)
    {
        _orderRepo.UpdateStatus(order);
        RefreshTables();
    }

    /// <summary>
    /// ОБОБЩЁННЫЙ МЕТОД: берёт выбранную строку таблицы как объект типа T (Order или Customer).
    /// Если ничего не выбрано — показывает сообщение и возвращает null.
    /// </summary>
    private T? GetSelected<T>(DataGridView grid, string message) where T : class
    {
        T? item = grid.CurrentRow?.DataBoundItem as T;
        if (item == null)
            MessageBox.Show(message);
        return item;
    }

    // ===================== ЗАКАЗЫ =====================

    private void btnNewOrder_Click(object sender, EventArgs e)
    {
        List<Customer> customers = _customerRepo.GetAll();
        if (customers.Count == 0)
        {
            MessageBox.Show("Сначала добавьте клиента.");
            return;
        }

        OrderForm form = new OrderForm(customers);
        if (form.ShowDialog() == DialogResult.OK)        // OK — пользователь нажал "Сохранить"
        {
            _orderRepo.Add(form.Result!);
            RefreshTables();
        }
    }

    private void btnNextStatus_Click(object sender, EventArgs e)
    {
        Order? order = GetSelected<Order>(gridOrders, "Выберите заказ в таблице.");
        if (order == null)
            return;

        try
        {
            order.NextStatus();   // сам заказ проверяет правила; сохранение — в Order_StatusChanged
        }
        catch (OrderValidationException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnCancelOrder_Click(object sender, EventArgs e)
    {
        Order? order = GetSelected<Order>(gridOrders, "Выберите заказ в таблице.");
        if (order == null)
            return;

        if (MessageBox.Show("Отменить заказ №" + order.Id + "?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        try
        {
            order.Cancel();
        }
        catch (OrderValidationException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnDeleteOrder_Click(object sender, EventArgs e)
    {
        Order? order = GetSelected<Order>(gridOrders, "Выберите заказ в таблице.");
        if (order == null)
            return;

        if (MessageBox.Show("Удалить заказ №" + order.Id + " насовсем?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        _orderRepo.Delete(order.Id);
        RefreshTables();
    }

    private void btnAddPayment_Click(object sender, EventArgs e)
    {
        Order? order = GetSelected<Order>(gridOrders, "Выберите заказ в таблице.");
        if (order == null)
            return;

        try
        {
            Payment payment = new Payment();
            payment.Amount = decimal.Parse(txtPayment.Text.Replace('.', ','));   // свойство проверит, что сумма > 0
            _orderRepo.AddPayment(order, payment);
            txtPayment.Text = "";
            RefreshTables();
        }
        catch (FormatException)
        {
            MessageBox.Show("Введите сумму числом.");
        }
        catch (OrderValidationException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    // ===================== КЛИЕНТЫ =====================

    private void btnAddCustomer_Click(object sender, EventArgs e)
    {
        CustomerForm form = new CustomerForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            _customerRepo.Add(form.Result!);
            RefreshTables();
        }
    }

    private void btnDeleteCustomer_Click(object sender, EventArgs e)
    {
        Customer? customer = GetSelected<Customer>(gridCustomers, "Выберите клиента в таблице.");
        if (customer == null)
            return;

        try
        {
            _customerRepo.Delete(customer.Id);
            RefreshTables();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
