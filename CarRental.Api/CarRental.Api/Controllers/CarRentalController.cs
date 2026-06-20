using CarRental.Api.Models;
using CarRental.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.Api.Controllers;

[ApiController]
[Route("cars")]
public class CarRentalController : ControllerBase
{
    private readonly CarSearchService _carSearch;
    private readonly BookingService _booking;
    private readonly LocationRegistry _locations;
    private readonly DocumentValidationService _docValidator;

    public CarRentalController(CarSearchService carSearch, BookingService booking, LocationRegistry locations, DocumentValidationService docValidator)
    {
        _carSearch = carSearch;
        _booking = booking;
        _locations = locations;
        _docValidator = docValidator;
    }

    [HttpGet("locations")]
    public IActionResult GetLocations()
    {
        var items = _locations.GetAll();
        if (items == null)
            return NotFound();
        return Ok(items);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery(Name = "pickup")] string? pickup,
        [FromQuery(Name = "from")] DateOnly? from,
        [FromQuery(Name = "to")] DateOnly? to,
        [FromQuery(Name = "category")] VehicleCategory? category)
    {
        // Required parameters
        if (string.IsNullOrWhiteSpace(pickup))
            return BadRequest(new { error = "pickup is required" });
        if (!from.HasValue)
            return BadRequest(new { error = "from is required" });
        if (!to.HasValue)
            return BadRequest(new { error = "to is required" });

        if (to <= from)
            return BadRequest(new { error = "'to' must be after 'from'" });

        var result = await _carSearch.SearchAllAsync(pickup, from.Value, to.Value, category);
        return Ok(result);
    }

    [HttpPost("book")]
    public async Task<IActionResult> Book([FromBody] BookingRequest? request)
    {
        if (request is null)
            return BadRequest(new { error = "request" });

        // Validate mandatory fields implicitly via types; validate documents per rules
        var validation = _docValidator.Validate(request.PickupLocation, request.DocumentType);
        if (!validation.IsValid)
            return BadRequest(new { error = validation.ErrorMessage });

        var confirmation = await _booking.BookAsync(request);
        return Ok(confirmation);
    }

    [HttpGet("booking/{reference}")]
    public IActionResult GetBooking([FromRoute] string reference)
    {
        var booking = _booking.GetBooking(reference);
        if (booking is null)
            return NotFound();
        return Ok(booking);
    }
}
