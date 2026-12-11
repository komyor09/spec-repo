namespace RepairWorkshop_OOP_V3.Models;

// Собственный обобщённый класс: один и тот же список для разных объектов.
public class Repository<T> where T : class
{
    private readonly List<T> items = new List<T>();
    public int Count { get { return items.Count; } }
    public T this[int index] { get { return items[index]; } } // Индексатор.
    public void Add(T item) { items.Add(item); }
    public void Remove(T item) { items.Remove(item); }
    public List<T> ToList() { return new List<T>(items); }
}

// Собственный делегат — тип обработчика события.
public delegate void WorkshopChanged(string message);

public class Workshop
{
    // Агрегация: мастерская хранит самостоятельно созданных людей и заказы.
    public Repository<Customer> Customers { get; } = new Repository<Customer>();
    public Repository<Technician> Technicians { get; } = new Repository<Technician>();
    public Repository<RepairOrder> Orders { get; } = new Repository<RepairOrder>();
    public event WorkshopChanged? Changed;
    private int nextId = 1;

    public int NewId() { return nextId++; }
    internal int NextId { get { return nextId; } }
    internal void RestoreNextId(int id) { nextId = id; }

    // Работа через интерфейс: неважно, объект какого класса передан.
    private void Check(IValidatable item) { item.Validate(); }

    // Перегрузка метода Add: три варианта с разными параметрами.
    public void Add(Customer customer)
    {
        Check(customer);
        Customers.Add(customer);
        Notify("Клиент добавлен");
    }
    public void Add(Technician technician)
    {
        Check(technician);
        Technicians.Add(technician);
        Notify("Мастер добавлен");
    }
    public void Add(RepairOrder order)
    {
        Check(order);
        Orders.Add(order);
        Notify("Заказ добавлен");
    }
    public void Edit(Customer customer, string name, string phone)
    {
        Customer updated = new Customer(customer.Id, name, phone);
        Check(updated);
        customer.Name = updated.Name;
        customer.Phone = updated.Phone;
        Notify("Клиент изменён");
    }
    public void Edit(Technician technician, string name, string specialization)
    {
        Technician updated = new Technician(technician.Id, name, specialization);
        Check(updated);
        technician.Name = updated.Name;
        technician.Specialization = updated.Specialization;
        Notify("Мастер изменён");
    }
    public void Edit(RepairOrder oldOrder, RepairOrder updated)
    {
        Check(updated);
        Orders.Remove(oldOrder);
        Orders.Add(updated);
        Notify("Заказ изменён");
    }
    public void NextStatus(RepairOrder order)
    {
        order.NextStatus();
        Notify("Статус изменён");
    }
    public void Delete(RepairOrder order)
    {
        Orders.Remove(order);
        Notify("Заказ удалён");
    }
    public RepairPrice Income()
    {
        RepairPrice result = new RepairPrice(0);
        for (int i = 0; i < Orders.Count; i++)
        {
            RepairOrder order = Orders[i]; // Использование индексатора.
            if (order.Status == RepairStatus.Issued)
                result = result + order.Price; // Использование перегруженного +.
        }
        return result;
    }
    private void Notify(string message)
    {
        Changed?.Invoke(message);
    }
}
