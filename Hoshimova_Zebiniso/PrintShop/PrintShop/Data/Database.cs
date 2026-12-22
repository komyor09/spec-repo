using Microsoft.Data.Sqlite;

namespace PrintShop.Data;

/// <summary>
/// ПОДКЛЮЧЕНИЕ К БАЗЕ SQLite (файл typography.db рядом с программой).
/// Этот класс только открывает соединение и создаёт таблицы.
/// Запросы к таблицам написаны в репозиториях (CustomerRepository, OrderRepository, UserRepository).
/// </summary>
public class Database
{
    private readonly string _connectionString;

    public Database(string fileName)
    {
        _connectionString = "Data Source=" + fileName;
        CreateTables();
    }

    /// <summary>Открывает подключение к базе. Закрывать его нужно через using.</summary>
    public SqliteConnection Open()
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
            CREATE TABLE IF NOT EXISTS Users (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                Login        TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                Role         INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Customers (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Name      TEXT NOT NULL,
                Phone     TEXT NOT NULL,
                IsCompany INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Orders (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerId INTEGER NOT NULL REFERENCES Customers(Id),
                Status     INTEGER NOT NULL,
                CreatedAt  TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS OrderItems (
                Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                OrderId  INTEGER NOT NULL REFERENCES Orders(Id),
                Kind     TEXT NOT NULL,
                Quantity INTEGER NOT NULL,
                Format   TEXT,
                Width    REAL,
                Height   REAL
            );
            CREATE TABLE IF NOT EXISTS Payments (
                Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                OrderId INTEGER NOT NULL REFERENCES Orders(Id),
                Amount  REAL NOT NULL,
                PaidAt  TEXT NOT NULL
            );";
        command.ExecuteNonQuery();
    }
}
