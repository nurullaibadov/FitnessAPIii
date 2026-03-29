using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Domain.Entities;

public class UserProfile : BaseEntity
{
    public int UserId { get; set; }
    public double? Height { get; set; }          // cm
    public double? Weight { get; set; }          // kg
    public double? TargetWeight { get; set; }    // kg
    public GoalType GoalType { get; set; } = GoalType.GeneralFitness;
    public DifficultyLevel FitnessLevel { get; set; } = DifficultyLevel.Beginner;
    public int? WeeklyWorkoutTarget { get; set; }
    public string? MedicalConditions { get; set; }
    public string? Allergies { get; set; }
    public string? Bio { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}
