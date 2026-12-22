using CSharpFieldcraft.Domain.Contracts;

namespace CSharpFieldcraft.Repositories;

/// <summary>
/// A generic teaching example. This implementation is intentionally not thread-safe
/// and is not a substitute for durable production persistence.
/// </summary>
public sealed class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<Guid, T> _items = new();

    public void Add(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity.Id == Guid.Empty)
        {
            throw new ArgumentException("Entity identity cannot be an empty GUID.", nameof(entity));
        }

        if (!_items.TryAdd(entity.Id, entity))
        {
            throw new InvalidOperationException($"An entity with ID '{entity.Id}' already exists.");
        }
    }

    public bool TryGet(Guid id, out T? entity) => _items.TryGetValue(id, out entity);

    public IReadOnlyCollection<T> GetAll() => _items.Values.ToArray();
}
