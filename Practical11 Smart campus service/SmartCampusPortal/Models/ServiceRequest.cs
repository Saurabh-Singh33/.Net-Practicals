using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartCampusPortal.Models;

public class ServiceRequest
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string TicketCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 150 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please describe the issue or request in detail")]
    [StringLength(1500, MinimumLength = 10, ErrorMessage = "Description must be at least 10 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select a service category")]
    [Display(Name = "Campus Service")]
    public int CampusServiceId { get; set; }

    [ForeignKey(nameof(CampusServiceId))]
    public CampusService? CampusService { get; set; }

    [Required(ErrorMessage = "Your name is required")]
    [StringLength(100)]
    [Display(Name = "Requester Name")]
    public string RequesterName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Role")]
    public RequesterRole RequesterRole { get; set; } = RequesterRole.Student;

    [Required(ErrorMessage = "Student ID or Staff ID is required")]
    [StringLength(30)]
    [Display(Name = "Student/Staff ID")]
    public string RequesterId { get; set; } = string.Empty;

    [Required, EmailAddress]
    [StringLength(120)]
    [Display(Name = "Contact Email")]
    public string RequesterEmail { get; set; } = string.Empty;

    [Required, Phone]
    [StringLength(20)]
    [Display(Name = "Phone Number")]
    public string RequesterPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Campus building is required")]
    [StringLength(100)]
    [Display(Name = "Campus Building")]
    public string CampusBuilding { get; set; } = string.Empty;

    [Required(ErrorMessage = "Room or Area details are required")]
    [StringLength(100)]
    [Display(Name = "Room / Area / Desk")]
    public string RoomOrArea { get; set; } = string.Empty;

    public RequestPriority Priority { get; set; } = RequestPriority.Medium;

    public RequestStatus Status { get; set; } = RequestStatus.Submitted;

    [StringLength(100)]
    [Display(Name = "Assigned Technician")]
    public string? AssignedTechnician { get; set; }

    [StringLength(1000)]
    [Display(Name = "Technician Work Notes")]
    public string? TechnicianNotes { get; set; }

    [StringLength(1000)]
    [Display(Name = "Resolution Summary")]
    public string? ResolutionSummary { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    [Range(1, 5)]
    [Display(Name = "Student Rating (1-5)")]
    public int? StudentRating { get; set; }

    [StringLength(500)]
    [Display(Name = "Feedback Comments")]
    public string? StudentFeedback { get; set; }
}
