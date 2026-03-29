using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Application.DTOs.Exercise;

public class ExerciseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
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
    public bool IsActive { get; set; }
}

public class CreateExerciseDto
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
}

public class UpdateExerciseDto : CreateExerciseDto
{
    public bool IsActive { get; set; } = true;
}

public class ExerciseFilterDto
{
    public string? Search { get; set; }
    public ExerciseCategory? Category { get; set; }
    public DifficultyLevel? Difficulty { get; set; }
    public string? MuscleGroup { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
