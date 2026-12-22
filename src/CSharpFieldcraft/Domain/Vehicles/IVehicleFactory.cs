namespace CSharpFieldcraft.Domain.Vehicles;

public interface IVehicleFactory
{
    Vehicle Create(VehicleDraft draft);
}
