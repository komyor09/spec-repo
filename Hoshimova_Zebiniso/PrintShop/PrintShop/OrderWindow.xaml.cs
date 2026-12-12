using System.Windows;
using System.Windows.Controls;
using PrintShop.Models;

namespace PrintShop;

/// <summary>Окно нового заказа: выбор клиента, изделия и его параметров.</summary>
public partial class OrderWindow : Window
{
    public OrderWindow(List<Customer> customers)
    {
        InitializeComponent();
        CustomerBox.ItemsSource = customers;   // в списке клиенты показываются через ToString()
        CustomerBox.SelectedIndex = 0;
        FormatBox.SelectedIndex = 0;
        KindBox.SelectedIndex = 0;             // вызовет KindBox_SelectionChanged
    }

    /// <summary>Готовый заказ (заполняется при нажатии "Сохранить").</summary>
    public Order? Result { get; private set; }

    /// <summary>Выбран другой вид изделия — показываем только нужные поля.</summary>
    private void KindBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Окно ещё не до конца создано — выходим.
        if (FormatPanel == null || SizePanel == null)
            return;

        FormatPanel.Visibility = KindBox.SelectedIndex == 1 ? Visibility.Visible : Visibility.Collapsed;
        SizePanel.Visibility = KindBox.SelectedIndex == 2 ? Visibility.Visible : Visibility.Collapsed;
        PriceText.Text = "";
    }

    /// <summary>
    /// Создаёт объект изделия по введённым данным.
    /// Возвращаемый тип — PrintProduct (базовый класс), а реальный объект — наследник.
    /// </summary>
    private PrintProduct CreateProduct()
    {
        PrintProduct product;
        if (KindBox.SelectedIndex == 1)
        {
            Flyer flyer = new Flyer();
            flyer.Format = ((ComboBoxItem)FormatBox.SelectedItem).Content.ToString()!;
            product = flyer;
        }
        else if (KindBox.SelectedIndex == 2)
        {
            Banner banner = new Banner();
            banner.Width = decimal.Parse(WidthBox.Text.Replace('.', ','));
            banner.Height = decimal.Parse(HeightBox.Text.Replace('.', ','));
            product = banner;
        }
        else
        {
            product = new BusinessCard();
        }

        product.Quantity = int.Parse(QuantityBox.Text);
        return product;
    }

    private void Calculate_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            PrintProduct product = CreateProduct();
            // ПОЛИМОРФИЗМ: GetPrice() у визиток, листовок и баннера разный,
            // но вызываем одинаково — нужная формула выберется сама.
            PriceText.Text = "Цена: " + product.GetPrice().ToString("N2") + " сом";
        }
        catch (FormatException)
        {
            MessageBox.Show("Введите числа правильно.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Customer customer = (Customer)CustomerBox.SelectedItem;
            Result = new Order(customer, CreateProduct());
            DialogResult = true;   // закрывает окно, ShowDialog() вернёт true
        }
        catch (FormatException)
        {
            MessageBox.Show("Введите числа правильно.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
