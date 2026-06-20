namespace CarRental.Api.Models;

public record VehicleAvailabilityResult(
    string ResultId,
    string Provider,
    VehicleCategory Category,
    decimal PerDayRate,
    decimal TotalPrice,
    string Currency,
    InsuranceLevel InsuranceLevel,
    CancellationPolicy CancellationPolicy
);
