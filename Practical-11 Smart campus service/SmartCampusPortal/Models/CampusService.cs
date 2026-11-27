using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.Models;

public class CampusService
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [StringLength(50)]
    public string IconClass { get; set; } = "bi-gear";

    [Range(1, 168)]
    public int EstimatedSlaHours { get; set; } = 24;

    [Required, EmailAddress, StringLength(120)]
    public string DepartmentEmail { get; set; } = string.Empty;

    [StringLength(100)]
    public string LeadOfficer { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation property
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}
