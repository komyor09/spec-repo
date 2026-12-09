namespace Poliklinika.Core.Models;

/// <summary>
/// Базовый класс для всех сущностей: у каждой есть номер.
/// </summary>
public abstract class Entity
{
    public int Id { get; set; }
}
