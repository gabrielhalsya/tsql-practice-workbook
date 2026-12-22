using CSharpFieldcraft.Domain.Vehicles;

namespace CSharpFieldcraft.Demos;

internal static class DemoData
{
    public static IReadOnlyList<Vehicle> CreateFleet()
    {
        var factory = new VehicleFactory();
        var registeredOn = new DateOnly(2025, 1, 10);

        return
        [
            factory.Create(new SuvDraft(
                "BA 2131 M",
                registeredOn,
                new VehicleCapacity(5, 550),
                dailyRate: 400_000m,
                driverFee: 140_000m)),
            factory.Create(new TaxiDraft(
                "D 11 UK",
                registeredOn.AddDays(2),
                new VehicleCapacity(4, 350),
                farePerTrip: 45_000m)),
            factory.Create(new JetDraft(
                "PK-GBC",
                registeredOn.AddDays(5),
                new VehicleCapacity(12, 1_200),
                dailyCharterRate: 15_000_000m,
                crewFee: 2_500_000m))
        ];
    }
}
