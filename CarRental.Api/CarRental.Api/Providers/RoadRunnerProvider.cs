using CarRental.Api.Models;

namespace CarRental.Api.Providers;

/// <summary>
/// RoadRunner — tiered pricing by rental duration. Economy and Compact only.
/// Added without modifying ICarRentalProvider, aggregation logic, or existing providers.
/// Only this file + DI registration in Program.cs changed.
/// </summary>
public class RoadRunnerProvider : ICarRentalProvider
{
    public string ProviderName => "RoadRunner";

    // Tiered rates per category (GBP/day)
    private static readonly Dictionary<VehicleCategory, (decimal Premium, decimal Standard, decimal Discounted)> Rates = new()
    {
        { VehicleCategory.Economy, (55.00m, 42.00m, 35.00m) },
        { VehicleCategory.Compact, (68.00m, 52.00m, 44.00m) },
    };

    // Only Economy and Compact supported
    private static readonly HashSet<VehicleCategory> SupportedCategories =
        new() { VehicleCategory.Economy, VehicleCategory.Compact };

    private static decimal GetDailyRate(VehicleCategory category, int days)
    {
        var (premium, standard, discounted) = Rates[category];
        return days switch
        {
            <= 3 => premium,
            <= 7 => standard,
            _ => discounted
        };
    }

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

        var results = categories
            .Where(cat => SupportedCategories.Contains(cat)) // SUV and Minivan unavailable
            .Select(cat =>
            {
                var rate = GetDailyRate(cat, days);
                var total = rate * days;
                return new VehicleAvailabilityResult(
                    ResultId: $"RR-{cat}-{from:yyyyMMdd}-{to:yyyyMMdd}",
                    Provider: ProviderName,
                    Category: cat,
                    PerDayRate: rate,
                    TotalPrice: Math.Round(total, 2),
                    Currency: "GBP",
                    InsuranceLevel: InsuranceLevel.Basic,
                    CancellationPolicy: CancellationPolicy.FreeCancellation72h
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
            InsuranceLevel: InsuranceLevel.Basic,
            CancellationPolicy: CancellationPolicy.FreeCancellation72h
        );
        return Task.FromResult(confirmation);
    }
}
