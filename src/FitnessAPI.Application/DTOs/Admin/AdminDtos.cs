namespace FitnessAPI.Application.DTOs.Admin;

public class DashboardStatsDto
{
    public int TotalUsers { get; set; }
    public int ActiveMembers { get; set; }
    public int TotalTrainers { get; set; }
    public int ActiveMemberships { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int TotalWorkoutsToday { get; set; }
    public int NewUsersThisMonth { get; set; }
    public int TotalExercises { get; set; }
    public int PendingAppointments { get; set; }
    public List<RevenueByMonthDto> RevenueByMonth { get; set; } = new();
    public List<MembershipDistributionDto> MembershipDistribution { get; set; } = new();
}

public class RevenueByMonthDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
}

public class MembershipDistributionDto
{
    public string PlanName { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}

public class AnnouncementDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? PublishDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? ImageUrl { get; set; }
    public string? TargetAudience { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAnnouncementDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime? PublishDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? ImageUrl { get; set; }
    public string? TargetAudience { get; set; } = "All";
}

public class AppointmentDto
{
    public int Id { get; set; }
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public int DurationMinutes { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? Location { get; set; }
    public bool IsOnline { get; set; }
    public string? MeetingLink { get; set; }
}

public class CreateAppointmentDto
{
    public int TrainerId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public string? Notes { get; set; }
    public string? Location { get; set; }
    public bool IsOnline { get; set; } = false;
    public string? MeetingLink { get; set; }
}

public class BodyMeasurementDto
{
    public int Id { get; set; }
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
}

public class CreateBodyMeasurementDto
{
    public DateTime MeasurementDate { get; set; } = DateTime.UtcNow;
    public double? WeightKg { get; set; }
    public double? HeightCm { get; set; }
    public double? BodyFatPercentage { get; set; }
    public double? MuscleMassKg { get; set; }
    public double? WaistCm { get; set; }
    public double? HipCm { get; set; }
    public double? ChestCm { get; set; }
    public double? ArmCm { get; set; }
    public double? ThighCm { get; set; }
    public string? Notes { get; set; }
}
