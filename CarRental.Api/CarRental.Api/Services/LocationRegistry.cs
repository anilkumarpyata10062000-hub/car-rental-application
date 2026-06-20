using System.Collections.Generic;
using System.Linq;

namespace CarRental.Api.Services;

public class LocationRegistry
{
    private readonly List<string> _locations = new()
    {
        "New York",
        "London",
        "Berlin",
        "Tokyo"
    };

    public IEnumerable<string> GetAll() => _locations;

    public static readonly HashSet<string> DomesticLocations = new(StringComparer.OrdinalIgnoreCase)
    {
        "London",
        "Manchester",
        "Birmingham",
        "Edinburgh",
        "Bristol"
    };

    public static readonly HashSet<string> InternationalLocations = new(StringComparer.OrdinalIgnoreCase)
    {
        "Paris",
        "New York",
        "Tokyo",
        "Dubai",
        "Sydney"
    };

    public static IEnumerable<string> AllLocations =>
        DomesticLocations.Concat(InternationalLocations);

    public static bool IsDomestic(string location) =>
        DomesticLocations.Contains(location);

    public static bool IsInternational(string location) =>
        InternationalLocations.Contains(location);

    public static bool IsKnown(string location) =>
        IsDomestic(location) || IsInternational(location);
}
