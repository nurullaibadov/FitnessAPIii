using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Domain.Entities;

public class Payment : BaseEntity
{
    public int UserId { get; set; }
    public int? MembershipId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public PaymentMethod Method { get; set; }
    public string? TransactionId { get; set; }
    public string? Description { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string? ReceiptUrl { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public Membership? Membership { get; set; }
}

public class Appointment : BaseEntity
{
    public int MemberId { get; set; }
    public int TrainerId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public string? Notes { get; set; }
    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled, NoShow
    public string? Location { get; set; }
    public bool IsOnline { get; set; } = false;
    public string? MeetingLink { get; set; }
    public string? CancellationReason { get; set; }

    // Navigation
    public User Member { get; set; } = null!;
    public User Trainer { get; set; } = null!;
}

public class BodyMeasurement : BaseEntity
{
    public int UserId { get; set; }
    public DateTime MeasurementDate { get; set; }
    public double? WeightKg { get; set; }
    public double? HeightCm { get; set; }
    public double? BMI { get; set; }
    public double? BodyFatPercentage { get; set; }
    public double? MuscleMassKg { get; set; }
    public double? WaistCm { get; set; }
    public double? HipCm { get; set; }
    public double? ChestCm { get; set; }
    public double? ArmCm { get; set; }
    public double? ThighCm { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
}

public class Achievement : BaseEntity
{
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public string Type { get; set; } = string.Empty; // Workout, Nutrition, Streak, Milestone
    public DateTime EarnedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public User User { get; set; } = null!;
}

public class Announcement : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? PublishDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? ImageUrl { get; set; }
    public string? TargetAudience { get; set; } // All, Members, Trainers
}
