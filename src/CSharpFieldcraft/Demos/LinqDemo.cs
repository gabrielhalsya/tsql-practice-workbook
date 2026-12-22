using CSharpFieldcraft.Domain.Vehicles;

namespace CSharpFieldcraft.Demos;

internal static class LinqDemo
{
    public static Task RunAsync()
    {
        var fleet = DemoData.CreateFleet();

        var methodSyntax = fleet
            .Where(vehicle => vehicle.Kind != VehicleKind.Taxi)
            .OrderBy(vehicle => vehicle.RegistrationNumber)
            .Select(vehicle => $"{vehicle.Kind}: {vehicle.RegistrationNumber}");

        Console.WriteLine("Method syntax:");
        foreach (var item in methodSyntax)
        {
            Console.WriteLine($"- {item}");
        }

        var querySyntax =
            from vehicle in fleet
            where vehicle.Capacity.Seats >= 5
            orderby vehicle.Capacity.Seats descending
            select vehicle;

        Console.WriteLine("Query syntax — vehicles with at least five seats:");
        foreach (var vehicle in querySyntax)
        {
            Console.WriteLine($"- {vehicle.RegistrationNumber}: {vehicle.Capacity.Seats} seats");
        }

        var grouped = fleet.GroupBy(vehicle => vehicle.Kind);
        Console.WriteLine("Grouped counts:");
        foreach (var group in grouped)
        {
            Console.WriteLine($"- {group.Key}: {group.Count()}");
        }

        return Task.CompletedTask;
    }
}
