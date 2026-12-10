using System.ComponentModel.DataAnnotations;

namespace FitForge.Models;

public class Exercise
{
    [Key]
    public int ExerciseId { get; set; }

    [Required]
    public int PlanId { get; set; }
    public WorkoutPlan? Plan { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(50)]
    public string? MuscleGroup { get; set; }

    [Range(0, 100, ErrorMessage = "Sets must be between 0 and 100")]
    public int? Sets { get; set; }

    [Range(0, 1000, ErrorMessage = "Reps must be between 0 and 1000")]
    public int? Reps { get; set; }
}