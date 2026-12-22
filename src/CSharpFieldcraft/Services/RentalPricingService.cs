using CSharpFieldcraft.Domain.Vehicles;

namespace CSharpFieldcraft.Services;

public sealed class RentalPricingService
{
    public RentalQuote Quote(Vehicle vehicle, int quantity)
    {
        ArgumentNullException.ThrowIfNull(vehicle);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), quantity, "Quantity must be greater than zero.");
        }

        return new RentalQuote(
            vehicle.RegistrationNumber,
            vehicle.Kind,
            quantity,
            vehicle.UnitName,
            vehicle.CalculatePrice(quantity));
    }
}
