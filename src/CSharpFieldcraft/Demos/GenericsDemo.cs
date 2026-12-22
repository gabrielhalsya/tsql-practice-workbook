using CSharpFieldcraft.Domain.Contracts;
using CSharpFieldcraft.Domain.Vehicles;
using CSharpFieldcraft.Repositories;

namespace CSharpFieldcraft.Demos;

internal static class GenericsDemo
{
    public static Task RunAsync()
    {
        IRepository<Vehicle> repository = new InMemoryRepository<Vehicle>();

        foreach (var vehicle in DemoData.CreateFleet())
        {
            repository.Add(vehicle);
        }

        PrintSummary(repository);
        return Task.CompletedTask;
    }

    private static void PrintSummary<T>(IRepository<T> repository) where T : class, IEntity
    {
        var items = repository.GetAll();
        Console.WriteLine($"Generic repository contains {items.Count} entities.");

        foreach (var item in items)
        {
            Console.WriteLine($"- {typeof(T).Name} | {item.Id}");
        }
    }
}
