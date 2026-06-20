using CarRental.Api.Models;
using CarRental.Api.Providers;
using CarRental.Api.Services;
using FluentAssertions;
using Xunit;

namespace CarRental.Tests;

public class CarSearchServiceTests
{
    [Fact]
    public async Task SearchAll_AggregatesResultsFromAllProviders()
    {
        var providers = new ICarRentalProvider[]
        {
            new PremiumDriveProvider(),
            new BudgetWheelsProvider(),
            new RoadRunnerProvider()
        };

        var service = new CarSearchService(providers);

        var results = (await service.SearchAllAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null)).ToList();

        results.Should().Contain(r => r.Provider == "PremiumDrive");
        results.Should().Contain(r => r.Provider == "BudgetWheels");
        results.Should().Contain(r => r.Provider == "RoadRunner");
    }

    [Fact]
    public async Task SearchAll_CategoryFilter_AppliesAcrossAllProviders()
    {
        var providers = new ICarRentalProvider[]
        {
            new PremiumDriveProvider(),
            new BudgetWheelsProvider()
        };

        var service = new CarSearchService(providers);

        var results = (await service.SearchAllAsync(
            "London",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            VehicleCategory.Economy)).ToList();

        results.Should().OnlyContain(r => r.Category == VehicleCategory.Economy);
    }

    [Fact]
    public async Task SearchAll_Birmingham_FiltersOutBudgetWheelsMinivan()
    {
        var providers = new ICarRentalProvider[]
        {
            new PremiumDriveProvider(),
            new BudgetWheelsProvider()
        };

        var service = new CarSearchService(providers);

        var results = (await service.SearchAllAsync(
            "Birmingham",
            new DateOnly(2025, 1, 6),
            new DateOnly(2025, 1, 10),
            null)).ToList();

        // PremiumDrive always returns Minivan; BudgetWheels filters it in Birmingham
        var budgetWheelsMinivanResults = results
            .Where(r => r.Provider == "BudgetWheels" && r.Category == VehicleCategory.Minivan);

        budgetWheelsMinivanResults.Should().BeEmpty();

        // PremiumDrive should still return Minivan
        results.Should().Contain(r => r.Provider == "PremiumDrive" && r.Category == VehicleCategory.Minivan);
    }
}
