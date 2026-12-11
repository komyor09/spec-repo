using System.Text.Json.Serialization;

namespace VetMed.Api.Models;

// ПРИНЦИП ООП: Абстракция — базовый класс для всех объектов клиники.
// Создать объект напрямую через new BaseEntity() нельзя, можно только унаследоваться от него.
public abstract class BaseEntity
{
    // Инкапсуляция: Id можно прочитать снаружи, но изменить можно только внутри класса или наследников.
    // [JsonInclude] нужен, чтобы данные нормально загружались из файла clinic-db.json.
    [JsonInclude]
    public string Id { get; protected set; } = "";

    [JsonIgnore]
    public abstract string EntityCategory { get; }

    protected BaseEntity()
    {
    }

    protected BaseEntity(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ValidationError("Идентификатор не может быть пустым.");
        }

        Id = id.Trim();
    }

    // Полиморфизм: каждый дочерний класс сам решает, как описать себя в одной строке.
    public abstract string GetShortInfo();
}

// Абстрактный класс человека (от него наследуются Owner и Veterinarian)
public abstract class Person : BaseEntity
{
    [JsonInclude]
    public string FullName { get; protected set; } = "";

    protected Person()
    {
    }

    protected Person(string id, string fullName) : base(id)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ValidationError("ФИО не может быть пустым.");
        }

        FullName = fullName.Trim();
    }

    public abstract string GetRoleInfo();
}

// Абстрактный класс события в клинике (приём, осмотр, прививка, анализ)
public abstract class ClinicEvent : BaseEntity
{
    [JsonInclude]
    public string PetId { get; protected set; } = "";

    [JsonInclude]
    public string VeterinarianId { get; protected set; } = "";

    protected ClinicEvent()
    {
    }

    protected ClinicEvent(string id, string petId, string veterinarianId) : base(id)
    {
        if (string.IsNullOrWhiteSpace(petId))
        {
            throw new ValidationError("Не указан питомец.");
        }

        if (string.IsNullOrWhiteSpace(veterinarianId))
        {
            throw new ValidationError("Не указан врач.");
        }

        PetId = petId.Trim();
        VeterinarianId = veterinarianId.Trim();
    }

    public abstract string GetEventTitle();
}
