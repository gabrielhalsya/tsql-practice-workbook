namespace CSharpFieldcraft.Domain.Vehicles;

/// <summary>Immutable input record used by the vehicle factory.</summary>
public abstract record VehicleDraft(
    string RegistrationNumber,
    DateOnly RegisteredOn,
    VehicleCapacity Capacity);

public sealed record SuvDraft(
    string RegistrationNumber,
    DateOnly RegisteredOn,
    VehicleCapacity Capacity,
    decimal DailyRate,
    decimal DriverFee)
    : VehicleDraft(RegistrationNumber, RegisteredOn, Capacity);

public sealed record TaxiDraft(
    string RegistrationNumber,
    DateOnly RegisteredOn,
    VehicleCapacity Capacity,
    decimal FarePerTrip)
    : VehicleDraft(RegistrationNumber, RegisteredOn, Capacity);

public sealed record JetDraft(
    string RegistrationNumber,
    DateOnly RegisteredOn,
    VehicleCapacity Capacity,
    decimal DailyCharterRate,
    decimal CrewFee)
    : VehicleDraft(RegistrationNumber, RegisteredOn, Capacity);
