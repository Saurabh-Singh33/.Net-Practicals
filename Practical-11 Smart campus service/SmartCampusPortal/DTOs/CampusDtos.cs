using System.ComponentModel.DataAnnotations;
using SmartCampusPortal.Models;

namespace SmartCampusPortal.DTOs;

public class ServiceRequestCreateDto
{
    [Required(ErrorMessage = "Title is required")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 150 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please describe the problem")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "Description must be at least 10 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Service category is required")]
    public int CampusServiceId { get; set; }

    [Required(ErrorMessage = "Requester name is required")]
    [StringLength(100)]
    public string RequesterName { get; set; } = string.Empty;

    [Required]
    public RequesterRole RequesterRole { get; set; } = RequesterRole.Student;

    [Required(ErrorMessage = "Student ID or Staff ID is required")]
    [StringLength(30)]
    public string RequesterId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Valid email address is required"), EmailAddress]
    [StringLength(120)]
    public string RequesterEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required"), Phone]
    [StringLength(20)]
    public string RequesterPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campus building is required")]
    [StringLength(100)]
    public string CampusBuilding { get; set; } = string.Empty;

    [Required(ErrorMessage = "Room / Area is required")]
    [StringLength(100)]
    public string RoomOrArea { get; set; } = string.Empty;

    public RequestPriority Priority { get; set; } = RequestPriority.Medium;
}

public class ServiceRequestUpdateStatusDto
{
    [Required]
    public RequestStatus Status { get; set; }

    [StringLength(100)]
    public string? AssignedTechnician { get; set; }

    [StringLength(1000)]
    public string? TechnicianNotes { get; set; }

    [StringLength(1000)]
    public string? ResolutionSummary { get; set; }
}

public class ServiceRequestFeedbackDto
{
    [Required]
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars")]
    public int Rating { get; set; }

    [StringLength(500)]
    public string? Feedback { get; set; }
}

public class ServiceRequestFilterDto
{
    public string? SearchTerm { get; set; }
    public RequestStatus? Status { get; set; }
    public RequestPriority? Priority { get; set; }
    public int? CampusServiceId { get; set; }
    public string? Building { get; set; }
}

public class FacilityBookingDto
{
    [Required]
    public int FacilityId { get; set; }

    [Required, StringLength(100)]
    public string BookedBy { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string UserDepartment { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string UserEmail { get; set; } = string.Empty;

    [Required, StringLength(300)]
    public string Purpose { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [Range(1, 500)]
    public int AttendeesCount { get; set; } = 15;
}

public class CampusStatsDto
{
    public int TotalRequests { get; set; }
    public int PendingRequests { get; set; }
    public int InProgressRequests { get; set; }
    public int ResolvedRequests { get; set; }
    public int ClosedRequests { get; set; }
    public double AverageRating { get; set; }
    public int ActiveServicesCount { get; set; }
    public int TotalFacilitiesCount { get; set; }
    public int ActiveBookingsCount { get; set; }
}
