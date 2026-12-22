namespace CSharpFieldcraft.Domain.Vehicles;

public sealed class Suv : Vehicle
{
    public Suv(
        string registrationNumber,
        DateOnly registeredOn,
        VehicleCapacity capacity,
        decimal dailyRate,
        decimal driverFee)
        : base(registrationNumber, registeredOn, capacity)
    {
        DailyRate = EnsureNonNegative(dailyRate, nameof(dailyRate));
        DriverFee = EnsureNonNegative(driverFee, nameof(driverFee));
    }

    public decimal DailyRate { get; }

    public decimal DriverFee { get; }

    public override VehicleKind Kind => VehicleKind.Suv;

    public override string UnitName => "day(s)";

    protected override decimal CalculatePriceCore(int units) => (DailyRate * units) + DriverFee;
}
