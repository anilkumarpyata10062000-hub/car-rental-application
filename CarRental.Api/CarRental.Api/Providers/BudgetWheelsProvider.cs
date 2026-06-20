using CarRental.Api.Models;

namespace CarRental.Api.Providers;

/// <summary>
/// BudgetWheels stub — weekend surcharge pricing, basic insurance, non-refundable.
/// May return unavailable for some categories (Minivan in Birmingham for test coverage).
/// Pricing calculated night-by-night — never rate × days.
/// </summary>
public class BudgetWheelsProvider : ICarRentalProvider
{
    public string ProviderName => "BudgetWheels";

    private const decimal WeekendMultiplier = 1.20m;

    // Deterministic per-category base rates (GBP/day)
    private static readonly Dictionary<VehicleCategory, decimal> BaseRates = new()
    {
        { VehicleCategory.Economy, 32.00m },
        { VehicleCategory.Compact, 41.00m },
        { VehicleCategory.SUV,     67.00m },
        { VehicleCategory.Minivan, 74.00m },
    };

    // Deterministic unavailability: Minivan unavailable in Birmingham
    private static bool IsUnavailable(string pickupLocation, VehicleCategory category)
        => category == VehicleCategory.Minivan &&
           pickupLocation.Equals("Birmingham", StringComparison.OrdinalIgnoreCase);

    public Task<IEnumerable<VehicleAvailabilityResult>> SearchAsync(
        string pickupLocation,
        DateOnly from,
        DateOnly to,
        VehicleCategory? category,
        CancellationToken ct = default)
    {
        var categories = category.HasValue
            ? new[] { category.Value }
            : Enum.GetValues<VehicleCategory>();

        var results = categories
            .Where(cat => !IsUnavailable(pickupLocation, cat)) // Filter unavailable
            .Select(cat =>
            {
                var rate = BaseRates[cat];
                var total = CalculateTotal(rate, from, to);
                var days = to.DayNumber - from.DayNumber;
                var perDay = days > 0 ? Math.Round(total / days, 2) : rate;

                return new VehicleAvailabilityResult(
                    ResultId: $"BW-{cat}-{from:yyyyMMdd}-{to:yyyyMMdd}",
                    Provider: ProviderName,
                    Category: cat,
                    PerDayRate: rate, // Always show base rate, not blended average
                    TotalPrice: Math.Round(total, 2),
                    Currency: "GBP",
                    InsuranceLevel: InsuranceLevel.Basic,
                    CancellationPolicy: CancellationPolicy.NonRefundable
                );
            });

        return Task.FromResult<IEnumerable<VehicleAvailabilityResult>>(results);
    }

    /// <summary>
    /// Iterates each rental night and applies 20% surcharge to Friday, Saturday, Sunday nights.
    /// This is the night STARTING on that day — e.g., Friday night is the night of Friday.
    /// </summary>
    public static decimal CalculateTotal(decimal baseRate, DateOnly from, DateOnly to)
    {
        decimal total = 0m;
        var current = from;

        while (current < to)
        {
            total += current.DayOfWeek is DayOfWeek.Friday or DayOfWeek.Saturday or DayOfWeek.Sunday
                ? baseRate * WeekendMultiplier
                : baseRate;

            current = current.AddDays(1);
        }

        return total;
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
            CancellationPolicy: CancellationPolicy.NonRefundable
        );
        return Task.FromResult(confirmation);
    }
}
