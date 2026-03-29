using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Domain.Entities;

public class Exercise : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ExerciseCategory Category { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public string? MuscleGroups { get; set; }
    public string? Equipment { get; set; }
    public string? Instructions { get; set; }
    public string? VideoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public int? DefaultSets { get; set; }
    public int? DefaultReps { get; set; }
    public int? DefaultDurationSeconds { get; set; }
    public double? DefaultWeightKg { get; set; }
    public int? RestSeconds { get; set; }
    public int? CaloriesPerMinute { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
    public ICollection<WorkoutPlanExercise> WorkoutPlanExercises { get; set; } = new List<WorkoutPlanExercise>();
}
