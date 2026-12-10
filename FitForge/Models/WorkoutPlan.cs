using System.ComponentModel.DataAnnotations;
using FitForge.Data;

namespace FitForge.Models;

public class WorkoutPlan
{
    [Key]
    public int PlanId { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Goal { get; set; }

    [StringLength(30)]
    public string? Level { get; set; }

    [Required]
    public string TrainerId { get; set; } = string.Empty;
    public ApplicationUser? Trainer { get; set; }

    public string? ClientId { get; set; }
    public ApplicationUser? Client { get; set; }

    public List<Exercise> Exercises { get; set; } = new();
}