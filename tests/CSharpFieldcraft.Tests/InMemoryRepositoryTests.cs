using CSharpFieldcraft.Domain.Contracts;
using CSharpFieldcraft.Domain.Vehicles;
using CSharpFieldcraft.Repositories;

namespace CSharpFieldcraft.Tests;

public sealed class InMemoryRepositoryTests
{
    [Fact]
    public void Add_AndTryGet_RoundTripEntity()
    {
        IRepository<Vehicle> repository = new InMemoryRepository<Vehicle>();
        var vehicle = new Taxi(
            "D 11 UK",
            new DateOnly(2025, 1, 12),
            new VehicleCapacity(4, 350),
            45_000m);

        repository.Add(vehicle);
        var found = repository.TryGet(vehicle.Id, out var loaded);

        Assert.True(found);
        Assert.Same(vehicle, loaded);
        Assert.Single(repository.GetAll());
    }

    [Fact]
    public void Add_DuplicateIdentity_Throws()
    {
        var repository = new InMemoryRepository<TestEntity>();
        var id = Guid.NewGuid();
        repository.Add(new TestEntity(id));

        Assert.Throws<InvalidOperationException>(() => repository.Add(new TestEntity(id)));
    }

    [Fact]
    public void TryGet_MissingIdentity_ReturnsFalse()
    {
        var repository = new InMemoryRepository<TestEntity>();

        var found = repository.TryGet(Guid.NewGuid(), out var entity);

        Assert.False(found);
        Assert.Null(entity);
    }

    private sealed class TestEntity(Guid id) : IEntity
    {
        public Guid Id { get; } = id;
    }
}
