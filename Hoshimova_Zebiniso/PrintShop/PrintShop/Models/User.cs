using System.Security.Cryptography;
using System.Text;

namespace PrintShop.Models;

/// <summary>Роли пользователей: от роли зависит, какие кнопки доступны.</summary>
public enum UserRole
{
    Admin,    // 0 — администратор: может всё
    Manager   // 1 — менеджер: заказы и оплаты, без удаления клиентов и отчёта
}

/// <summary>
/// ПОЛЬЗОВАТЕЛЬ программы (сотрудник типографии).
/// Пароль в базе хранится не открытым текстом, а в виде ХЭША SHA-256.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; }

    /// <summary>Роль по-русски (для заголовка окна).</summary>
    public string RoleName => Role == UserRole.Admin ? "Администратор" : "Менеджер";

    /// <summary>Администратор? Удобно для проверок в окнах.</summary>
    public bool IsAdmin => Role == UserRole.Admin;

    /// <summary>
    /// Превращает пароль в хэш. static — метод принадлежит классу, а не объекту:
    /// вызывается как User.HashPassword("...").
    /// </summary>
    public static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    /// <summary>Проверка пароля: сравниваем хэш введённого пароля с сохранённым.</summary>
    public bool CheckPassword(string password)
    {
        return HashPassword(password) == PasswordHash;
    }
}
