using System.ComponentModel.DataAnnotations;
using FitForge.Data;

namespace FitForge.Models;

public class TrainerAvailability
{
    [Key]
    public int AvailabilityId { get; set; }

    [Required]
    public string TrainerId { get; set; } = string.Empty;
    public ApplicationUser? Trainer { get; set; }

    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "Start time is required")]
    [DataType(DataType.Time)]
    public TimeOnly StartTime { get; set; }

    [Required(ErrorMessage = "End time is required")]
    [DataType(DataType.Time)]
    public TimeOnly EndTime { get; set; }
}