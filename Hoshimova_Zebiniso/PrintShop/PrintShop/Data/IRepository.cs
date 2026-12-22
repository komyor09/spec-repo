namespace PrintShop.Data;

/// <summary>
/// ОБОБЩЁННЫЙ ИНТЕРФЕЙС (generic) репозитория. T — тип объектов:
/// IRepository&lt;Customer&gt; работает с клиентами, IRepository&lt;Order&gt; — с заказами.
/// Один "договор" для всех таблиц: получить все, добавить, удалить.
/// </summary>
public interface IRepository<T>
{
    List<T> GetAll();
    void Add(T item);
    void Delete(int id);
}
