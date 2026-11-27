using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartCampusPortal.Models;

public class FacilityBooking
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string BookingCode { get; set; } = string.Empty;

    [Required]
    public int FacilityId { get; set; }

    [ForeignKey(nameof(FacilityId))]
    public Facility? Facility { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Organized By / Name")]
    public string BookedBy { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Department / Club")]
    public string UserDepartment { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    [Display(Name = "Email")]
    public string UserEmail { get; set; } = string.Empty;

    [Required, StringLength(300)]
    [Display(Name = "Purpose / Agenda")]
    public string Purpose { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Start Time")]
    public DateTime StartTime { get; set; }

    [Required]
    [Display(Name = "End Time")]
    public DateTime EndTime { get; set; }

    [Range(1, 500)]
    [Display(Name = "Expected Attendees")]
    public int AttendeesCount { get; set; } = 10;

    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
