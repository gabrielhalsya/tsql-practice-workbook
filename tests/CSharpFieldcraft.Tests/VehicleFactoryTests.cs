using CSharpFieldcraft.Domain.Vehicles;

namespace CSharpFieldcraft.Tests;

public sealed class VehicleFactoryTests
{
    private readonly VehicleFactory _factory = new();

    [Fact]
    public void Create_SuvDraft_ReturnsSuvWithNormalizedRegistration()
    {
        var draft = new SuvDraft(
            " ba 2131 m ",
            new DateOnly(2025, 1, 10),
            new VehicleCapacity(5, 550),
            400_000m,
            140_000m);

        var vehicle = _factory.Create(draft);

        var suv = Assert.IsType<Suv>(vehicle);
        Assert.Equal("BA 2131 M", suv.RegistrationNumber);
        Assert.Equal(400_000m, suv.DailyRate);
        Assert.Equal(140_000m, suv.DriverFee);
    }

    [Fact]
    public void Create_TaxiDraft_ReturnsTaxiWithExpectedFare()
    {
        var draft = new TaxiDraft(
            "D 11 UK",
            new DateOnly(2025, 1, 12),
            new VehicleCapacity(4, 350),
            45_000m);

        var vehicle = _factory.Create(draft);

        var taxi = Assert.IsType<Taxi>(vehicle);
        Assert.Equal(45_000m, taxi.FarePerTrip);
        Assert.Equal(VehicleKind.Taxi, taxi.Kind);
    }

    [Fact]
    public void Create_JetDraft_ReturnsJetWithExpectedRates()
    {
        var draft = new JetDraft(
            "PK-GBC",
            new DateOnly(2025, 1, 15),
            new VehicleCapacity(12, 1_200),
            15_000_000m,
            2_500_000m);

        var vehicle = _factory.Create(draft);

        var jet = Assert.IsType<Jet>(vehicle);
        Assert.Equal(15_000_000m, jet.DailyCharterRate);
        Assert.Equal(2_500_000m, jet.CrewFee);
    }

    [Fact]
    public void Create_NullDraft_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _factory.Create(null!));
    }

    [Fact]
    public void VehicleCapacity_RejectsInvalidValues()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new VehicleCapacity(0, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new VehicleCapacity(2, -1));
    }

    [Fact]
    public void Vehicle_RejectsDefaultCapacity()
    {
        Assert.Throws<ArgumentException>(() => new Taxi(
            "D 11 UK",
            new DateOnly(2025, 1, 12),
            default,
            45_000m));
    }

    [Fact]
    public void Vehicle_RejectsBlankRegistration()
    {
        Assert.Throws<ArgumentException>(() => new Suv(
            "  ",
            new DateOnly(2025, 1, 10),
            new VehicleCapacity(5, 550),
            400_000m,
            140_000m));
    }
}
