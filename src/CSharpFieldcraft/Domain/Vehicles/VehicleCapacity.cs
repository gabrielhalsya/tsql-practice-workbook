namespace CSharpFieldcraft.Domain.Vehicles;

/// <summary>A small value object represented as an immutable value type.</summary>
public readonly record struct VehicleCapacity
{
    public VehicleCapacity(int seats, int cargoLitres)
    {
        if (seats <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seats), seats, "Seats must be greater than zero.");
        }

        if (cargoLitres < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cargoLitres), cargoLitres, "Cargo capacity cannot be negative.");
        }

        Seats = seats;
        CargoLitres = cargoLitres;
    }

    public int Seats { get; }

    public int CargoLitres { get; }
}
