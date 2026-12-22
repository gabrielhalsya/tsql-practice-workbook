using CSharpFieldcraft.Domain.Contracts;

namespace CSharpFieldcraft.Repositories;

public interface IRepository<T> where T : class, IEntity
{
    void Add(T entity);

    bool TryGet(Guid id, out T? entity);

    IReadOnlyCollection<T> GetAll();
}
