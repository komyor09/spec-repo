namespace LibrarySystem;

/// <summary>Обобщённое хранилище объектов с номерами.</summary>
public sealed class Repository<T>(string name) where T : class, IEntity
{
    private readonly Dictionary<int, T> _items = [];

    public IEnumerable<T> All => _items.Values.OrderBy(x => x.Id);
    public int Count => _items.Count;
    public int NextId => _items.Count == 0 ? 1 : _items.Keys.Max() + 1;

    public void Add(T entity)
    {
        if (!_items.TryAdd(entity.Id, entity))
            throw new LibraryException($"{name} с номером {entity.Id} уже есть.");
    }

    public T Get(int id) =>
        _items.TryGetValue(id, out var entity) ? entity : throw new NotFoundException(name, id);
}
