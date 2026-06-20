using CarRental.Api.Models;

namespace CarRental.Api.Services;

public class DocumentValidationService
{
    public record ValidationResult(bool IsValid, string? ErrorMessage);

    public ValidationResult Validate(string pickupLocation, DocumentType documentType)
    {
        if (LocationRegistry.IsDomestic(pickupLocation))
        {
            if (documentType != DocumentType.NationalId)
                return new ValidationResult(false,
                    $"Domestic pickup location '{pickupLocation}' requires a National ID. Passport is not accepted.");

            return new ValidationResult(true, null);
        }

        if (LocationRegistry.IsInternational(pickupLocation))
        {
            if (documentType != DocumentType.Passport)
                return new ValidationResult(false,
                    $"International pickup location '{pickupLocation}' requires a Passport. National ID is not accepted.");

            return new ValidationResult(true, null);
        }

        // Unknown location — treat as international (safer default)
        if (documentType != DocumentType.Passport)
            return new ValidationResult(false,
                $"Unknown pickup location '{pickupLocation}' — Passport required as a precaution.");

        return new ValidationResult(true, null);
    }
}
