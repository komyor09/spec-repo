using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Museum
{
    public partial class MainForm : Form
    {
        // Коллекция проданных билетов.
        private List<Ticket> tickets = new List<Ticket>();
        public MainForm()
        {
            InitializeComponent();
            cmbExcursion.Items.Add(new Excursion("История музея", 30));
            cmbExcursion.Items.Add(new Excursion("Археология", 40));
            cmbExcursion.Items.Add(new Excursion("Искусство", 50));
            cmbType.Items.Add("Взрослый");
            cmbType.Items.Add("Детский");
            cmbExcursion.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;
            UpdatePrice(null, EventArgs.Empty);
        }
        private Ticket CreateTicket()
        {
            Excursion excursion = (Excursion)cmbExcursion.SelectedItem;
            int count = (int)numQuantity.Value;
            // Полиморфизм: переменная Ticket хранит объект любого подкласса.
            if (cmbType.SelectedIndex == 0)
                return new AdultTicket(excursion.Name, excursion.Price, count);
            return new ChildTicket(excursion.Name, excursion.Price, count);
        }
        private void UpdatePrice(object sender, EventArgs e)
        {
            if (cmbExcursion.SelectedIndex < 0 || cmbType.SelectedIndex < 0)
                return;
            IPrice ticket = CreateTicket();
            lblPrice.Text = "К оплате: " + ticket.CalculatePrice().ToString("0.00") + " с.";
        }
        private void SellTicket(object sender, EventArgs e)
        {
            tickets.Add(CreateTicket());
            RefreshSales();
        }
        private void DeleteTicket(object sender, EventArgs e)
        {
            if (gridSales.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите продажу в таблице.");
                return;
            }
            tickets.RemoveAt(gridSales.SelectedRows[0].Index);
            RefreshSales();
        }
        private void RefreshSales()
        {
            gridSales.Rows.Clear();
            decimal total = 0;
            foreach (Ticket ticket in tickets)
            {
                // Один вызов, но расчёт зависит от реального типа билета.
                decimal sum = ticket.CalculatePrice();
                gridSales.Rows.Add(ticket.Excursion, ticket.Type, ticket.Quantity, sum.ToString("0.00"));
                total += sum;
            }
            lblTotal.Text = "Общая выручка: " + total.ToString("0.00") + " с.";
        }
    }
}
