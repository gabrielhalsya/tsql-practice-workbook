using CSharpFieldcraft.Domain.Vehicles;

namespace CSharpFieldcraft.Demos;

internal static class LanguageDemo
{
    public static Task RunAsync()
    {
        object candidate = DemoData.CreateFleet()[0];

        if (candidate is Suv suv)
        {
            Console.WriteLine($"Pattern match: {suv.RegistrationNumber} is an SUV.");
        }

        object notAVehicle = "not a vehicle";
        var optionalVehicle = notAVehicle as Vehicle;
        Console.WriteLine(optionalVehicle is null
            ? "Safe cast: the value was not a Vehicle."
            : "Safe cast succeeded.");

        var capacity = new VehicleCapacity(5, 550);
        var copiedCapacity = new VehicleCapacity(7, capacity.CargoLitres);
        Console.WriteLine($"Readonly record struct: original seats={capacity.Seats}, copied seats={copiedCapacity.Seats}.");

        const string rawQuantity = "12";
        if (int.TryParse(rawQuantity, out var quantity))
        {
            Console.WriteLine($"TryParse succeeded: {quantity}.");
        }

        return Task.CompletedTask;
    }
}
