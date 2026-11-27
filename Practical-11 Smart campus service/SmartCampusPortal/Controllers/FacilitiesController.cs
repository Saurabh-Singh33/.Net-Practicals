using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DTOs;
using SmartCampusPortal.Models;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers;

public class FacilitiesController : Controller
{
    private readonly IFacilityService _facilityService;

    public FacilitiesController(IFacilityService facilityService)
    {
        _facilityService = facilityService;
    }

    // GET: /Facilities
    public async Task<IActionResult> Index()
    {
        var facilities = await _facilityService.GetAllFacilitiesAsync();
        return View(facilities);
    }

    // GET: /Facilities/Book?facilityId=1
    public async Task<IActionResult> Book(int? facilityId)
    {
        var facilities = await _facilityService.GetAllFacilitiesAsync();
        var model = new FacilityBookingViewModel
        {
            Facilities = facilities,
            BookingDto = new FacilityBookingDto
            {
                FacilityId = facilityId ?? (facilities.FirstOrDefault()?.Id ?? 1),
                StartTime = DateTime.UtcNow.AddHours(2),
                EndTime = DateTime.UtcNow.AddHours(4),
                AttendeesCount = 20
            }
        };

        return View(model);
    }

    // POST: /Facilities/Book
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(FacilityBookingViewModel model)
    {
        if (model.BookingDto.EndTime <= model.BookingDto.StartTime)
        {
            ModelState.AddModelError("BookingDto.EndTime", "End time must be after start time.");
        }

        if (!ModelState.IsValid)
        {
            model.Facilities = await _facilityService.GetAllFacilitiesAsync();
            return View(model);
        }

        var booking = await _facilityService.BookFacilityAsync(model.BookingDto);
        TempData["SuccessMessage"] = $"Facility reserved successfully! Booking Reference: {booking.BookingCode}";
        return RedirectToAction(nameof(Bookings));
    }

    // GET: /Facilities/Bookings
    public async Task<IActionResult> Bookings(int? facilityId)
    {
        var bookings = await _facilityService.GetBookingsAsync(facilityId);
        ViewBag.SelectedFacilityId = facilityId;
        ViewBag.Facilities = await _facilityService.GetAllFacilitiesAsync();
        return View(bookings);
    }
}
