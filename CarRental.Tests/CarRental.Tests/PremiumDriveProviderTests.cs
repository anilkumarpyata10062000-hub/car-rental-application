using CarRental.Api.Models;
using CarRental.Api.Providers;
using FluentAssertions;
using Xunit;

namespace CarRental.Tests;

public class PremiumDriveProviderTests
{
    private readonly PremiumDriveProvider _provider = new();

    [Fact]
    public async Task Search_ReturnsAllCategories_WhenNoCategoryFilter()
    {
        var results = (await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null)).ToList();

        results.Should().HaveCount(4);
        results.Select(r => r.Category).Should().BeEquivalentTo(
            new[] { VehicleCategory.Economy, VehicleCategory.Compact, VehicleCategory.SUV, VehicleCategory.Minivan });
    }

    [Fact]
    public async Task Search_TotalPrice_IsFlatRateTimesDays()
    {
        // Monday to Friday = 4 days
        var from = new DateOnly(2025, 1, 6);
        var to = new DateOnly(2025, 1, 10);

        var results = (await _provider.SearchAsync("London", from, to, VehicleCategory.Economy)).ToList();

        results.Should().HaveCount(1);
        results[0].TotalPrice.Should().Be(results[0].PerDayRate * 4);
    }

    [Fact]
    public async Task Search_Insurance_IsComprehensive()
    {
        var results = await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null);

        results.Should().OnlyContain(r => r.InsuranceLevel == InsuranceLevel.Comprehensive);
    }

    [Fact]
    public async Task Search_CancellationPolicy_IsFreeCancellation48h()
    {
        var results = await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null);

        results.Should().OnlyContain(r => r.CancellationPolicy == CancellationPolicy.FreeCancellation48h);
    }
}
