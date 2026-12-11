namespace RepairWorkshop_OOP_V3.Models;

// Абстракция: общие свойства техники, но конкретный вид определяет наследник.
public abstract class Device : IValidatable
{
    public string Brand { get; }
    public string Model { get; }
    public abstract string Kind { get; }

    protected Device(string brand, string model)
    {
        Brand = brand.Trim();
        Model = model.Trim();
    }

    public void Validate()
    {
        if (Brand == "" || Model == "")
            throw new ArgumentException("Введите марку и модель.");
    }

    public abstract string Describe();
}

public sealed class Phone : Device
{
    public Phone(string brand, string model) : base(brand, model) { }
    public override string Kind { get { return "Телефон"; } }
    public override string Describe() { return "Телефон: " + Brand + " " + Model; }
}

public sealed class Laptop : Device
{
    public Laptop(string brand, string model) : base(brand, model) { }
    public override string Kind { get { return "Ноутбук"; } }
    public override string Describe() { return "Ноутбук: " + Brand + " " + Model; }
}

public sealed class OtherDevice : Device
{
    public OtherDevice(string brand, string model) : base(brand, model) { }
    public override string Kind { get { return "Другое"; } }
    public override string Describe() { return "Техника: " + Brand + " " + Model; }
}

public static class DeviceFactory
{
    public static Device Create(string kind, string brand, string model)
    {
        if (kind == "Телефон") return new Phone(brand, model);
        if (kind == "Ноутбук") return new Laptop(brand, model);
        if (kind == "Другое") return new OtherDevice(brand, model);
        throw new ArgumentException("Неизвестный вид техники.");
    }
}
