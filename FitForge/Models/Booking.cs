using System.ComponentModel.DataAnnotations;
using FitForge.Data;

namespace FitForge.Models;

public class Booking
{
    [Key]
    public int BookingId { get; set; }

    [Required]
    public string ClientId { get; set; } = string.Empty;
    public ApplicationUser? Client { get; set; }

    [Required(ErrorMessage = "Please choose a time slot")]
    public int AvailabilityId { get; set; }
    public TrainerAvailability? Availability { get; set; }

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Confirmed";

    [StringLength(200)]
    public string? Notes { get; set; }
}
