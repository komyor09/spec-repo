using System.Windows;
using PrintShop.Models;

namespace PrintShop;

/// <summary>Окно добавления клиента.</summary>
public partial class CustomerWindow : Window
{
    public CustomerWindow()
    {
        InitializeComponent();
    }

    /// <summary>Созданный клиент (заполняется при нажатии "Сохранить").</summary>
    public Customer? Result { get; private set; }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // В зависимости от выбора создаём объект нужного класса-наследника.
            Customer customer;
            if (TypeBox.SelectedIndex == 1)
                customer = new CompanyCustomer();
            else
                customer = new PersonCustomer();

            customer.Name = NameBox.Text;     // свойство само проверит, что имя не пустое
            customer.Phone = PhoneBox.Text;

            Result = customer;
            DialogResult = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
