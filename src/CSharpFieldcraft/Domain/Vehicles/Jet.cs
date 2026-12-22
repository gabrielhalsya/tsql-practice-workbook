namespace CSharpFieldcraft.Domain.Vehicles;

public sealed class Jet : Vehicle
{
    public Jet(
        string registrationNumber,
        DateOnly registeredOn,
        VehicleCapacity capacity,
        decimal dailyCharterRate,
        decimal crewFee)
        : base(registrationNumber, registeredOn, capacity)
    {
        DailyCharterRate = EnsureNonNegative(dailyCharterRate, nameof(dailyCharterRate));
        CrewFee = EnsureNonNegative(crewFee, nameof(crewFee));
    }

    public decimal DailyCharterRate { get; }

    public decimal CrewFee { get; }

    public override VehicleKind Kind => VehicleKind.Jet;

    public override string UnitName => "day(s)";

    protected override decimal CalculatePriceCore(int units) => (DailyCharterRate * units) + CrewFee;
}
