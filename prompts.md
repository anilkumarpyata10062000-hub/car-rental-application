# Useful Prompts (for developers / reviewers)

- "Show me unit tests that verify `BudgetWheelsProvider.CalculateTotal` logic for weekend surcharge."
- "Add OpenAPI examples for `POST /cars/book` and `GET /cars/search` with sample JSON payloads."
- "Generate integration tests that exercise search + book + get booking flow using the in-memory booking store."
- "Refactor booking storage to use an interface `IBookingStore` and a pluggable implementation backed by `ConcurrentDictionary`."
- "Explain why we added `DateOnlyJsonConverter` and how clients should format dates."
- "List potential security concerns if this stubbed API is exposed publicly and suggest mitigations."
- "Create a Postman collection for the main endpoints with sample requests and environment variables."
