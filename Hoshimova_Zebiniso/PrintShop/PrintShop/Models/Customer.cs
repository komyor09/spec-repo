namespace PrintShop.Models;

/// <summary>
/// КЛИЕНТ типографии — АБСТРАКТНЫЙ класс (abstract).
/// Создать "просто клиента" нельзя — только физическое лицо или организацию.
/// Общее (имя, телефон) описано здесь, а различия — в наследниках.
/// </summary>
public abstract class Customer
{
    // Закрытые поля (private) — снаружи к ним не обратиться. ИНКАПСУЛЯЦИЯ.
    private string _name = "";
    private string _phone = "";

    /// <summary>Номер клиента в базе данных.</summary>
    public int Id { get; set; }

    /// <summary>Имя. При записи проверяется, что оно не пустое.</summary>
    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Введите имя клиента.");
            _name = value.Trim();
        }
    }

    /// <summary>Телефон. При записи проверяется, что он не пустой.</summary>
    public string Phone
    {
        get { return _phone; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Введите телефон клиента.");
            _phone = value.Trim();
        }
    }

    /// <summary>Тип клиента. abstract — каждый наследник обязан написать свой вариант.</summary>
    public abstract string TypeName { get; }

    /// <summary>ToString() вызывается, когда объект показывается в выпадающем списке.</summary>
    public override string ToString()
    {
        return Name + " (" + TypeName + ")";
    }
}

/// <summary>Физическое лицо. НАСЛЕДНИК класса Customer (": Customer").</summary>
public class PersonCustomer : Customer
{
    public override string TypeName => "Физ. лицо";
}

/// <summary>Организация. НАСЛЕДНИК класса Customer.</summary>
public class CompanyCustomer : Customer
{
    public override string TypeName => "Организация";
}
