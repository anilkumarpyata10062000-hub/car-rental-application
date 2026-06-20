using CarRental.Api.Models;

namespace CarRental.Api.Providers;

/// <summary>
/// PremiumDrive stub — flat daily rate, comprehensive insurance, free cancellation 48h.
/// Always returns availability for all categories.
/// </summary>
public class PremiumDriveProvider : ICarRentalProvider
{
    public string ProviderName => "PremiumDrive";

    // Deterministic per-category base rates (GBP/day)
    private static readonly Dictionary<VehicleCategory, decimal> DailyRates = new()
    {
        { VehicleCategory.Economy, 45.00m },
        { VehicleCategory.Compact, 58.00m },
        { VehicleCategory.SUV,     85.00m },
        { VehicleCategory.Minivan, 95.00m },
    };

    public Task<IEnumerable<VehicleAvailabilityResult>> SearchAsync(
        string pickupLocation,
        DateOnly from,
        DateOnly to,
        VehicleCategory? category,
        CancellationToken ct = default)
    {
        var days = to.DayNumber - from.DayNumber;
        var categories = category.HasValue
            ? new[] { category.Value }
            : Enum.GetValues<VehicleCategory>();

        var results = categories.Select(cat =>
        {
            var rate = DailyRates[cat];
            var total = rate * days; // Flat rate — no surcharge
            return new VehicleAvailabilityResult(
                ResultId: $"PD-{cat}-{from:yyyyMMdd}-{to:yyyyMMdd}",
                Provider: ProviderName,
                Category: cat,
                PerDayRate: rate,
                TotalPrice: Math.Round(total, 2),
                Currency: "GBP",
                InsuranceLevel: InsuranceLevel.Comprehensive,
                CancellationPolicy: CancellationPolicy.FreeCancellation48h
            );
        });

        return Task.FromResult<IEnumerable<VehicleAvailabilityResult>>(results);
    }

    public Task<BookingConfirmation> BookAsync(BookingRequest request, CancellationToken ct = default)
    {
        var confirmation = new BookingConfirmation(
            ReferenceNumber: Guid.NewGuid().ToString("N").ToUpper()[..8],
            Provider: ProviderName,
            Category: request.Category,
            PickupLocation: request.PickupLocation,
            From: request.From,
            To: request.To,
            DriverName: request.DriverName,
            DocumentType: request.DocumentType,
            DocumentNumber: request.DocumentNumber,
            TotalPrice: request.TotalPrice,
            Currency: request.Currency,
            InsuranceLevel: InsuranceLevel.Comprehensive,
            CancellationPolicy: CancellationPolicy.FreeCancellation48h
        );
        return Task.FromResult(confirmation);
    }
}
