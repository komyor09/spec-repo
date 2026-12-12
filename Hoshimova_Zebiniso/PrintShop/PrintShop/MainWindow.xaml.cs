using System.Windows;
using PrintShop.Models;

namespace PrintShop;

/// <summary>
/// Главное окно. Каждая кнопка в MainWindow.xaml связана с методом здесь
/// (например, Click="NewOrder_Click" → метод NewOrder_Click).
/// </summary>
public partial class MainWindow : Window
{
    // Объект для работы с базой данных. Создаётся один раз при открытии окна.
    private readonly Database _db = new Database("printshop.db");

    public MainWindow()
    {
        InitializeComponent();   // создаёт кнопки и таблицы из MainWindow.xaml
        RefreshTables();
    }

    /// <summary>Заново загружает данные из базы и показывает их в таблицах.</summary>
    private void RefreshTables()
    {
        List<Order> orders = _db.GetOrders();
        OrdersGrid.ItemsSource = orders;
        CustomersGrid.ItemsSource = _db.GetCustomers();

        // Считаем общую сумму всех заказов, кроме отменённых.
        decimal total = 0;
        foreach (Order order in orders)
        {
            if (order.Status != OrderStatus.Cancelled)
                total += order.GetPrice();
        }
        TotalText.Text = "Заказов: " + orders.Count + "   Общая сумма: " + total.ToString("N2") + " сом";
    }

    // ===================== ЗАКАЗЫ =====================

    private void NewOrder_Click(object sender, RoutedEventArgs e)
    {
        List<Customer> customers = _db.GetCustomers();
        if (customers.Count == 0)
        {
            MessageBox.Show("Сначала добавьте клиента.");
            return;
        }

        OrderWindow window = new OrderWindow(customers);
        if (window.ShowDialog() == true)        // true — пользователь нажал "Сохранить"
        {
            _db.AddOrder(window.Result!);
            RefreshTables();
        }
    }

    private void NextStatus_Click(object sender, RoutedEventArgs e)
    {
        // "as Order" — берём выбранную строку как заказ (null, если ничего не выбрано).
        Order? order = OrdersGrid.SelectedItem as Order;
        if (order == null)
        {
            MessageBox.Show("Выберите заказ в таблице.");
            return;
        }

        try
        {
            order.NextStatus();       // сам заказ проверяет, можно ли перейти дальше
            _db.UpdateStatus(order);  // сохраняем в базу
            RefreshTables();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void CancelOrder_Click(object sender, RoutedEventArgs e)
    {
        Order? order = OrdersGrid.SelectedItem as Order;
        if (order == null)
        {
            MessageBox.Show("Выберите заказ в таблице.");
            return;
        }

        try
        {
            order.Cancel();
            _db.UpdateStatus(order);
            RefreshTables();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    // ===================== КЛИЕНТЫ =====================

    private void AddCustomer_Click(object sender, RoutedEventArgs e)
    {
        CustomerWindow window = new CustomerWindow();
        if (window.ShowDialog() == true)
        {
            _db.AddCustomer(window.Result!);
            RefreshTables();
        }
    }

    private void DeleteCustomer_Click(object sender, RoutedEventArgs e)
    {
        Customer? customer = CustomersGrid.SelectedItem as Customer;
        if (customer == null)
        {
            MessageBox.Show("Выберите клиента в таблице.");
            return;
        }

        try
        {
            _db.DeleteCustomer(customer.Id);
            RefreshTables();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
