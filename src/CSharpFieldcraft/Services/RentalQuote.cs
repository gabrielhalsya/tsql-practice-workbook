using CSharpFieldcraft.Domain.Vehicles;

namespace CSharpFieldcraft.Services;

public sealed record RentalQuote(
    string RegistrationNumber,
    VehicleKind VehicleKind,
    int Quantity,
    string UnitName,
    decimal Amount);
