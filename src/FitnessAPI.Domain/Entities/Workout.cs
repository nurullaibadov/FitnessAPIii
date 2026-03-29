using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Domain.Entities;

public class Workout : BaseEntity
{
    public int UserId { get; set; }
    public int? WorkoutPlanId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public WorkoutStatus Status { get; set; } = WorkoutStatus.Planned;
    public DateTime ScheduledDate { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int? DurationMinutes { get; set; }
    public int? CaloriesBurned { get; set; }
    public int? Rating { get; set; }  // 1-5
    public string? Feedback { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public WorkoutPlan? WorkoutPlan { get; set; }
    public ICollection<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
}

public class WorkoutExercise : BaseEntity
{
    public int WorkoutId { get; set; }
    public int ExerciseId { get; set; }
    public int OrderIndex { get; set; }
    public int? Sets { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public double? WeightKg { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }
    public bool IsCompleted { get; set; } = false;
    public int? ActualSets { get; set; }
    public int? ActualReps { get; set; }
    public double? ActualWeightKg { get; set; }

    // Navigation
    public Workout Workout { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}
