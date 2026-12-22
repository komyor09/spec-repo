using Microsoft.Data.Sqlite;
using PrintShop.Models;

namespace PrintShop.Data;

/// <summary>РЕПОЗИТОРИЙ ПОЛЬЗОВАТЕЛЕЙ: поиск по логину (для входа) и добавление.</summary>
public class UserRepository
{
    private readonly Database _db;

    public UserRepository(Database db)
    {
        _db = db;
    }

    /// <summary>Находит пользователя по логину. Если такого нет — возвращает null.</summary>
    public User? FindByLogin(string login)
    {
        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Login, PasswordHash, Role FROM Users WHERE Login = $login";
        command.Parameters.AddWithValue("$login", login);
        using SqliteDataReader reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        return new User
        {
            Id = reader.GetInt32(0),
            Login = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            Role = (UserRole)reader.GetInt32(3)
        };
    }

    /// <summary>Добавляет пользователя. В базу записывается только хэш пароля.</summary>
    public void Add(string login, string password, UserRole role)
    {
        using SqliteConnection connection = _db.Open();
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Users (Login, PasswordHash, Role) VALUES ($login, $hash, $role)";
        command.Parameters.AddWithValue("$login", login);
        command.Parameters.AddWithValue("$hash", User.HashPassword(password));
        command.Parameters.AddWithValue("$role", (int)role);
        command.ExecuteNonQuery();
    }
}
