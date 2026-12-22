using Microsoft.Data.Sqlite;
using PrintShop.Models;

namespace PrintShop.Data;

/// <summary>
/// РЕПОЗИТОРИЙ ЗАКАЗОВ: таблицы Orders, OrderItems (позиции) и Payments (оплаты).
/// Реализует обобщённый интерфейс IRepository для типа Order.
/// </summary>
public class OrderRepository : IRepository<Order>
{
    private readonly Database _db;
    private readonly CustomerRepository _customers;

    public OrderRepository(Database db, CustomerRepository customers)
    {
        _db = db;
        _customers = customers;
    }

    public List<Order> GetAll()
    {
        // Сначала загружаем клиентов, чтобы по CustomerId найти объект клиента.
        List<Customer> customers = _customers.GetAll();

        List<Order> orders = new List<Order>();
        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Id, CustomerId, Status, CreatedAt FROM Orders ORDER BY Id DESC";
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            int customerId = reader.GetInt32(1);
            Customer customer = customers.First(c => c.Id == customerId);   // LINQ: первый подходящий

            Order order = new Order(customer);
            order.Id = reader.GetInt32(0);
            order.CreatedAt = DateTime.Parse(reader.GetString(3));
            LoadItems(connection, order);
            LoadPayments(connection, order);
            order.LoadStatus((OrderStatus)reader.GetInt32(2));   // число из базы → enum
            orders.Add(order);
        }
        return orders;
    }

    /// <summary>Загружает позиции заказа и создаёт изделие нужного класса по полю Kind.</summary>
    private void LoadItems(SqliteConnection connection, Order order)
    {
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Kind, Quantity, Format, Width, Height FROM OrderItems WHERE OrderId = $id";
        command.Parameters.AddWithValue("$id", order.Id);
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            PrintProduct product;
            string kind = reader.GetString(0);
            if (kind == "Flyer")
                product = new Flyer { Format = reader.GetString(2) };
            else if (kind == "Banner")
                product = new Banner { Width = reader.GetDecimal(3), Height = reader.GetDecimal(4) };
            else
                product = new BusinessCard();
            product.Quantity = reader.GetInt32(1);
            order.AddItem(product);
        }
    }

    private void LoadPayments(SqliteConnection connection, Order order)
    {
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Amount, PaidAt FROM Payments WHERE OrderId = $id";
        command.Parameters.AddWithValue("$id", order.Id);
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            Payment payment = new Payment { Id = reader.GetInt32(0), Amount = reader.GetDecimal(1) };
            payment.PaidAt = DateTime.Parse(reader.GetString(2));
            order.AddPayment(payment);
        }
    }

    /// <summary>
    /// Сохраняет новый заказ вместе со всеми позициями.
    /// ТРАНЗАКЦИЯ: либо сохранится всё, либо (при ошибке) ничего.
    /// </summary>
    public void Add(Order order)
    {
        order.Validate();   // пустой заказ сохранить нельзя

        using SqliteConnection connection = _db.Open();
        using SqliteTransaction transaction = connection.BeginTransaction();

        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO Orders (CustomerId, Status, CreatedAt) VALUES ($customer, $status, $date);
                                SELECT last_insert_rowid();";
        command.Parameters.AddWithValue("$customer", order.Customer.Id);
        command.Parameters.AddWithValue("$status", (int)order.Status);
        command.Parameters.AddWithValue("$date", order.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
        order.Id = (int)(long)command.ExecuteScalar()!;   // номер, который база дала новому заказу

        foreach (PrintProduct product in order.Items)
            AddItem(connection, order.Id, product);

        transaction.Commit();   // подтверждаем все изменения
    }

    /// <summary>Сохраняет одну позицию. Параметры зависят от класса изделия ("is" проверяет настоящий тип).</summary>
    private void AddItem(SqliteConnection connection, int orderId, PrintProduct product)
    {
        string kind = "BusinessCard";
        object format = DBNull.Value, width = DBNull.Value, height = DBNull.Value;
        if (product is Flyer flyer)
        {
            kind = "Flyer";
            format = flyer.Format;
        }
        else if (product is Banner banner)
        {
            kind = "Banner";
            width = banner.Width;
            height = banner.Height;
        }

        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO OrderItems (OrderId, Kind, Quantity, Format, Width, Height)
                                VALUES ($order, $kind, $quantity, $format, $width, $height)";
        command.Parameters.AddWithValue("$order", orderId);
        command.Parameters.AddWithValue("$kind", kind);
        command.Parameters.AddWithValue("$quantity", product.Quantity);
        command.Parameters.AddWithValue("$format", format);
        command.Parameters.AddWithValue("$width", width);
        command.Parameters.AddWithValue("$height", height);
        command.ExecuteNonQuery();
    }

    /// <summary>Удаляет заказ вместе с его позициями и оплатами.</summary>
    public void Delete(int id)
    {
        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"DELETE FROM Payments   WHERE OrderId = $id;
                                DELETE FROM OrderItems WHERE OrderId = $id;
                                DELETE FROM Orders     WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    /// <summary>Сохраняет новый статус заказа.</summary>
    public void UpdateStatus(Order order)
    {
        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE Orders SET Status = $status WHERE Id = $id";
        command.Parameters.AddWithValue("$status", (int)order.Status);
        command.Parameters.AddWithValue("$id", order.Id);
        command.ExecuteNonQuery();
    }

    /// <summary>Принимает оплату: сначала заказ проверяет правила, потом сохраняем в базу.</summary>
    public void AddPayment(Order order, Payment payment)
    {
        order.AddPayment(payment);   // бросит OrderValidationException, если сумма больше долга

        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Payments (OrderId, Amount, PaidAt) VALUES ($order, $amount, $date)";
        command.Parameters.AddWithValue("$order", order.Id);
        command.Parameters.AddWithValue("$amount", payment.Amount);
        command.Parameters.AddWithValue("$date", payment.PaidAt.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
    }
}
