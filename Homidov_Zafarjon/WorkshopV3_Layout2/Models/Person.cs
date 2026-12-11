namespace RepairWorkshop_OOP_V3.Models;

// Интерфейс: договор, который обязуются выполнять разные классы.
public interface IValidatable
{
    void Validate();
}

// Родительский класс для клиента и мастера.
public abstract class Person : IValidatable
{
    private string name = ""; // Инкапсуляция: поле закрыто.
    public int Id { get; }
    public string Name
    {
        get { return name; }
        set { name = value.Trim(); }
    }

    protected Person(int id, string name)
    {
        Id = id;
        this.Name = name; // this — текущий объект.
    }

    public virtual void Validate()
    {
        if (Name == "") throw new ArgumentException("Введите имя.");
    }

    // Виртуальный метод с готовой реализацией.
    public virtual string Describe()
    {
        return Name;
    }

    public override string ToString()
    {
        return Name;
    }
}

// Наследование и запрет дальнейшего наследования (sealed).
public sealed class Customer : Person
{
    public string Phone { get; set; }

    public Customer(int id, string name, string phone) : base(id, name)
    {
        Phone = phone.Trim();
    }

    public override void Validate()
    {
        base.Validate();
        if (Phone == "") throw new ArgumentException("Введите телефон.");
    }

    public override string Describe()
    {
        return base.Describe() + " — " + Phone;
    }
}

public sealed class Technician : Person
{
    public string Specialization { get; set; }

    public Technician(int id, string name, string specialization) : base(id, name)
    {
        Specialization = specialization.Trim();
    }

    public override void Validate()
    {
        base.Validate();
        if (Specialization == "") throw new ArgumentException("Введите специализацию.");
    }

    public override string Describe()
    {
        return base.Describe() + " — " + Specialization;
    }
}
