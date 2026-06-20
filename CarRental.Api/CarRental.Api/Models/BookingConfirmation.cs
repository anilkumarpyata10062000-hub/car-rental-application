namespace CarRental.Api.Models;

public record BookingConfirmation(
    string ReferenceNumber,
    string Provider,
    VehicleCategory Category,
    string PickupLocation,
    DateOnly From,
    DateOnly To,
    string DriverName,
    DocumentType DocumentType,
    string DocumentNumber,
    decimal TotalPrice,
    string Currency,
    InsuranceLevel InsuranceLevel,
    CancellationPolicy CancellationPolicy
);
