namespace RepairWorkshop_OOP_V3.Models;

public enum RepairStatus { Accepted, Diagnosing, Repairing, Ready, Issued }

// Структура и перегрузка оператора: складываем суммы заказов.
public readonly struct RepairPrice
{
    public decimal Amount { get; }
    public RepairPrice(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Стоимость не может быть отрицательной.");
        Amount = amount;
    }
    public static RepairPrice operator +(RepairPrice a, RepairPrice b)
    {
        return new RepairPrice(a.Amount + b.Amount);
    }
}

// Часть заказа: создаётся внутри заказа и не передаётся другому заказу.
public sealed class Diagnosis
{
    public string Problem { get; }
    internal Diagnosis(string problem) { Problem = problem.Trim(); }
}

public class RepairOrder : IValidatable
{
    public int Id { get; }
    public Customer Customer { get; } // Ассоциация: ссылка на существующего клиента.
    public Technician? Technician { get; }
    public Device Device { get; } // Полиморфизм: может быть Phone, Laptop и т.д.
    public Diagnosis Diagnosis { get; } // Композиция.
    public RepairPrice Price { get; }
    public RepairStatus Status { get; private set; }

    // Перегрузка конструкторов + цепочка this(...).
    public RepairOrder(int id, Customer customer, Technician? technician,
        Device device, string problem, RepairPrice price)
        : this(id, customer, technician, device, problem, price, RepairStatus.Accepted) { }

    public RepairOrder(int id, Customer customer, Technician? technician,
        Device device, string problem, RepairPrice price, RepairStatus status)
    {
        Id = id;
        Customer = customer;
        Technician = technician;
        Device = device;
        Diagnosis = new Diagnosis(problem);
        Price = price;
        if (!Enum.IsDefined(status)) throw new ArgumentException("Неверный статус.");
        Status = status;
    }

    public void Validate()
    {
        Device.Validate();
        if (Price.Amount > 10000000) throw new ArgumentException("Стоимость заказа слишком велика.");
        if (Diagnosis.Problem == "") throw new ArgumentException("Опишите неисправность.");
    }

    public void NextStatus()
    {
        if (Status == RepairStatus.Issued)
            throw new InvalidOperationException("Заказ уже выдан.");
        Status++;
    }
}

public static class WorkshopInfo
{
    public const string Title = "Мастерская ремонта техники";
    public static readonly string[] DeviceTypes = { "Ноутбук", "Телефон", "Другое" };

    public static string StatusName(RepairStatus status)
    {
        switch (status)
        {
            case RepairStatus.Accepted: return "Принят";
            case RepairStatus.Diagnosing: return "Диагностика";
            case RepairStatus.Repairing: return "Ремонт";
            case RepairStatus.Ready: return "Готов";
            case RepairStatus.Issued: return "Выдан";
            default: return "Неизвестен";
        }
    }
}
