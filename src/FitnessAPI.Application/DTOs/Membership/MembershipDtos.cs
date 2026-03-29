using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Application.DTOs.Membership;

public class MembershipPlanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationInDays { get; set; }
    public bool IsActive { get; set; }
    public int? MaxWorkoutsPerWeek { get; set; }
    public bool HasPersonalTrainer { get; set; }
    public bool HasNutritionPlan { get; set; }
    public bool HasGroupClasses { get; set; }
    public string? Features { get; set; }
}

public class CreateMembershipPlanDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MembershipType Type { get; set; }
    public decimal Price { get; set; }
    public int DurationInDays { get; set; }
    public int? MaxWorkoutsPerWeek { get; set; }
    public bool HasPersonalTrainer { get; set; }
    public bool HasNutritionPlan { get; set; }
    public bool HasGroupClasses { get; set; }
    public string? Features { get; set; }
}

public class MembershipDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public string PlanType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool AutoRenew { get; set; }
    public int DaysRemaining { get; set; }
    public bool IsExpired => EndDate < DateTime.UtcNow;
}

public class CreateMembershipDto
{
    public int UserId { get; set; }
    public int MembershipPlanId { get; set; }
    public DateTime StartDate { get; set; }
    public bool AutoRenew { get; set; } = false;
    public string? Notes { get; set; }
}

public class PaymentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public string? Description { get; set; }
    public DateTime PaymentDate { get; set; }
}

public class CreatePaymentDto
{
    public int UserId { get; set; }
    public int? MembershipId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public string? Description { get; set; }
}
