using CSharpFieldcraft.Domain.Vehicles;
using CSharpFieldcraft.Repositories;
using CSharpFieldcraft.Services;

namespace CSharpFieldcraft.Demos;

internal static class OopDemo
{
    public static Task RunAsync()
    {
        IVehicleFactory factory = new VehicleFactory();
        var suv = factory.Create(new SuvDraft(
            "BA 2131 M",
            new DateOnly(2025, 1, 10),
            new VehicleCapacity(5, 550),
            dailyRate: 400_000m,
            driverFee: 140_000m));
        var taxi = factory.Create(new TaxiDraft(
            "D 11 UK",
            new DateOnly(2025, 1, 12),
            new VehicleCapacity(4, 350),
            farePerTrip: 45_000m));

        IRepository<Vehicle> fleet = new InMemoryRepository<Vehicle>();
        fleet.Add(suv);
        fleet.Add(taxi);

        var pricing = new RentalPricingService();
        var quote = pricing.Quote(suv, quantity: 3);

        Console.WriteLine($"Vehicles stored: {fleet.GetAll().Count}");
        Console.WriteLine($"Quote: {quote.RegistrationNumber} | {quote.Quantity} {quote.UnitName} | {quote.Amount:N0}");
        Console.WriteLine($"Polymorphism: {suv.Kind} and {taxi.Kind} share the Vehicle contract.");
        Console.WriteLine($"Value object: {suv.Capacity.Seats} seats, {suv.Capacity.CargoLitres} L cargo.");

        return Task.CompletedTask;
    }
}
