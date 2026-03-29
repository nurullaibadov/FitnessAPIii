using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Application.DTOs.Workout;

public class WorkoutDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ScheduledDate { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int? DurationMinutes { get; set; }
    public int? CaloriesBurned { get; set; }
    public int? Rating { get; set; }
    public string? Feedback { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<WorkoutExerciseDto> Exercises { get; set; } = new();
}

public class WorkoutExerciseDto
{
    public int Id { get; set; }
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public string? ExerciseImageUrl { get; set; }
    public int OrderIndex { get; set; }
    public int? Sets { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public double? WeightKg { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }
    public bool IsCompleted { get; set; }
    public int? ActualSets { get; set; }
    public int? ActualReps { get; set; }
    public double? ActualWeightKg { get; set; }
}

public class CreateWorkoutDto
{
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime ScheduledDate { get; set; }
    public int? WorkoutPlanId { get; set; }
    public List<CreateWorkoutExerciseDto> Exercises { get; set; } = new();
}

public class CreateWorkoutExerciseDto
{
    public int ExerciseId { get; set; }
    public int OrderIndex { get; set; }
    public int? Sets { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public double? WeightKg { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }
}

public class UpdateWorkoutDto
{
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime ScheduledDate { get; set; }
}

public class CompleteWorkoutDto
{
    public int DurationMinutes { get; set; }
    public int? CaloriesBurned { get; set; }
    public int? Rating { get; set; }
    public string? Feedback { get; set; }
    public List<CompleteExerciseDto> CompletedExercises { get; set; } = new();
}

public class CompleteExerciseDto
{
    public int WorkoutExerciseId { get; set; }
    public bool IsCompleted { get; set; }
    public int? ActualSets { get; set; }
    public int? ActualReps { get; set; }
    public double? ActualWeightKg { get; set; }
}

public class WorkoutSummaryDto
{
    public int TotalWorkouts { get; set; }
    public int CompletedWorkouts { get; set; }
    public int TotalDurationMinutes { get; set; }
    public int TotalCaloriesBurned { get; set; }
    public double AverageRating { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
}
