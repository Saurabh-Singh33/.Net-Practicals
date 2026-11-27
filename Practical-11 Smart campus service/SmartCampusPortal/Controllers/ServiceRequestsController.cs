using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DTOs;
using SmartCampusPortal.Models;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers;

public class ServiceRequestsController : Controller
{
    private readonly IServiceRequestService _requestService;
    private readonly ICampusCatalogService _catalogService;

    public ServiceRequestsController(
        IServiceRequestService requestService,
        ICampusCatalogService catalogService)
    {
        _requestService = requestService;
        _catalogService = catalogService;
    }

    // GET: /ServiceRequests
    public async Task<IActionResult> Index(
        string? searchTerm,
        RequestStatus? status,
        RequestPriority? priority,
        int? campusServiceId,
        string? building)
    {
        var filter = new ServiceRequestFilterDto
        {
            SearchTerm = searchTerm,
            Status = status,
            Priority = priority,
            CampusServiceId = campusServiceId,
            Building = building
        };

        var requests = await _requestService.GetRequestsAsync(filter);
        var services = await _catalogService.GetAllServicesAsync();

        var viewModel = new ServiceRequestIndexViewModel
        {
            Requests = requests,
            Services = services,
            Filter = filter
        };

        return View(viewModel);
    }

    // GET: /ServiceRequests/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var request = await _requestService.GetRequestByIdAsync(id);
        if (request == null)
        {
            TempData["ErrorMessage"] = $"Service ticket with ID #{id} was not found.";
            return RedirectToAction(nameof(Index));
        }

        return View(request);
    }

    // GET: /ServiceRequests/Create
    public async Task<IActionResult> Create(int? serviceId)
    {
        var services = await _catalogService.GetAllServicesAsync();
        var model = new ServiceRequestCreateViewModel
        {
            Services = services,
            RequestDto = new ServiceRequestCreateDto
            {
                CampusServiceId = serviceId ?? (services.FirstOrDefault()?.Id ?? 1),
                CampusBuilding = "Aryabhatta Block A"
            }
        };

        return View(model);
    }

    // POST: /ServiceRequests/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceRequestCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Services = await _catalogService.GetAllServicesAsync();
            return View(model);
        }

        var created = await _requestService.CreateRequestAsync(model.RequestDto);
        TempData["SuccessMessage"] = $"Your ticket has been generated successfully! Reference Code: {created.TicketCode}";
        return RedirectToAction(nameof(Details), new { id = created.Id });
    }

    // GET: /ServiceRequests/Manage/5
    public async Task<IActionResult> Manage(int id)
    {
        var request = await _requestService.GetRequestByIdAsync(id);
        if (request == null)
        {
            TempData["ErrorMessage"] = $"Service ticket #{id} was not found.";
            return RedirectToAction(nameof(Index));
        }

        var dto = new ServiceRequestUpdateStatusDto
        {
            Status = request.Status,
            AssignedTechnician = request.AssignedTechnician,
            TechnicianNotes = request.TechnicianNotes,
            ResolutionSummary = request.ResolutionSummary
        };

        ViewBag.Request = request;
        return View(dto);
    }

    // POST: /ServiceRequests/Manage/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Manage(int id, ServiceRequestUpdateStatusDto dto)
    {
        if (!ModelState.IsValid)
        {
            var req = await _requestService.GetRequestByIdAsync(id);
            ViewBag.Request = req;
            return View(dto);
        }

        var updated = await _requestService.UpdateStatusAsync(id, dto);
        if (updated == null)
        {
            TempData["ErrorMessage"] = $"Could not update ticket #{id}.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = $"Ticket #{updated.TicketCode} status updated to {updated.Status}.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET: /ServiceRequests/Track?code=SC-2026-1001
    public async Task<IActionResult> Track(string? code)
    {
        ServiceRequest? request = null;
        if (!string.IsNullOrWhiteSpace(code))
        {
            request = await _requestService.GetRequestByTicketCodeAsync(code);
            if (request == null)
            {
                ViewBag.ErrorMessage = $"No ticket found matching reference code '{code.Trim().ToUpper()}'. Please verify and try again.";
            }
        }

        ViewBag.SearchCode = code;
        return View(request);
    }

    // POST: /ServiceRequests/Feedback/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Feedback(int id, int rating, string? comments)
    {
        var dto = new ServiceRequestFeedbackDto
        {
            Rating = rating,
            Feedback = comments
        };

        var updated = await _requestService.SubmitFeedbackAsync(id, dto);
        if (updated != null)
        {
            TempData["SuccessMessage"] = "Thank you! Your feedback and rating have been recorded.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}
