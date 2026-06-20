using CarRental.Api.Models;

namespace CarRental.Api.Providers;

public interface ICarRentalProvider
{
    string ProviderName { get; }

    Task<IEnumerable<VehicleAvailabilityResult>> SearchAsync(
        string pickupLocation,
        DateOnly from,
        DateOnly to,
        VehicleCategory? category,
        CancellationToken ct = default);

    Task<BookingConfirmation> BookAsync(
        BookingRequest request,
        CancellationToken ct = default);
}
