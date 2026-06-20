namespace CarRental.Api.Models;

public enum VehicleCategory
{
    Economy,
    Compact,
    SUV,
    Minivan
}

public enum DocumentType
{
    Passport,
    NationalId
}

public enum InsuranceLevel
{
    Comprehensive,
    Basic
}

public enum CancellationPolicy
{
    FreeCancellation48h,
    FreeCancellation72h,
    NonRefundable
}
