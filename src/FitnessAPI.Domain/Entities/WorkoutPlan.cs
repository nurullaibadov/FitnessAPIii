using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Domain.Entities;

public class WorkoutPlan : BaseEntity
{
    public int UserId { get; set; }
    public int? TrainerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public GoalType GoalType { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public int DurationWeeks { get; set; }
    public int WorkoutsPerWeek { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsPublic { get; set; } = false;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
    public ICollection<WorkoutPlanDay> WorkoutPlanDays { get; set; } = new List<WorkoutPlanDay>();
}

public class WorkoutPlanDay : BaseEntity
{
    public int WorkoutPlanId { get; set; }
    public int DayNumber { get; set; }  // 1-7 (Mon-Sun)
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsRestDay { get; set; } = false;

    // Navigation
    public WorkoutPlan WorkoutPlan { get; set; } = null!;
    public ICollection<WorkoutPlanExercise> Exercises { get; set; } = new List<WorkoutPlanExercise>();
}

public class WorkoutPlanExercise : BaseEntity
{
    public int WorkoutPlanDayId { get; set; }
    public int ExerciseId { get; set; }
    public int OrderIndex { get; set; }
    public int? Sets { get; set; }
    public int? Reps { get; set; }
    public int? DurationSeconds { get; set; }
    public double? WeightKg { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public WorkoutPlanDay WorkoutPlanDay { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}
