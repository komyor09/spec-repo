using RepairWorkshop_OOP_V3.Models;
using RepairWorkshop_OOP_V3.Data;

namespace RepairWorkshop_OOP_V3.Forms;

public partial class MainForm : Form
{
    private Workshop workshop = new Workshop();
    private bool loaded;

    // Конструктор без параметров нужен дизайнеру Windows Forms.
    public MainForm()
    {
        InitializeComponent();
        Text = WorkshopInfo.Title + " — V3.2";
        Load += MainForm_Load;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        if (DesignMode) return;
        try
        {
            workshop = Storage.Load();
            workshop.Changed += Workshop_Changed;
            loaded = true;
            RefreshTables();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить данные. Файл не изменён.\n" + ex.Message);
            Close();
        }
    }

    // Обработчик собственного события: сохраняет данные и обновляет экран.
    private void Workshop_Changed(string message)
    {
        RefreshTables();
        try { Storage.Save(workshop); }
        catch (Exception ex)
        {
            MessageBox.Show("Изменения пока только в памяти! Нажмите «Обновить / сохранить».\n" + ex.Message);
        }
    }

    private void RefreshTables()
    {
        gridCustomers.Rows.Clear();
        gridMasters.Rows.Clear();
        gridOrders.Rows.Clear();
        foreach (Customer c in workshop.Customers.ToList())
        {
            int row = gridCustomers.Rows.Add(c.Id, c.Name, c.Phone);
            gridCustomers.Rows[row].Tag = c;
        }
        foreach (Technician t in workshop.Technicians.ToList())
        {
            int row = gridMasters.Rows.Add(t.Id, t.Name, t.Specialization);
            gridMasters.Rows[row].Tag = t;
        }
        int issued = 0;
        foreach (RepairOrder o in workshop.Orders.ToList())
        {
            // Виртуальные методы вызываются через ссылку на базовый класс.
            Person person = o.Customer;
            string master = o.Technician == null ? "Не назначен" : o.Technician.Describe();
            int row = gridOrders.Rows.Add(o.Id, person.Describe(), master,
                o.Device.Describe(), o.Diagnosis.Problem,
                WorkshopInfo.StatusName(o.Status), o.Price.Amount.ToString("N2"));
            gridOrders.Rows[row].Tag = o;
            if (o.Status == RepairStatus.Issued) issued++;
        }
        labelStats.Text = "Всего заказов: " + workshop.Orders.Count +
            "\nАктивных: " + (workshop.Orders.Count - issued) +
            "\nВыдано: " + issued + "\nДоход: " + workshop.Income().Amount.ToString("N2") + " сомони";
    }

    private void buttonAddCustomer_Click(object sender, EventArgs e)
    {
        using PersonForm form = new PersonForm("Новый клиент", false);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try { workshop.Add(new Customer(workshop.NewId(), form.PersonName, form.Extra)); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void buttonEditCustomer_Click(object sender, EventArgs e)
    {
        Customer? c = gridCustomers.CurrentRow?.Tag as Customer;
        if (c == null) { MessageBox.Show("Выберите клиента."); return; }
        using PersonForm form = new PersonForm("Изменить клиента", false, c.Name, c.Phone);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try { workshop.Edit(c, form.PersonName, form.Extra); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void buttonAddMaster_Click(object sender, EventArgs e)
    {
        using PersonForm form = new PersonForm("Новый мастер", true);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try { workshop.Add(new Technician(workshop.NewId(), form.PersonName, form.Extra)); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void buttonEditMaster_Click(object sender, EventArgs e)
    {
        Technician? t = gridMasters.CurrentRow?.Tag as Technician;
        if (t == null) { MessageBox.Show("Выберите мастера."); return; }
        using PersonForm form = new PersonForm("Изменить мастера", true, t.Name, t.Specialization);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        try { workshop.Edit(t, form.PersonName, form.Extra); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void buttonAddOrder_Click(object sender, EventArgs e)
    {
        if (workshop.Customers.Count == 0) { MessageBox.Show("Сначала добавьте клиента."); return; }
        using OrderForm form = new OrderForm(workshop, null);
        if (form.ShowDialog(this) != DialogResult.OK || form.Order == null) return;
        try { workshop.Add(form.Order); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void buttonEditOrder_Click(object sender, EventArgs e)
    {
        RepairOrder? order = gridOrders.CurrentRow?.Tag as RepairOrder;
        if (order == null) { MessageBox.Show("Выберите заказ."); return; }
        using OrderForm form = new OrderForm(workshop, order);
        if (form.ShowDialog(this) != DialogResult.OK || form.Order == null) return;
        try { workshop.Edit(order, form.Order); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void buttonNext_Click(object sender, EventArgs e)
    {
        RepairOrder? order = gridOrders.CurrentRow?.Tag as RepairOrder;
        if (order == null) { MessageBox.Show("Выберите заказ."); return; }
        try { workshop.NextStatus(order); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
    private void buttonDelete_Click(object sender, EventArgs e)
    {
        RepairOrder? order = gridOrders.CurrentRow?.Tag as RepairOrder;
        if (order == null) { MessageBox.Show("Выберите заказ."); return; }
        if (MessageBox.Show("Удалить заказ?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            workshop.Delete(order);
    }
    private void buttonRefresh_Click(object sender, EventArgs e)
    {
        if (loaded) Workshop_Changed("Обновление");
    }
}
