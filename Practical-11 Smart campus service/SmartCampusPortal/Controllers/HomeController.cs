using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartCampusPortal.Models;
using SmartCampusPortal.Services;

namespace SmartCampusPortal.Controllers;

public class HomeController : Controller
{
    private readonly IServiceRequestService _requestService;
    private readonly ICampusCatalogService _catalogService;
    private readonly IFacilityService _facilityService;

    public HomeController(
        IServiceRequestService requestService,
        ICampusCatalogService catalogService,
        IFacilityService facilityService)
    {
        _requestService = requestService;
        _catalogService = catalogService;
        _facilityService = facilityService;
    }

    public async Task<IActionResult> Index()
    {
        var stats = await _requestService.GetCampusStatsAsync();
        var services = await _catalogService.GetAllServicesAsync();
        var allRequests = await _requestService.GetRequestsAsync();
        var recentRequests = allRequests.Take(5).ToList();
        var facilities = await _facilityService.GetAllFacilitiesAsync();

        var viewModel = new HomeDashboardViewModel
        {
            Stats = stats,
            Services = services,
            RecentRequests = recentRequests,
            FeaturedFacilities = facilities.Take(3).ToList()
        };

        return View(viewModel);
    }

    public IActionResult Architecture()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
