using CarRental.Api.Models;
using CarRental.Api.Providers;

namespace CarRental.Api.Services;

public class CarSearchService
{
    private readonly IEnumerable<ICarRentalProvider> _providers;

    public CarSearchService(IEnumerable<ICarRentalProvider> providers)
    {
        _providers = providers;
    }

    /// <summary>
    /// Queries all registered providers in parallel and returns a unified, normalised list.
    /// Adding a new provider requires only DI registration — no changes here.
    /// </summary>
    public async Task<IEnumerable<VehicleAvailabilityResult>> SearchAllAsync(
        string pickupLocation,
        DateOnly from,
        DateOnly to,
        VehicleCategory? category,
        CancellationToken ct = default)
    {
        var tasks = _providers.Select(p => p.SearchAsync(pickupLocation, from, to, category, ct));
        var allResults = await Task.WhenAll(tasks);
        return allResults.SelectMany(r => r);
    }
}
