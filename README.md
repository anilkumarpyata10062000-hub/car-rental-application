# CarRental.Api

Lightweight .NET 8 Web API that provides deterministic car search and booking stubs for integration/testing. Serves an OpenAPI/Swagger UI at the application root.

## Contents
- `Controllers/CarRentalController.cs` — API surface
- `Providers/*` — two deterministic provider stubs (`PremiumDrive`, `BudgetWheels`)
- `Services/*` — search, booking, document validation, location registry
- `Models/*` — request/response and enums
- `Program.cs` — app startup, DI, swagger, JSON options

## Requirements
- .NET 8 SDK

## Run (local)
- Using Visual Studio: open solution and Start Debugging (Swagger UI will open at app root).
- Using CLI:
  - `dotnet build`
  - `dotnet run --project CarRental.Api/CarRental.Api.csproj`
  - Open: `http://localhost:5213/` (or verify console output for actual URL)

## API Quick Examples
- GET locations
  - `GET /cars/locations`
- Search (query params)
  - `GET /cars/search?pickup=London&from=2026-08-10&to=2026-08-12&category=Compact`
- Book (JSON body)
  - `POST /cars/book` with `BookingRequest` JSON (see `spec.md`)
- Get booking
  - `GET /cars/booking/{reference}`

## Notes
- Swagger is served at root for convenience (`/swagger` can be used if you change `RoutePrefix`).
- Enum values can be sent as strings (e.g. `"Economy"`) — ensure the app was restarted so JSON enum converter is active. Numeric values also accepted.
- Bookings are stored in-memory (no persistent storage). Suitable for testing and demos.
