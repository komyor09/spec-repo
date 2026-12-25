namespace LibrarySystem;

public abstract class Person(int id, string fullName) : IEntity
{
    public int Id { get; } = id > 0
        ? id
        : throw new ArgumentOutOfRangeException(nameof(id), "Номер должен быть больше нуля.");

    public string FullName { get; } = string.IsNullOrWhiteSpace(fullName)
        ? throw new ArgumentException("ФИО не может быть пустым.")
        : fullName.Trim();
}
