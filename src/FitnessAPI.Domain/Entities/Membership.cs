using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Enums;

namespace FitnessAPI.Domain.Entities;

public class Membership : BaseEntity
{
    public int UserId { get; set; }
    public int MembershipPlanId { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool AutoRenew { get; set; } = false;
    public string? Notes { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public MembershipPlan MembershipPlan { get; set; } = null!;
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class MembershipPlan : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public MembershipType Type { get; set; }
    public decimal Price { get; set; }
    public int DurationInDays { get; set; }
    public bool IsActive { get; set; } = true;
    public int? MaxWorkoutsPerWeek { get; set; }
    public bool HasPersonalTrainer { get; set; } = false;
    public bool HasNutritionPlan { get; set; } = false;
    public bool HasGroupClasses { get; set; } = false;
    public string? Features { get; set; }

    // Navigation
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
