using CSharpFieldcraft.Domain.Vehicles;

namespace CSharpFieldcraft.Services;

public sealed class RentalDesk
{
    public event EventHandler<VehicleRentedEventArgs>? VehicleRented;

    public void CompleteRental(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        VehicleRented?.Invoke(this, new VehicleRentedEventArgs(vehicle));
    }
}

public sealed class VehicleRentedEventArgs : EventArgs
{
    public VehicleRentedEventArgs(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        Vehicle = vehicle;
    }

    public Vehicle Vehicle { get; }
}
