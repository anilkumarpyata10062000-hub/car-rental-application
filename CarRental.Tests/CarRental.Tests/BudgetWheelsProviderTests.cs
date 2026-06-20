using CarRental.Api.Models;
using CarRental.Api.Providers;
using FluentAssertions;
using Xunit;

namespace CarRental.Tests;

public class BudgetWheelsProviderTests
{
    private readonly BudgetWheelsProvider _provider = new();

    [Fact]
    public async Task Search_FiltersUnavailableMinivan_InBirmingham()
    {
        var results = (await _provider.SearchAsync(
            "Birmingham",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null)).ToList();

        results.Should().NotContain(r => r.Category == VehicleCategory.Minivan);
        results.Should().Contain(r => r.Category == VehicleCategory.Economy);
        results.Should().Contain(r => r.Category == VehicleCategory.Compact);
        results.Should().Contain(r => r.Category == VehicleCategory.SUV);
    }

    [Fact]
    public async Task Search_ReturnsMinivan_InLondon()
    {
        var results = (await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null)).ToList();

        results.Should().Contain(r => r.Category == VehicleCategory.Minivan);
    }

    [Fact]
    public async Task Search_CategoryFilter_ReturnsOnlyRequested()
    {
        var results = (await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            VehicleCategory.Economy)).ToList();

        results.Should().HaveCount(1);
        results[0].Category.Should().Be(VehicleCategory.Economy);
    }

    [Fact]
    public async Task Search_Insurance_IsBasic()
    {
        var results = await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            VehicleCategory.Economy);

        results.Should().OnlyContain(r => r.InsuranceLevel == InsuranceLevel.Basic);
    }

    [Fact]
    public async Task Search_CancellationPolicy_IsNonRefundable()
    {
        var results = await _provider.SearchAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            VehicleCategory.Economy);

        results.Should().OnlyContain(r => r.CancellationPolicy == CancellationPolicy.NonRefundable);
    }
}
