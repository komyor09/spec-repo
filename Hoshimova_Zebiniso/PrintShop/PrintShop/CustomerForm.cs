using PrintShop.Models;

namespace PrintShop;

/// <summary>Окно добавления клиента.</summary>
public partial class CustomerForm : Form
{
    public CustomerForm()
    {
        InitializeComponent();
        cmbType.SelectedIndex = 0;
    }

    /// <summary>Созданный клиент (заполняется при нажатии "Сохранить").</summary>
    public Customer? Result { get; private set; }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            // В зависимости от выбора создаём объект нужного класса-наследника.
            Customer customer;
            if (cmbType.SelectedIndex == 1)
                customer = new CompanyCustomer();
            else
                customer = new PersonCustomer();

            customer.Name = txtName.Text;     // свойство само проверит, что имя не пустое
            customer.Phone = txtPhone.Text;

            Result = customer;
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
