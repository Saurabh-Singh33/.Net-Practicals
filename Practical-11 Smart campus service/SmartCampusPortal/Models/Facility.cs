using System.ComponentModel.DataAnnotations;

namespace SmartCampusPortal.Models;

public class Facility
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Building { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Floor { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int Capacity { get; set; } = 30;

    [Required, StringLength(500)]
    public string EquipmentSummary { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;

    [StringLength(300)]
    public string ImageUrl { get; set; } = "/images/facility-default.jpg";

    public ICollection<FacilityBooking> Bookings { get; set; } = new List<FacilityBooking>();
}
