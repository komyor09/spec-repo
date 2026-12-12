using Microsoft.Data.Sqlite;
using PrintShop.Models;

namespace PrintShop;

/// <summary>
/// РАБОТА С БАЗОЙ ДАННЫХ SQLite (файл printshop.db рядом с программой).
/// Две таблицы:
///   Customers — клиенты;
///   Orders    — заказы (в них же хранятся параметры изделия).
///
/// Все SQL-запросы спрятаны в этом классе (ИНКАПСУЛЯЦИЯ):
/// окна просто вызывают GetOrders(), AddOrder() и т.д.
/// </summary>
public class Database
{
    private readonly string _connectionString;

    public Database(string fileName)
    {
        _connectionString = "Data Source=" + fileName;
        CreateTables();
        AddDemoDataIfEmpty();
    }

    /// <summary>Открывает подключение к базе.</summary>
    private SqliteConnection Open()
    {
        SqliteConnection connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>Создаёт таблицы, если их ещё нет.</summary>
    private void CreateTables()
    {
        using SqliteConnection connection = Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS Customers (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Name      TEXT NOT NULL,
                Phone     TEXT NOT NULL,
                IsCompany INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Orders (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerId INTEGER NOT NULL,
                Kind       TEXT NOT NULL,
                Quantity   INTEGER NOT NULL,
                Format     TEXT,
                Width      REAL,
                Height     REAL,
                Status     INTEGER NOT NULL,
                CreatedAt  TEXT NOT NULL
            );";
        command.ExecuteNonQuery();
    }

    // ===================== КЛИЕНТЫ =====================

    public List<Customer> GetCustomers()
    {
        List<Customer> customers = new List<Customer>();
        using SqliteConnection connection = Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Phone, IsCompany FROM Customers ORDER BY Name";
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())   // читаем строки по одной
        {
            // По значению IsCompany создаём объект нужного класса.
            Customer customer;
            if (reader.GetInt32(3) == 1)
                customer = new CompanyCustomer();
            else
                customer = new PersonCustomer();

            customer.Id = reader.GetInt32(0);
            customer.Name = reader.GetString(1);
            customer.Phone = reader.GetString(2);
            customers.Add(customer);
        }
        return customers;
    }

    public void AddCustomer(Customer customer)
    {
        using SqliteConnection connection = Open();
        SqliteCommand command = connection.CreateCommand();
        // $name, $phone — параметры: значения подставляются безопасно (защита от SQL-инъекций).
        command.CommandText = "INSERT INTO Customers (Name, Phone, IsCompany) VALUES ($name, $phone, $company)";
        command.Parameters.AddWithValue("$name", customer.Name);
        command.Parameters.AddWithValue("$phone", customer.Phone);
        command.Parameters.AddWithValue("$company", customer is CompanyCustomer ? 1 : 0);
        command.ExecuteNonQuery();
    }

    public void DeleteCustomer(int customerId)
    {
        using SqliteConnection connection = Open();

        // Нельзя удалить клиента, у которого есть заказы.
        SqliteCommand check = connection.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Orders WHERE CustomerId = $id";
        check.Parameters.AddWithValue("$id", customerId);
        long count = (long)check.ExecuteScalar()!;
        if (count > 0)
            throw new InvalidOperationException("У этого клиента есть заказы — удалить его нельзя.");

        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Customers WHERE Id = $id";
        command.Parameters.AddWithValue("$id", customerId);
        command.ExecuteNonQuery();
    }

    // ===================== ЗАКАЗЫ =====================

    public List<Order> GetOrders()
    {
        // Сначала загружаем клиентов, чтобы по CustomerId найти объект клиента.
        List<Customer> customers = GetCustomers();

        List<Order> orders = new List<Order>();
        using SqliteConnection connection = Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Id, CustomerId, Kind, Quantity, Format, Width, Height, Status, CreatedAt FROM Orders ORDER BY Id DESC";
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            int customerId = reader.GetInt32(1);
            Customer customer = customers.Find(c => c.Id == customerId)!;

            // Создаём изделие нужного класса по полю Kind.
            PrintProduct product;
            string kind = reader.GetString(2);
            if (kind == "Flyer")
                product = new Flyer { Format = reader.GetString(4) };
            else if (kind == "Banner")
                product = new Banner { Width = reader.GetDecimal(5), Height = reader.GetDecimal(6) };
            else
                product = new BusinessCard();
            product.Quantity = reader.GetInt32(3);

            Order order = new Order(customer, product);
            order.Id = reader.GetInt32(0);
            order.LoadStatus((OrderStatus)reader.GetInt32(7));   // число из базы → enum
            order.CreatedAt = DateTime.Parse(reader.GetString(8));
            orders.Add(order);
        }
        return orders;
    }

    public void AddOrder(Order order)
    {
        // Параметры изделия зависят от его класса. "is" проверяет настоящий тип объекта.
        string kind = "BusinessCard";
        object format = DBNull.Value, width = DBNull.Value, height = DBNull.Value;
        if (order.Product is Flyer flyer)
        {
            kind = "Flyer";
            format = flyer.Format;
        }
        else if (order.Product is Banner banner)
        {
            kind = "Banner";
            width = banner.Width;
            height = banner.Height;
        }

        using SqliteConnection connection = Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO Orders (CustomerId, Kind, Quantity, Format, Width, Height, Status, CreatedAt)
                                VALUES ($customer, $kind, $quantity, $format, $width, $height, $status, $date)";
        command.Parameters.AddWithValue("$customer", order.Customer.Id);
        command.Parameters.AddWithValue("$kind", kind);
        command.Parameters.AddWithValue("$quantity", order.Product.Quantity);
        command.Parameters.AddWithValue("$format", format);
        command.Parameters.AddWithValue("$width", width);
        command.Parameters.AddWithValue("$height", height);
        command.Parameters.AddWithValue("$status", (int)order.Status);
        command.Parameters.AddWithValue("$date", order.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
    }

    /// <summary>Сохраняет новый статус заказа.</summary>
    public void UpdateStatus(Order order)
    {
        using SqliteConnection connection = Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE Orders SET Status = $status WHERE Id = $id";
        command.Parameters.AddWithValue("$status", (int)order.Status);
        command.Parameters.AddWithValue("$id", order.Id);
        command.ExecuteNonQuery();
    }

    // ===================== ДЕМО-ДАННЫЕ =====================

    /// <summary>При первом запуске добавляем пару клиентов и заказов, чтобы было что показать.</summary>
    private void AddDemoDataIfEmpty()
    {
        if (GetCustomers().Count > 0)
            return;

        AddCustomer(new PersonCustomer { Name = "Иванов Алишер", Phone = "+992 92 111 22 33" });
        AddCustomer(new CompanyCustomer { Name = "Кафе «Шарк»", Phone = "+992 90 700 80 90" });

        List<Customer> customers = GetCustomers();
        AddOrder(new Order(customers[0], new BusinessCard { Quantity = 200 }));
        AddOrder(new Order(customers[1], new Flyer { Format = "A5", Quantity = 500 }));
        AddOrder(new Order(customers[1], new Banner { Width = 3, Height = 1, Quantity = 1 }));
    }
}
