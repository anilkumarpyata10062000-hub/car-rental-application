# Reflection / Implementation Notes

Decisions
- Attribute-routed controller (`CarRentalController`) used for a clear surface and easy Swagger documentation.
- Two stub providers implemented (`PremiumDrive`, `BudgetWheels`) to demonstrate:
  - Deterministic pricing strategies
  - Availability filtering
  - Representative differences (weekend surcharge, unavailability case)
- `BookingService` stores confirmations in-memory (ConcurrentDictionary) — simple and thread-safe for demo/test purposes.
- Document validation centralized in `DocumentValidationService` to keep rules explicit and reusable.
- JSON handling:
  - `JsonStringEnumConverter` configured so enum names (e.g. `"Economy"`) are accepted by clients.
  - `DateOnlyJsonConverter` added to consistently parse `yyyy-MM-dd`.
- Startup:
  - Swagger enabled and served at root for developer convenience.
  - A small sanitization added to handle misconfigured ASPNETCORE_URLS (markdown links copied into env).

Limitations
- No persistent storage — bookings are volatile and reset on restart.
- No authentication or rate limiting (intended for internal testing only).
- The ASPNETCORE_URLS sanitizer is a pragmatic guard; fix the source env where possible.

Suggested next steps
- Add OpenAPI examples to Swagger (so UI includes sample JSON).
- Add integration tests for the end-to-end scenario.
- Replace in-memory bookings with a simple persisted store if needed (SQLite/EF Core).
- Improve error payloads to use full RFC 7807 `ProblemDetails` with consistent schema.
