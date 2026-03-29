using FitnessAPI.Domain.Common;

namespace FitnessAPI.Domain.Entities;

public class NutritionLog : BaseEntity
{
    public int UserId { get; set; }
    public DateTime LogDate { get; set; }
    public string? Notes { get; set; }
    public double? TotalCalories { get; set; }
    public double? TotalProtein { get; set; }
    public double? TotalCarbs { get; set; }
    public double? TotalFat { get; set; }
    public double? TotalFiber { get; set; }
    public double? WaterIntakeLiters { get; set; }

    // Navigation
    public User User { get; set; } = null!;
    public ICollection<NutritionLogItem> Items { get; set; } = new List<NutritionLogItem>();
}

public class NutritionLogItem : BaseEntity
{
    public int NutritionLogId { get; set; }
    public int FoodItemId { get; set; }
    public string MealType { get; set; } = string.Empty; // Breakfast, Lunch, Dinner, Snack
    public double ServingAmount { get; set; }
    public string ServingUnit { get; set; } = "g";

    // Navigation
    public NutritionLog NutritionLog { get; set; } = null!;
    public FoodItem FoodItem { get; set; } = null!;
}

public class FoodItem : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Barcode { get; set; }
    public double CaloriesPer100g { get; set; }
    public double ProteinPer100g { get; set; }
    public double CarbsPer100g { get; set; }
    public double FatPer100g { get; set; }
    public double? FiberPer100g { get; set; }
    public double? SugarPer100g { get; set; }
    public double? SodiumPer100mg { get; set; }
    public string? Category { get; set; }
    public bool IsVerified { get; set; } = false;

    // Navigation
    public ICollection<NutritionLogItem> NutritionLogItems { get; set; } = new List<NutritionLogItem>();
}
