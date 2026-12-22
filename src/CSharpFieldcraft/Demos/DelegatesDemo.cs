using CSharpFieldcraft.Domain.Vehicles;
using CSharpFieldcraft.Services;

namespace CSharpFieldcraft.Demos;

internal static class DelegatesDemo
{
    private delegate decimal PricingRule(decimal amount);

    public static Task RunAsync()
    {
        var fleet = DemoData.CreateFleet();
        Predicate<Vehicle> isPremiumVehicle = vehicle => vehicle.Kind == VehicleKind.Jet;
        var premiumVehicles = fleet.Where(vehicle => isPremiumVehicle(vehicle)).ToArray();

        PricingRule discount = ApplyTenPercentDiscount;
        Func<decimal, decimal> tax = amount => decimal.Round(amount * 0.11m, 2);
        Action<string> log = Console.WriteLine;

        var original = 1_000_000m;
        var discounted = discount(original);
        log($"Original: {original:N0}");
        log($"After discount: {discounted:N0}");
        log($"Illustrative tax: {tax(discounted):N0}");
        log($"Premium vehicle count: {premiumVehicles.Length}");

        var desk = new RentalDesk();
        desk.VehicleRented += (_, eventArgs) =>
            log($"Event received: {eventArgs.Vehicle.RegistrationNumber} was rented.");
        desk.CompleteRental(fleet[0]);

        return Task.CompletedTask;
    }

    private static decimal ApplyTenPercentDiscount(decimal amount) => amount * 0.90m;
}
