namespace CSharpFieldcraft.Domain.Vehicles;

public sealed class Taxi : Vehicle
{
    public Taxi(
        string registrationNumber,
        DateOnly registeredOn,
        VehicleCapacity capacity,
        decimal farePerTrip)
        : base(registrationNumber, registeredOn, capacity)
    {
        FarePerTrip = EnsureNonNegative(farePerTrip, nameof(farePerTrip));
    }

    public decimal FarePerTrip { get; }

    public override VehicleKind Kind => VehicleKind.Taxi;

    public override string UnitName => "trip(s)";

    protected override decimal CalculatePriceCore(int units) => FarePerTrip * units;
}
