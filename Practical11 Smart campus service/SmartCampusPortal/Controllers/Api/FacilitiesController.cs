using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DTOs;
using SmartCampusPortal.Models;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers.Api;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class FacilitiesController : ControllerBase
{
    private readonly IFacilityService _facilityService;

    public FacilitiesController(IFacilityService facilityService)
    {
        _facilityService = facilityService;
    }

    /// <summary>
    /// Retrieves all campus smart facilities and their live availability.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<Facility>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var facilities = await _facilityService.GetAllFacilitiesAsync();
        return Ok(ApiResponse<List<Facility>>.Ok(facilities, $"Found {facilities.Count} smart campus facilities."));
    }

    /// <summary>
    /// Retrieves details and reservation calendar for a specific facility.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Facility>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var facility = await _facilityService.GetFacilityByIdAsync(id);
        if (facility == null)
        {
            return NotFound(ApiResponse<object>.Fail($"Facility #{id} was not found."));
        }
        return Ok(ApiResponse<Facility>.Ok(facility));
    }

    /// <summary>
    /// Books a smart facility room or seminar hall.
    /// </summary>
    [HttpPost("book")]
    [ProducesResponseType(typeof(ApiResponse<FacilityBooking>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Book([FromBody] FacilityBookingDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid booking details.", ModelState));
        }

        if (dto.EndTime <= dto.StartTime)
        {
            return BadRequest(ApiResponse<object>.Fail("End time must be later than start time."));
        }

        var booking = await _facilityService.BookFacilityAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = booking.FacilityId }, ApiResponse<FacilityBooking>.Ok(booking, $"Facility reservation confirmed! Booking Reference: {booking.BookingCode}"));
    }

    /// <summary>
    /// Lists facility bookings, optionally filtered by facility ID.
    /// </summary>
    [HttpGet("bookings")]
    [ProducesResponseType(typeof(ApiResponse<List<FacilityBooking>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBookings([FromQuery] int? facilityId)
    {
        var bookings = await _facilityService.GetBookingsAsync(facilityId);
        return Ok(ApiResponse<List<FacilityBooking>>.Ok(bookings, $"Retrieved {bookings.Count} bookings."));
    }
}
