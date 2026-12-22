using Microsoft.Data.Sqlite;
using PrintShop.Models;

namespace PrintShop.Data;

/// <summary>
/// РЕПОЗИТОРИЙ КЛИЕНТОВ: все SQL-запросы к таблице Customers.
/// Реализует обобщённый интерфейс IRepository для типа Customer.
/// </summary>
public class CustomerRepository : IRepository<Customer>
{
    private readonly Database _db;

    public CustomerRepository(Database db)
    {
        _db = db;
    }

    public List<Customer> GetAll()
    {
        List<Customer> customers = new List<Customer>();
        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Phone, IsCompany FROM Customers ORDER BY Name";
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())   // читаем строки по одной
        {
            // По значению IsCompany создаём объект нужного класса-наследника.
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

    public void Add(Customer customer)
    {
        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        // $name, $phone — параметры: значения подставляются безопасно (защита от SQL-инъекций).
        command.CommandText = "INSERT INTO Customers (Name, Phone, IsCompany) VALUES ($name, $phone, $company)";
        command.Parameters.AddWithValue("$name", customer.Name);
        command.Parameters.AddWithValue("$phone", customer.Phone);
        command.Parameters.AddWithValue("$company", customer is CompanyCustomer ? 1 : 0);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using SqliteConnection connection = _db.Open();

        // Нельзя удалить клиента, у которого есть заказы.
        SqliteCommand check = connection.CreateCommand();
        check.CommandText = "SELECT COUNT(*) FROM Orders WHERE CustomerId = $id";
        check.Parameters.AddWithValue("$id", id);
        long count = (long)check.ExecuteScalar()!;
        if (count > 0)
            throw new InvalidOperationException("У этого клиента есть заказы — удалить его нельзя.");

        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Customers WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
