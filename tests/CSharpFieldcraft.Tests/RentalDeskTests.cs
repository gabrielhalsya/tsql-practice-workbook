using CSharpFieldcraft.Domain.Vehicles;
using CSharpFieldcraft.Services;

namespace CSharpFieldcraft.Tests;

public sealed class RentalDeskTests
{
    [Fact]
    public void CompleteRental_RaisesVehicleRentedEvent()
    {
        var desk = new RentalDesk();
        var vehicle = new Taxi(
            "D 11 UK",
            new DateOnly(2025, 1, 12),
            new VehicleCapacity(4, 350),
            45_000m);
        Vehicle? received = null;
        desk.VehicleRented += (_, args) => received = args.Vehicle;

        desk.CompleteRental(vehicle);

        Assert.Same(vehicle, received);
    }

    [Fact]
    public void CompleteRental_RejectsNullVehicle()
    {
        var desk = new RentalDesk();

        Assert.Throws<ArgumentNullException>(() => desk.CompleteRental(null!));
    }
}
