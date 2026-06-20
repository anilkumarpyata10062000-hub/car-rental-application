using CarRental.Api.Models;
using CarRental.Api.Providers;
using FluentAssertions;
using Xunit;

namespace CarRental.Tests;

public class RoadRunnerProviderTests
{
    private readonly RoadRunnerProvider _provider = new();

    [Fact]
    public async Task Search_ReturnsOnlyEconomyAndCompact()
    {
        var results = (await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null)).ToList();

        results.Should().OnlyContain(r =>
            r.Category == VehicleCategory.Economy ||
            r.Category == VehicleCategory.Compact);
    }

    [Fact]
    public async Task Search_ShortRental_UsesPremiumRate()
    {
        // 2 days = premium tier
        var from = new DateOnly(2025, 1, 6);
        var to = new DateOnly(2025, 1, 8);

        var results = (await _provider.SearchAsync("London", from, to, VehicleCategory.Economy)).ToList();

        results[0].PerDayRate.Should().Be(55.00m); // Economy premium rate
        results[0].TotalPrice.Should().Be(110.00m);
    }

    [Fact]
    public async Task Search_MediumRental_UsesStandardRate()
    {
        // 5 days = standard tier
        var from = new DateOnly(2025, 1, 6);
        var to = new DateOnly(2025, 1, 11);

        var results = (await _provider.SearchAsync("London", from, to, VehicleCategory.Economy)).ToList();

        results[0].PerDayRate.Should().Be(42.00m);
        results[0].TotalPrice.Should().Be(210.00m);
    }

    [Fact]
    public async Task Search_LongRental_UsesDiscountedRate()
    {
        // 10 days = discounted tier
        var from = new DateOnly(2025, 1, 6);
        var to = new DateOnly(2025, 1, 16);

        var results = (await _provider.SearchAsync("London", from, to, VehicleCategory.Economy)).ToList();

        results[0].PerDayRate.Should().Be(35.00m);
        results[0].TotalPrice.Should().Be(350.00m);
    }

    [Fact]
    public async Task Search_CancellationPolicy_IsFreeCancellation72h()
    {
        var results = await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null);

        results.Should().OnlyContain(r => r.CancellationPolicy == CancellationPolicy.FreeCancellation72h);
    }
}
