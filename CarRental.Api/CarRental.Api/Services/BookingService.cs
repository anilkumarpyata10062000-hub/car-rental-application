using System.Collections.Concurrent;
using CarRental.Api.Models;
using CarRental.Api.Providers;

namespace CarRental.Api.Services;

public class BookingService
{
    private readonly IEnumerable<ICarRentalProvider> _providers;
    private readonly ConcurrentDictionary<string, BookingConfirmation> _bookings = new();

    public BookingService(IEnumerable<ICarRentalProvider> providers)
    {
        _providers = providers;
    }

    public async Task<BookingConfirmation> BookAsync(BookingRequest request, CancellationToken ct = default)
    {
        var provider = _providers.FirstOrDefault(p =>
            p.ProviderName.Equals(request.Provider, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Provider '{request.Provider}' not found.");

        var confirmation = await provider.BookAsync(request, ct);
        _bookings[confirmation.ReferenceNumber] = confirmation;
        return confirmation;
    }

    public BookingConfirmation? GetBooking(string referenceNumber)
        => _bookings.TryGetValue(referenceNumber.ToUpperInvariant(), out var booking)
            ? booking
            : null;
}
