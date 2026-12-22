using PrintShop.Data;
using PrintShop.Models;

namespace PrintShop;

/// <summary>Окно входа: логин и пароль. Кнопки и поля созданы в дизайнере (LoginForm.Designer.cs).</summary>
public partial class LoginForm : Form
{
    private readonly UserRepository _users;

    public LoginForm(Database db)
    {
        InitializeComponent();   // создаёт элементы окна из LoginForm.Designer.cs
        _users = new UserRepository(db);
    }

    /// <summary>Пользователь, который вошёл (заполняется после успешного входа).</summary>
    public User? LoggedUser { get; private set; }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        User? user = _users.FindByLogin(txtLogin.Text.Trim());

        // Одинаковое сообщение для неверного логина и пароля — так безопаснее.
        if (user == null || !user.CheckPassword(txtPassword.Text))
        {
            MessageBox.Show("Неверный логин или пароль.");
            return;
        }

        LoggedUser = user;
        DialogResult = DialogResult.OK;   // закрывает окно, ShowDialog() вернёт OK
    }
}
