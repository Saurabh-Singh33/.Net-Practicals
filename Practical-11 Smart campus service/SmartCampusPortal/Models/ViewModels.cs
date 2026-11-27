using SmartCampusPortal.DTOs;

namespace SmartCampusPortal.Models;

public class HomeDashboardViewModel
{
    public CampusStatsDto Stats { get; set; } = new();
    public List<CampusService> Services { get; set; } = new();
    public List<ServiceRequest> RecentRequests { get; set; } = new();
    public List<Facility> FeaturedFacilities { get; set; } = new();
}

public class ServiceRequestIndexViewModel
{
    public List<ServiceRequest> Requests { get; set; } = new();
    public List<CampusService> Services { get; set; } = new();
    public ServiceRequestFilterDto Filter { get; set; } = new();
}

public class ServiceRequestCreateViewModel
{
    public ServiceRequestCreateDto RequestDto { get; set; } = new();
    public List<CampusService> Services { get; set; } = new();
}

public class FacilityBookingViewModel
{
    public FacilityBookingDto BookingDto { get; set; } = new();
    public List<Facility> Facilities { get; set; } = new();
}
