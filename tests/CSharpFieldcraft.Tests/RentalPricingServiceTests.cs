using CSharpFieldcraft.Domain.Vehicles;
using CSharpFieldcraft.Services;

namespace CSharpFieldcraft.Tests;

public sealed class RentalPricingServiceTests
{
    private readonly RentalPricingService _service = new();

    [Fact]
    public void Quote_Suv_CombinesDailyRateAndOneTimeDriverFee()
    {
        var suv = new Suv(
            "BA 2131 M",
            new DateOnly(2025, 1, 10),
            new VehicleCapacity(5, 550),
            dailyRate: 400_000m,
            driverFee: 140_000m);

        var quote = _service.Quote(suv, quantity: 3);

        Assert.Equal(1_340_000m, quote.Amount);
        Assert.Equal("day(s)", quote.UnitName);
        Assert.Equal(3, quote.Quantity);
    }

    [Fact]
    public void Quote_Taxi_MultipliesFareByTripCount()
    {
        var taxi = new Taxi(
            "D 11 UK",
            new DateOnly(2025, 1, 12),
            new VehicleCapacity(4, 350),
            farePerTrip: 45_000m);

        var quote = _service.Quote(taxi, quantity: 4);

        Assert.Equal(180_000m, quote.Amount);
        Assert.Equal("trip(s)", quote.UnitName);
    }

    [Fact]
    public void Quote_Jet_AddsOneTimeCrewFeeToDailyCharterRate()
    {
        var jet = new Jet(
            "PK-GBC",
            new DateOnly(2025, 1, 15),
            new VehicleCapacity(12, 1_200),
            dailyCharterRate: 15_000_000m,
            crewFee: 2_500_000m);

        var quote = _service.Quote(jet, quantity: 2);

        Assert.Equal(32_500_000m, quote.Amount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Quote_RejectsNonPositiveQuantity(int quantity)
    {
        var taxi = new Taxi(
            "D 11 UK",
            new DateOnly(2025, 1, 12),
            new VehicleCapacity(4, 350),
            45_000m);

        Assert.Throws<ArgumentOutOfRangeException>(() => _service.Quote(taxi, quantity));
    }

    [Fact]
    public void Vehicle_RejectsNegativePriceComponents()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Jet(
            "PK-GBC",
            new DateOnly(2025, 1, 15),
            new VehicleCapacity(12, 1_200),
            -1m,
            100m));
    }
}
