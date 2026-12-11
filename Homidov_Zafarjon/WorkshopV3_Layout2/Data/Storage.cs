using System.Text.Json;
using RepairWorkshop_OOP_V3.Models;

namespace RepairWorkshop_OOP_V3.Data;

// Хранение в JSON средствами .NET: без SQLite и сторонних пакетов.
public static class Storage
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RepairWorkshopOOP_V3");
    private static readonly string FilePath = Path.Combine(Folder, "workshop.json");

    public static void Save(Workshop workshop)
    {
        Snapshot data = new Snapshot();
        data.NextId = workshop.NextId;
        foreach (Customer c in workshop.Customers.ToList())
            data.Customers.Add(new PersonData { Id = c.Id, Name = c.Name, Extra = c.Phone });
        foreach (Technician t in workshop.Technicians.ToList())
            data.Technicians.Add(new PersonData { Id = t.Id, Name = t.Name, Extra = t.Specialization });
        foreach (RepairOrder o in workshop.Orders.ToList())
            data.Orders.Add(new OrderData
            {
                Id = o.Id, CustomerId = o.Customer.Id, TechnicianId = o.Technician?.Id,
                Kind = o.Device.Kind, Brand = o.Device.Brand, Model = o.Device.Model,
                Problem = o.Diagnosis.Problem, Cost = o.Price.Amount, Status = o.Status
            });
        Directory.CreateDirectory(Folder);
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath + ".tmp", json);
        File.Move(FilePath + ".tmp", FilePath, true);
    }

    public static Workshop Load()
    {
        Workshop workshop = new Workshop();
        if (!File.Exists(FilePath)) return workshop;
        Snapshot data = JsonSerializer.Deserialize<Snapshot>(File.ReadAllText(FilePath))
            ?? throw new InvalidDataException("Файл данных пуст или повреждён.");
        int maxId = 0;
        foreach (PersonData c in data.Customers)
        {
            workshop.Add(new Customer(c.Id, c.Name, c.Extra));
            maxId = Math.Max(maxId, c.Id);
        }
        foreach (PersonData t in data.Technicians)
        {
            workshop.Add(new Technician(t.Id, t.Name, t.Extra));
            maxId = Math.Max(maxId, t.Id);
        }
        foreach (OrderData o in data.Orders)
        {
            Customer? customer = null;
            Technician? technician = null;
            foreach (Customer c in workshop.Customers.ToList())
                if (c.Id == o.CustomerId) customer = c;
            foreach (Technician t in workshop.Technicians.ToList())
                if (t.Id == o.TechnicianId) technician = t;
            if (customer == null || (o.TechnicianId.HasValue && technician == null))
                throw new InvalidDataException("В заказе не найден клиент или мастер.");
            Device device = DeviceFactory.Create(o.Kind, o.Brand, o.Model);
            workshop.Add(new RepairOrder(o.Id, customer, technician, device,
                o.Problem, new RepairPrice(o.Cost), o.Status));
            maxId = Math.Max(maxId, o.Id);
        }
        workshop.RestoreNextId(Math.Max(data.NextId, maxId + 1));
        return workshop;
    }
}

// Простые классы для записи в файл. ID нужны только для восстановления связей.
public class Snapshot
{
    public int NextId { get; set; } = 1;
    public List<PersonData> Customers { get; set; } = new List<PersonData>();
    public List<PersonData> Technicians { get; set; } = new List<PersonData>();
    public List<OrderData> Orders { get; set; } = new List<OrderData>();
}
public class PersonData
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Extra { get; set; } = "";
}
public class OrderData
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int? TechnicianId { get; set; }
    public string Kind { get; set; } = "";
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public string Problem { get; set; } = "";
    public decimal Cost { get; set; }
    public RepairStatus Status { get; set; }
}
