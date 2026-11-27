using SmartCampusPortal.DTOs;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Services;

public interface ICampusCatalogService
{
    Task<List<CampusService>> GetAllServicesAsync(bool onlyActive = true);
    Task<CampusService?> GetServiceByIdAsync(int id);
}

public interface IServiceRequestService
{
    Task<ServiceRequest> CreateRequestAsync(ServiceRequestCreateDto dto);
    Task<List<ServiceRequest>> GetRequestsAsync(ServiceRequestFilterDto? filter = null);
    Task<ServiceRequest?> GetRequestByIdAsync(int id);
    Task<ServiceRequest?> GetRequestByTicketCodeAsync(string ticketCode);
    Task<ServiceRequest?> UpdateStatusAsync(int id, ServiceRequestUpdateStatusDto dto);
    Task<ServiceRequest?> SubmitFeedbackAsync(int id, ServiceRequestFeedbackDto dto);
    Task<bool> DeleteRequestAsync(int id);
    Task<CampusStatsDto> GetCampusStatsAsync();
}

public interface IFacilityService
{
    Task<List<Facility>> GetAllFacilitiesAsync();
    Task<Facility?> GetFacilityByIdAsync(int id);
    Task<FacilityBooking> BookFacilityAsync(FacilityBookingDto dto);
    Task<List<FacilityBooking>> GetBookingsAsync(int? facilityId = null);
}
