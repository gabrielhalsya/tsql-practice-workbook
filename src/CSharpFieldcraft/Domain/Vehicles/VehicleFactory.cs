namespace CSharpFieldcraft.Domain.Vehicles;

/// <summary>Converts immutable input records into validated domain objects.</summary>
public sealed class VehicleFactory : IVehicleFactory
{
    public Vehicle Create(VehicleDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        return draft switch
        {
            SuvDraft suv => new Suv(
                suv.RegistrationNumber,
                suv.RegisteredOn,
                suv.Capacity,
                suv.DailyRate,
                suv.DriverFee),
            TaxiDraft taxi => new Taxi(
                taxi.RegistrationNumber,
                taxi.RegisteredOn,
                taxi.Capacity,
                taxi.FarePerTrip),
            JetDraft jet => new Jet(
                jet.RegistrationNumber,
                jet.RegisteredOn,
                jet.Capacity,
                jet.DailyCharterRate,
                jet.CrewFee),
            _ => throw new ArgumentOutOfRangeException(nameof(draft), draft, "Unsupported vehicle draft type.")
        };
    }
}
