using PrintShop.Models;

namespace PrintShop;

/// <summary>Окно нового заказа: выбор клиента и нескольких изделий (позиций).</summary>
public partial class OrderForm : Form
{
    // Позиции, которые пользователь добавил, пока окно открыто.
    private readonly List<PrintProduct> _items = new List<PrintProduct>();

    public OrderForm(List<Customer> customers)
    {
        InitializeComponent();
        cmbCustomer.DataSource = customers;   // в списке клиенты показываются через ToString()
        cmbFormat.SelectedIndex = 0;
        cmbKind.SelectedIndex = 0;             // вызовет cmbKind_SelectedIndexChanged
    }

    /// <summary>Готовый заказ (заполняется при нажатии "Сохранить заказ").</summary>
    public Order? Result { get; private set; }

    /// <summary>Выбран другой вид изделия — показываем только нужные поля.</summary>
    private void cmbKind_SelectedIndexChanged(object sender, EventArgs e)
    {
        panelFormat.Visible = cmbKind.SelectedIndex == 1;   // листовки — формат
        panelSize.Visible = cmbKind.SelectedIndex == 2;     // баннер — размеры
    }

    /// <summary>
    /// Создаёт объект изделия по введённым данным.
    /// Возвращаемый тип — PrintProduct (базовый класс), а реальный объект — наследник.
    /// </summary>
    private PrintProduct CreateProduct()
    {
        PrintProduct product;
        if (cmbKind.SelectedIndex == 1)
        {
            Flyer flyer = new Flyer();
            flyer.Format = cmbFormat.Text;
            product = flyer;
        }
        else if (cmbKind.SelectedIndex == 2)
        {
            Banner banner = new Banner();
            banner.Width = decimal.Parse(txtWidth.Text.Replace('.', ','));
            banner.Height = decimal.Parse(txtHeight.Text.Replace('.', ','));
            product = banner;
        }
        else
        {
            product = new BusinessCard();
        }

        product.Quantity = int.Parse(txtQuantity.Text);
        return product;
    }

    /// <summary>Обновляет список позиций и итоговую сумму.</summary>
    private void ShowItems()
    {
        lstItems.DataSource = null;      // сбрасываем, чтобы список перерисовался
        lstItems.DataSource = _items;
        lstItems.DisplayMember = "Description";
        // ПОЛИМОРФИЗМ + LINQ: у каждого изделия своя формула GetPrice(), Sum складывает результаты.
        lblPrice.Text = "Итого: " + _items.Sum(item => item.GetPrice()).ToString("N2") + " сом";
    }

    private void btnAddItem_Click(object sender, EventArgs e)
    {
        try
        {
            _items.Add(CreateProduct());
            ShowItems();
        }
        catch (FormatException)
        {
            MessageBox.Show("Введите числа правильно.");
        }
        catch (OrderValidationException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void btnRemoveItem_Click(object sender, EventArgs e)
    {
        if (lstItems.SelectedItem is PrintProduct product)
        {
            _items.Remove(product);
            ShowItems();
        }
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            Order order = new Order((Customer)cmbCustomer.SelectedItem!);
            foreach (PrintProduct product in _items)
                order.AddItem(product);
            order.Validate();      // пустой заказ сохранить нельзя

            Result = order;
            DialogResult = DialogResult.OK;   // закрывает окно, ShowDialog() вернёт OK
        }
        catch (OrderValidationException ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
