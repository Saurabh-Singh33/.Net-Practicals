using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DTOs;
using SmartCampusPortal.Models;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers.Api;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class ServiceRequestsController : ControllerBase
{
    private readonly IServiceRequestService _requestService;
    private readonly ILogger<ServiceRequestsController> _logger;

    public ServiceRequestsController(IServiceRequestService requestService, ILogger<ServiceRequestsController> logger)
    {
        _requestService = requestService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all service requests with optional filtering.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ServiceRequest>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] ServiceRequestFilterDto filter)
    {
        var requests = await _requestService.GetRequestsAsync(filter);
        return Ok(ApiResponse<List<ServiceRequest>>.Ok(requests, $"Retrieved {requests.Count} service requests."));
    }

    /// <summary>
    /// Retrieves a service request by its primary ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ServiceRequest>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var request = await _requestService.GetRequestByIdAsync(id);
        if (request == null)
        {
            return NotFound(ApiResponse<object>.Fail($"Service request with ID #{id} was not found."));
        }
        return Ok(ApiResponse<ServiceRequest>.Ok(request));
    }

    /// <summary>
    /// Instant lookup of a service ticket by its Ticket Code (e.g., SC-2026-1001).
    /// </summary>
    [HttpGet("track/{ticketCode}")]
    [ProducesResponseType(typeof(ApiResponse<ServiceRequest>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TrackByCode(string ticketCode)
    {
        var request = await _requestService.GetRequestByTicketCodeAsync(ticketCode);
        if (request == null)
        {
            return NotFound(ApiResponse<object>.Fail($"No ticket matching code '{ticketCode}' found in the smart campus registry."));
        }
        return Ok(ApiResponse<ServiceRequest>.Ok(request, "Ticket details retrieved successfully."));
    }

    /// <summary>
    /// Creates a new campus service request.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ServiceRequest>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ServiceRequestCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid request payload. Please verify required fields.", ModelState));
        }

        var created = await _requestService.CreateRequestAsync(dto);
        _logger.LogInformation("New Service Request created: {TicketCode} for {RequesterName}", created.TicketCode, created.RequesterName);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ApiResponse<ServiceRequest>.Ok(created, $"Ticket #{created.TicketCode} has been logged and queued for assignment."));
    }

    /// <summary>
    /// Updates status, technician assignment, work notes, and resolution.
    /// </summary>
    [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<ServiceRequest>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] ServiceRequestUpdateStatusDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid update parameters.", ModelState));
        }

        var updated = await _requestService.UpdateStatusAsync(id, dto);
        if (updated == null)
        {
            return NotFound(ApiResponse<object>.Fail($"Service request with ID #{id} was not found."));
        }

        return Ok(ApiResponse<ServiceRequest>.Ok(updated, $"Ticket #{updated.TicketCode} updated to '{updated.Status}'."));
    }

    /// <summary>
    /// Submits student rating and feedback for a resolved service request.
    /// </summary>
    [HttpPost("{id:int}/feedback")]
    [ProducesResponseType(typeof(ApiResponse<ServiceRequest>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubmitFeedback(int id, [FromBody] ServiceRequestFeedbackDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.Fail("Invalid feedback input.", ModelState));
        }

        var updated = await _requestService.SubmitFeedbackAsync(id, dto);
        if (updated == null)
        {
            return NotFound(ApiResponse<object>.Fail($"Service request with ID #{id} was not found."));
        }

        return Ok(ApiResponse<ServiceRequest>.Ok(updated, "Thank you! Your feedback has been recorded."));
    }

    /// <summary>
    /// Deletes a service request by ID.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _requestService.DeleteRequestAsync(id);
        if (!deleted)
        {
            return NotFound(ApiResponse<object>.Fail($"Service request with ID #{id} was not found."));
        }

        return Ok(ApiResponse<object>.Ok(new { id }, $"Service request #{id} deleted successfully."));
    }
}
