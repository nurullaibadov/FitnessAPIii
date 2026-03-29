namespace FitnessAPI.Application.DTOs.Nutrition;

public class FoodItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Barcode { get; set; }
    public double CaloriesPer100g { get; set; }
    public double ProteinPer100g { get; set; }
    public double CarbsPer100g { get; set; }
    public double FatPer100g { get; set; }
    public double? FiberPer100g { get; set; }
    public double? SugarPer100g { get; set; }
    public string? Category { get; set; }
    public bool IsVerified { get; set; }
}

public class CreateFoodItemDto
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
    public string? Category { get; set; }
}

public class NutritionLogDto
{
    public int Id { get; set; }
    public DateTime LogDate { get; set; }
    public double? TotalCalories { get; set; }
    public double? TotalProtein { get; set; }
    public double? TotalCarbs { get; set; }
    public double? TotalFat { get; set; }
    public double? TotalFiber { get; set; }
    public double? WaterIntakeLiters { get; set; }
    public string? Notes { get; set; }
    public List<NutritionLogItemDto> Items { get; set; } = new();
}

public class NutritionLogItemDto
{
    public int Id { get; set; }
    public int FoodItemId { get; set; }
    public string FoodName { get; set; } = string.Empty;
    public string MealType { get; set; } = string.Empty;
    public double ServingAmount { get; set; }
    public string ServingUnit { get; set; } = string.Empty;
    public double Calories { get; set; }
    public double Protein { get; set; }
    public double Carbs { get; set; }
    public double Fat { get; set; }
}

public class CreateNutritionLogDto
{
    public DateTime LogDate { get; set; } = DateTime.UtcNow;
    public double? WaterIntakeLiters { get; set; }
    public string? Notes { get; set; }
    public List<CreateNutritionLogItemDto> Items { get; set; } = new();
}

public class CreateNutritionLogItemDto
{
    public int FoodItemId { get; set; }
    public string MealType { get; set; } = "Lunch";
    public double ServingAmount { get; set; }
    public string ServingUnit { get; set; } = "g";
}

public class NutritionSummaryDto
{
    public double? TargetCalories { get; set; }
    public double ConsumedCalories { get; set; }
    public double ConsumedProtein { get; set; }
    public double ConsumedCarbs { get; set; }
    public double ConsumedFat { get; set; }
    public double? WaterIntakeLiters { get; set; }
    public Dictionary<string, double> MealBreakdown { get; set; } = new();
}
