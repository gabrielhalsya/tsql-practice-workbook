using CSharpFieldcraft.Domain.Contracts;

namespace CSharpFieldcraft.Domain.Vehicles;

/// <summary>Shared state and pricing contract for all rentable vehicle types.</summary>
public abstract class Vehicle : IEntity
{
    protected Vehicle(string registrationNumber, DateOnly registeredOn, VehicleCapacity capacity)
    {
        if (string.IsNullOrWhiteSpace(registrationNumber))
        {
            throw new ArgumentException("A registration number is required.", nameof(registrationNumber));
        }

        if (capacity.Seats <= 0 || capacity.CargoLitres < 0)
        {
            throw new ArgumentException("Vehicle capacity must be created with valid values.", nameof(capacity));
        }

        Id = Guid.NewGuid();
        RegistrationNumber = registrationNumber.Trim().ToUpperInvariant();
        RegisteredOn = registeredOn;
        Capacity = capacity;
    }

    public Guid Id { get; }

    public string RegistrationNumber { get; }

    public DateOnly RegisteredOn { get; }

    public VehicleCapacity Capacity { get; }

    public abstract VehicleKind Kind { get; }

    /// <summary>The unit name is days for SUV/jet and trips for taxi.</summary>
    public abstract string UnitName { get; }

    /// <summary>Calculates the base price for a positive number of domain-specific units.</summary>
    public decimal CalculatePrice(int units)
    {
        if (units <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(units), units, "Quantity must be greater than zero.");
        }

        return CalculatePriceCore(units);
    }

    protected abstract decimal CalculatePriceCore(int units);

    protected static decimal EnsureNonNegative(decimal amount, string parameterName)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, amount, "Amount cannot be negative.");
        }

        return amount;
    }
}
