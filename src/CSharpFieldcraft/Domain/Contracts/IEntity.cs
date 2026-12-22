namespace CSharpFieldcraft.Domain.Contracts;

/// <summary>Identifies an entity that has a stable identity within its repository.</summary>
public interface IEntity
{
    Guid Id { get; }
}
