using Microsoft.EntityFrameworkCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.DTOs;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.Services;

public class CampusCatalogService : ICampusCatalogService
{
    private readonly SmartCampusDbContext _context;

    public CampusCatalogService(SmartCampusDbContext context)
    {
        _context = context;
    }

    public async Task<List<CampusService>> GetAllServicesAsync(bool onlyActive = true)
    {
        var query = _context.CampusServices.AsQueryable();
        if (onlyActive)
        {
            query = query.Where(s => s.IsActive);
        }
        return await query.OrderBy(s => s.Category).ThenBy(s => s.Name).ToListAsync();
    }

    public async Task<CampusService?> GetServiceByIdAsync(int id)
    {
        return await _context.CampusServices
            .Include(s => s.ServiceRequests)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}

public class ServiceRequestService : IServiceRequestService
{
    private readonly SmartCampusDbContext _context;

    public ServiceRequestService(SmartCampusDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceRequest> CreateRequestAsync(ServiceRequestCreateDto dto)
    {
        // Generate unique ticket code: SC-YEAR-RANDOM
        var year = DateTime.UtcNow.Year;
        var count = await _context.ServiceRequests.CountAsync() + 1001;
        var ticketCode = $"SC-{year}-{count}";

        while (await _context.ServiceRequests.AnyAsync(r => r.TicketCode == ticketCode))
        {
            count++;
            ticketCode = $"SC-{year}-{count}";
        }

        var request = new ServiceRequest
        {
            TicketCode = ticketCode,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            CampusServiceId = dto.CampusServiceId,
            RequesterName = dto.RequesterName.Trim(),
            RequesterRole = dto.RequesterRole,
            RequesterId = dto.RequesterId.Trim(),
            RequesterEmail = dto.RequesterEmail.Trim(),
            RequesterPhone = dto.RequesterPhone.Trim(),
            CampusBuilding = dto.CampusBuilding.Trim(),
            RoomOrArea = dto.RoomOrArea.Trim(),
            Priority = dto.Priority,
            Status = RequestStatus.Submitted,
            CreatedAt = DateTime.UtcNow
        };

        _context.ServiceRequests.Add(request);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        await _context.Entry(request).Reference(r => r.CampusService).LoadAsync();
        return request;
    }

    public async Task<List<ServiceRequest>> GetRequestsAsync(ServiceRequestFilterDto? filter = null)
    {
        var query = _context.ServiceRequests
            .Include(r => r.CampusService)
            .AsQueryable();

        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(r => r.TicketCode.ToLower().Contains(term)
                    || r.Title.ToLower().Contains(term)
                    || r.RequesterName.ToLower().Contains(term)
                    || r.RequesterId.ToLower().Contains(term)
                    || r.CampusBuilding.ToLower().Contains(term)
                    || r.RoomOrArea.ToLower().Contains(term));
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(r => r.Status == filter.Status.Value);
            }

            if (filter.Priority.HasValue)
            {
                query = query.Where(r => r.Priority == filter.Priority.Value);
            }

            if (filter.CampusServiceId.HasValue && filter.CampusServiceId.Value > 0)
            {
                query = query.Where(r => r.CampusServiceId == filter.CampusServiceId.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.Building))
            {
                query = query.Where(r => r.CampusBuilding == filter.Building.Trim());
            }
        }

        return await query.OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task<ServiceRequest?> GetRequestByIdAsync(int id)
    {
        return await _context.ServiceRequests
            .Include(r => r.CampusService)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<ServiceRequest?> GetRequestByTicketCodeAsync(string ticketCode)
    {
        if (string.IsNullOrWhiteSpace(ticketCode)) return null;

        var code = ticketCode.Trim().ToUpperInvariant();
        return await _context.ServiceRequests
            .Include(r => r.CampusService)
            .FirstOrDefaultAsync(r => r.TicketCode.ToUpper() == code);
    }

    public async Task<ServiceRequest?> UpdateStatusAsync(int id, ServiceRequestUpdateStatusDto dto)
    {
        var request = await _context.ServiceRequests
            .Include(r => r.CampusService)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (request == null) return null;

        request.Status = dto.Status;
        if (!string.IsNullOrWhiteSpace(dto.AssignedTechnician))
        {
            request.AssignedTechnician = dto.AssignedTechnician.Trim();
        }

        if (!string.IsNullOrWhiteSpace(dto.TechnicianNotes))
        {
            request.TechnicianNotes = dto.TechnicianNotes.Trim();
        }

        if (!string.IsNullOrWhiteSpace(dto.ResolutionSummary))
        {
            request.ResolutionSummary = dto.ResolutionSummary.Trim();
        }

        request.UpdatedAt = DateTime.UtcNow;

        if (dto.Status == RequestStatus.Resolved && request.ResolvedAt == null)
        {
            request.ResolvedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<ServiceRequest?> SubmitFeedbackAsync(int id, ServiceRequestFeedbackDto dto)
    {
        var request = await _context.ServiceRequests.FindAsync(id);
        if (request == null) return null;

        request.StudentRating = Math.Clamp(dto.Rating, 1, 5);
        request.StudentFeedback = dto.Feedback?.Trim();
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<bool> DeleteRequestAsync(int id)
    {
        var request = await _context.ServiceRequests.FindAsync(id);
        if (request == null) return false;

        _context.ServiceRequests.Remove(request);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<CampusStatsDto> GetCampusStatsAsync()
    {
        var total = await _context.ServiceRequests.CountAsync();
        var pending = await _context.ServiceRequests.CountAsync(r => r.Status == RequestStatus.Submitted || r.Status == RequestStatus.Assigned);
        var inProgress = await _context.ServiceRequests.CountAsync(r => r.Status == RequestStatus.InProgress);
        var resolved = await _context.ServiceRequests.CountAsync(r => r.Status == RequestStatus.Resolved);
        var closed = await _context.ServiceRequests.CountAsync(r => r.Status == RequestStatus.Closed);

        var ratedRequests = await _context.ServiceRequests.Where(r => r.StudentRating.HasValue).ToListAsync();
        var avgRating = ratedRequests.Count > 0 ? ratedRequests.Average(r => r.StudentRating!.Value) : 4.8;

        var activeServices = await _context.CampusServices.CountAsync(s => s.IsActive);
        var totalFacilities = await _context.Facilities.CountAsync();
        var activeBookings = await _context.FacilityBookings.CountAsync(b => b.Status == BookingStatus.Confirmed && b.EndTime >= DateTime.UtcNow);

        return new CampusStatsDto
        {
            TotalRequests = total,
            PendingRequests = pending,
            InProgressRequests = inProgress,
            ResolvedRequests = resolved,
            ClosedRequests = closed,
            AverageRating = Math.Round(avgRating, 1),
            ActiveServicesCount = activeServices,
            TotalFacilitiesCount = totalFacilities,
            ActiveBookingsCount = activeBookings
        };
    }
}

public class FacilityService : IFacilityService
{
    private readonly SmartCampusDbContext _context;

    public FacilityService(SmartCampusDbContext context)
    {
        _context = context;
    }

    public async Task<List<Facility>> GetAllFacilitiesAsync()
    {
        return await _context.Facilities
            .Include(f => f.Bookings.Where(b => b.EndTime >= DateTime.UtcNow))
            .OrderBy(f => f.Building)
            .ThenBy(f => f.Name)
            .ToListAsync();
    }

    public async Task<Facility?> GetFacilityByIdAsync(int id)
    {
        return await _context.Facilities
            .Include(f => f.Bookings.OrderByDescending(b => b.StartTime))
            .FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<FacilityBooking> BookFacilityAsync(FacilityBookingDto dto)
    {
        var count = await _context.FacilityBookings.CountAsync() + 501;
        var bookingCode = $"BK-{DateTime.UtcNow.Year}-{count}";

        var booking = new FacilityBooking
        {
            BookingCode = bookingCode,
            FacilityId = dto.FacilityId,
            BookedBy = dto.BookedBy.Trim(),
            UserDepartment = dto.UserDepartment.Trim(),
            UserEmail = dto.UserEmail.Trim(),
            Purpose = dto.Purpose.Trim(),
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            AttendeesCount = dto.AttendeesCount,
            Status = BookingStatus.Confirmed,
            CreatedAt = DateTime.UtcNow
        };

        _context.FacilityBookings.Add(booking);
        await _context.SaveChangesAsync();

        await _context.Entry(booking).Reference(b => b.Facility).LoadAsync();
        return booking;
    }

    public async Task<List<FacilityBooking>> GetBookingsAsync(int? facilityId = null)
    {
        var query = _context.FacilityBookings
            .Include(b => b.Facility)
            .AsQueryable();

        if (facilityId.HasValue)
        {
            query = query.Where(b => b.FacilityId == facilityId.Value);
        }

        return await query.OrderByDescending(b => b.StartTime).ToListAsync();
    }
}
