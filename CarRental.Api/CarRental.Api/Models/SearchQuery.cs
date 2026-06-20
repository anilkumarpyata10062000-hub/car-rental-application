namespace CarRental.Api.Models;

public record SearchQuery(
    string PickupLocation,
    DateOnly From,
    DateOnly To,
    VehicleCategory? Category
);
