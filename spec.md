# API Specification — CarRental.Api

Base path: `/`

## Endpoints

### GET /cars/locations
- Response: 200 OK
- Body: `string[]` — list of pickup locations

### GET /cars/search
- Query parameters:
  - `pickup` (string) — required
  - `from` (date, `yyyy-MM-dd`) — required
  - `to` (date, `yyyy-MM-dd`) — required; must be after `from`
  - `category` (enum `VehicleCategory`) — optional
- Responses:
  - 200 OK: `VehicleAvailabilityResult[]`
  - 400 Bad Request: Problem details or simple `{ error: "msg" }` when validation fails
- Behavior:
  - Queries all registered providers in parallel.
  - BudgetWheels pricing applies weekend surcharge.
  - Providers may filter unavailable vehicles (e.g., Minivan unavailable in Birmingham).
  - Results are normalized to `VehicleAvailabilityResult`.

### POST /cars/book
- Body: `BookingRequest` JSON
  - Fields: `ResultId`, `Provider`, `Category`, `PickupLocation`, `From`, `To`, `DriverName`, `DocumentType`, `DocumentNumber`, `TotalPrice`, `Currency`, `InsuranceLevel`, `CancellationPolicy`
- Responses:
  - 200 OK: `BookingConfirmation` on success
  - 400 Bad Request: `{ error: "message" }` when validation fails (missing body or document rules)
- Behavior:
  - Validates documents using `DocumentValidationService`:
    - Domestic pickups require `NationalId`
    - International pickups require `Passport`
    - Unknown locations default to requiring `Passport`
  - Delegates booking to provider `BookAsync`
  - Stores confirmation in-memory for retrieval

### GET /cars/booking/{reference}
- Path: `reference` (string)
- Responses:
  - 200 OK: `BookingConfirmation`
  - 404 Not Found: when reference not known

## Models (summary)

- `VehicleAvailabilityResult`
  - `ResultId` (string)
  - `Provider` (string)
  - `Category` (VehicleCategory)
  - `PerDayRate` (decimal)
  - `TotalPrice` (decimal)
  - `Currency` (string)
  - `InsuranceLevel` (enum)
  - `CancellationPolicy` (enum)

- `BookingRequest`
  - `ResultId`, `Provider`, `Category`, `PickupLocation`, `From`, `To`, `DriverName`, `DocumentType`, `DocumentNumber`, `TotalPrice`, `Currency`, `InsuranceLevel`, `CancellationPolicy`

- `BookingConfirmation` — same as request plus `ReferenceNumber`.

## Enums
- `VehicleCategory`: `Economy`, `Compact`, `SUV`, `Minivan`
- `DocumentType`: `Passport`, `NationalId`
- `InsuranceLevel`: `Comprehensive`, `Basic`
- `CancellationPolicy`: `FreeCancellation48h`, `FreeCancellation72h`, `NonRefundable`

## Errors and Validation
- 400 if `pickup`, `from` or `to` missing
- 400 if `to` <= `from`
- 400 if document validation fails (detailed message)
- 404 for unknown booking reference

## Providers (stubs)
- `PremiumDrive` — flat per-day rates, comprehensive insurance, free cancellation, always available
- `BudgetWheels` — base rates with weekend surcharge, basic insurance, non-refundable, deterministic unavailability (Minivan in Birmingham)
