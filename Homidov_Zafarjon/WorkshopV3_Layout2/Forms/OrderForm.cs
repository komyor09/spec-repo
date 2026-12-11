using RepairWorkshop_OOP_V3.Models;

namespace RepairWorkshop_OOP_V3.Forms;

public partial class OrderForm : Form
{
    private Workshop? workshop;
    private RepairOrder? oldOrder;
    public RepairOrder? Order { get; private set; }

    public OrderForm()
    {
        InitializeComponent();
    }

    public OrderForm(Workshop workshop, RepairOrder? oldOrder) : this()
    {
        this.workshop = workshop;
        this.oldOrder = oldOrder;
        foreach (Customer c in workshop.Customers.ToList()) comboClient.Items.Add(c);
        comboMaster.Items.Add("Не назначен");
        foreach (Technician t in workshop.Technicians.ToList()) comboMaster.Items.Add(t);
        comboType.Items.AddRange(WorkshopInfo.DeviceTypes);
        if (comboClient.Items.Count > 0) comboClient.SelectedIndex = 0;
        comboMaster.SelectedIndex = 0;
        comboType.SelectedIndex = 0;
        if (oldOrder != null)
        {
            comboClient.SelectedItem = oldOrder.Customer;
            if (oldOrder.Technician != null) comboMaster.SelectedItem = oldOrder.Technician;
            comboType.SelectedItem = oldOrder.Device.Kind;
            textBrand.Text = oldOrder.Device.Brand;
            textModel.Text = oldOrder.Device.Model;
            textProblem.Text = oldOrder.Diagnosis.Problem;
            numericCost.Value = oldOrder.Price.Amount;
        }
    }

    private void buttonSave_Click(object sender, EventArgs e)
    {
        if (workshop == null) return;
        Customer? customer = comboClient.SelectedItem as Customer;
        if (customer == null) { MessageBox.Show("Выберите клиента."); return; }
        Technician? technician = comboMaster.SelectedItem as Technician;
        try
        {
            Device device = DeviceFactory.Create(comboType.Text, textBrand.Text, textModel.Text);
            RepairPrice price = new RepairPrice(numericCost.Value);
            RepairOrder order;
            if (oldOrder == null)
                order = new RepairOrder(workshop.NewId(), customer, technician, device, textProblem.Text, price);
            else
                order = new RepairOrder(oldOrder.Id, customer, technician, device, textProblem.Text, price, oldOrder.Status);
            order.Validate();
            Order = order;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
}
