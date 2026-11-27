using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.DTOs;
using SmartCampusPortal.Models;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers.Api;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class AnalyticsController : ControllerBase
{
    private readonly IServiceRequestService _requestService;
    private readonly ICampusCatalogService _catalogService;

    public AnalyticsController(IServiceRequestService requestService, ICampusCatalogService catalogService)
    {
        _requestService = requestService;
        _catalogService = catalogService;
    }

    /// <summary>
    /// Retrieves overall real-time KPI metrics for Smart Campus Portal.
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ApiResponse<CampusStatsDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _requestService.GetCampusStatsAsync();
        return Ok(ApiResponse<CampusStatsDto>.Ok(stats, "Real-time statistics calculated."));
    }

    /// <summary>
    /// Retrieves all active service categories in the smart campus catalog.
    /// </summary>
    [HttpGet("services")]
    [ProducesResponseType(typeof(ApiResponse<List<CampusService>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServices()
    {
        var services = await _catalogService.GetAllServicesAsync();
        return Ok(ApiResponse<List<CampusService>>.Ok(services, $"Retrieved {services.Count} active campus services."));
    }
}
