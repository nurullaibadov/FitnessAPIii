using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Enums;
using FitnessAPI.Infrastructure.Data;
using BCrypt.Net;

namespace FitnessAPI.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        await SeedMembershipPlansAsync(context);
        await SeedAdminUserAsync(context);
        await SeedExercisesAsync(context);
        await SeedFoodItemsAsync(context);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminUserAsync(AppDbContext context)
    {
        if (context.Users.Any(u => u.Email == "admin@fitnessapi.com")) return;

        var admin = new User
        {
            FirstName = "Super",
            LastName = "Admin",
            Email = "admin@fitnessapi.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123456"),
            Role = UserRole.SuperAdmin,
            IsEmailVerified = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(admin);
        await context.SaveChangesAsync();

        context.UserProfiles.Add(new UserProfile
        {
            UserId = admin.Id,
            GoalType = GoalType.GeneralFitness,
            FitnessLevel = DifficultyLevel.Advanced
        });

        var trainer = new User
        {
            FirstName = "John",
            LastName = "Trainer",
            Email = "trainer@fitnessapi.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Trainer@123456"),
            Role = UserRole.Trainer,
            IsEmailVerified = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(trainer);
        await context.SaveChangesAsync();

        context.UserProfiles.Add(new UserProfile
        {
            UserId = trainer.Id,
            Bio = "Certified personal trainer with 10+ years of experience.",
            GoalType = GoalType.GeneralFitness,
            FitnessLevel = DifficultyLevel.Expert
        });

        var member = new User
        {
            FirstName = "Jane",
            LastName = "Member",
            Email = "member@fitnessapi.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Member@123456"),
            Role = UserRole.Member,
            IsEmailVerified = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.Users.Add(member);
        await context.SaveChangesAsync();

        context.UserProfiles.Add(new UserProfile
        {
            UserId = member.Id,
            Height = 170,
            Weight = 75,
            TargetWeight = 68,
            GoalType = GoalType.WeightLoss,
            FitnessLevel = DifficultyLevel.Beginner,
            WeeklyWorkoutTarget = 4,
            City = "Istanbul",
            Country = "Turkey"
        });
    }

    private static async Task SeedMembershipPlansAsync(AppDbContext context)
    {
        if (context.MembershipPlans.Any()) return;

        var plans = new List<MembershipPlan>
        {
            new()
            {
                Name = "Basic",
                Description = "Perfect for beginners. Access to gym facilities and basic equipment.",
                Type = MembershipType.Basic,
                Price = 29.99m,
                DurationInDays = 30,
                MaxWorkoutsPerWeek = 3,
                HasPersonalTrainer = false,
                HasNutritionPlan = false,
                HasGroupClasses = false,
                Features = "Gym Access,Locker Room,Basic Equipment",
                IsActive = true
            },
            new()
            {
                Name = "Standard",
                Description = "Great for regular gym-goers. Includes group classes and nutrition tracking.",
                Type = MembershipType.Standard,
                Price = 59.99m,
                DurationInDays = 30,
                MaxWorkoutsPerWeek = 5,
                HasPersonalTrainer = false,
                HasNutritionPlan = true,
                HasGroupClasses = true,
                Features = "Gym Access,Group Classes,Nutrition Plan,Locker Room,Towel Service",
                IsActive = true
            },
            new()
            {
                Name = "Premium",
                Description = "For serious athletes. Includes personal trainer sessions and full nutrition coaching.",
                Type = MembershipType.Premium,
                Price = 99.99m,
                DurationInDays = 30,
                HasPersonalTrainer = true,
                HasNutritionPlan = true,
                HasGroupClasses = true,
                Features = "All Standard Features,2x Personal Trainer/Week,Full Nutrition Coaching,Priority Booking,Sauna",
                IsActive = true
            },
            new()
            {
                Name = "VIP Annual",
                Description = "The ultimate fitness experience. Unlimited everything for a full year.",
                Type = MembershipType.VIP,
                Price = 899.99m,
                DurationInDays = 365,
                HasPersonalTrainer = true,
                HasNutritionPlan = true,
                HasGroupClasses = true,
                Features = "All Premium Features,Unlimited PT Sessions,Annual Health Checkup,Guest Passes,Private Locker",
                IsActive = true
            }
        };

        context.MembershipPlans.AddRange(plans);
    }

    private static async Task SeedExercisesAsync(AppDbContext context)
    {
        if (context.Exercises.Any()) return;

        var exercises = new List<Exercise>
        {
            // Strength
            new() { Name = "Barbell Squat", Description = "Compound lower body exercise targeting quads, hamstrings, and glutes.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Quadriceps,Hamstrings,Glutes,Core", Equipment = "Barbell,Squat Rack", DefaultSets = 4, DefaultReps = 8, DefaultWeightKg = 60, RestSeconds = 120, CaloriesPerMinute = 8, IsActive = true },
            new() { Name = "Bench Press", Description = "Classic upper body push exercise for chest, shoulders and triceps.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Chest,Shoulders,Triceps", Equipment = "Barbell,Bench", DefaultSets = 4, DefaultReps = 8, DefaultWeightKg = 50, RestSeconds = 120, CaloriesPerMinute = 7, IsActive = true },
            new() { Name = "Deadlift", Description = "Full body compound movement, king of all exercises.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Advanced, MuscleGroups = "Back,Hamstrings,Glutes,Core,Traps", Equipment = "Barbell", DefaultSets = 4, DefaultReps = 5, DefaultWeightKg = 80, RestSeconds = 180, CaloriesPerMinute = 9, IsActive = true },
            new() { Name = "Pull-Up", Description = "Upper body pulling exercise for back and biceps.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Lats,Biceps,Rear Deltoids", Equipment = "Pull-up Bar", DefaultSets = 3, DefaultReps = 8, RestSeconds = 90, CaloriesPerMinute = 6, IsActive = true },
            new() { Name = "Overhead Press", Description = "Shoulder pressing movement for deltoids and triceps.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Shoulders,Triceps,Upper Chest", Equipment = "Barbell", DefaultSets = 4, DefaultReps = 8, DefaultWeightKg = 40, RestSeconds = 90, CaloriesPerMinute = 7, IsActive = true },
            new() { Name = "Dumbbell Lunges", Description = "Unilateral lower body exercise for balance and strength.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Quadriceps,Hamstrings,Glutes", Equipment = "Dumbbells", DefaultSets = 3, DefaultReps = 12, DefaultWeightKg = 15, RestSeconds = 60, CaloriesPerMinute = 6, IsActive = true },
            new() { Name = "Dumbbell Row", Description = "Unilateral back exercise for lat thickness.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Lats,Biceps,Rear Deltoids", Equipment = "Dumbbell,Bench", DefaultSets = 3, DefaultReps = 12, DefaultWeightKg = 20, RestSeconds = 60, CaloriesPerMinute = 5, IsActive = true },
            new() { Name = "Bicep Curl", Description = "Isolation exercise for bicep development.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Biceps,Forearms", Equipment = "Dumbbells", DefaultSets = 3, DefaultReps = 12, DefaultWeightKg = 10, RestSeconds = 60, CaloriesPerMinute = 4, IsActive = true },
            new() { Name = "Tricep Pushdown", Description = "Cable isolation exercise for tricep development.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Triceps", Equipment = "Cable Machine", DefaultSets = 3, DefaultReps = 15, DefaultWeightKg = 20, RestSeconds = 60, CaloriesPerMinute = 4, IsActive = true },
            new() { Name = "Leg Press", Description = "Machine compound movement for lower body strength.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Quadriceps,Hamstrings,Glutes", Equipment = "Leg Press Machine", DefaultSets = 4, DefaultReps = 12, DefaultWeightKg = 100, RestSeconds = 90, CaloriesPerMinute = 6, IsActive = true },

            // Cardio
            new() { Name = "Running - Treadmill", Description = "Steady-state cardio on treadmill.", Category = ExerciseCategory.Cardio, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Legs,Core,Full Body", Equipment = "Treadmill", DefaultDurationSeconds = 1800, RestSeconds = 0, CaloriesPerMinute = 10, IsActive = true },
            new() { Name = "Cycling - Stationary", Description = "Low-impact cardio on stationary bike.", Category = ExerciseCategory.Cardio, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Quadriceps,Hamstrings,Glutes,Calves", Equipment = "Stationary Bike", DefaultDurationSeconds = 1800, RestSeconds = 0, CaloriesPerMinute = 8, IsActive = true },
            new() { Name = "Jump Rope", Description = "High intensity cardio for coordination and endurance.", Category = ExerciseCategory.Cardio, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Calves,Shoulders,Core", Equipment = "Jump Rope", DefaultDurationSeconds = 600, RestSeconds = 30, CaloriesPerMinute = 12, IsActive = true },
            new() { Name = "Rowing Machine", Description = "Full body cardio using rowing ergometer.", Category = ExerciseCategory.Cardio, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Back,Arms,Legs,Core", Equipment = "Rowing Machine", DefaultDurationSeconds = 1200, RestSeconds = 0, CaloriesPerMinute = 11, IsActive = true },

            // HIIT
            new() { Name = "Burpee", Description = "Full body explosive movement combining squat, plank, and jump.", Category = ExerciseCategory.HIIT, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Full Body", Equipment = "None", DefaultSets = 5, DefaultReps = 10, RestSeconds = 30, CaloriesPerMinute = 14, IsActive = true },
            new() { Name = "Box Jump", Description = "Plyometric exercise for explosive leg power.", Category = ExerciseCategory.HIIT, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Quadriceps,Glutes,Calves", Equipment = "Plyo Box", DefaultSets = 4, DefaultReps = 8, RestSeconds = 45, CaloriesPerMinute = 12, IsActive = true },
            new() { Name = "Mountain Climbers", Description = "Dynamic plank variation for core and cardio.", Category = ExerciseCategory.HIIT, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Core,Shoulders,Hip Flexors", Equipment = "None", DefaultSets = 4, DefaultDurationSeconds = 30, RestSeconds = 30, CaloriesPerMinute = 11, IsActive = true },
            new() { Name = "Kettlebell Swing", Description = "Hip-hinge explosive movement for posterior chain.", Category = ExerciseCategory.HIIT, Difficulty = DifficultyLevel.Intermediate, MuscleGroups = "Glutes,Hamstrings,Back,Core", Equipment = "Kettlebell", DefaultSets = 4, DefaultReps = 15, DefaultWeightKg = 16, RestSeconds = 45, CaloriesPerMinute = 13, IsActive = true },

            // Flexibility / Yoga
            new() { Name = "Downward Dog", Description = "Yoga pose stretching hamstrings, calves and shoulders.", Category = ExerciseCategory.Yoga, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Hamstrings,Calves,Shoulders,Back", Equipment = "Yoga Mat", DefaultDurationSeconds = 30, RestSeconds = 10, CaloriesPerMinute = 3, IsActive = true },
            new() { Name = "Hip Flexor Stretch", Description = "Static stretch targeting hip flexors and quads.", Category = ExerciseCategory.Flexibility, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Hip Flexors,Quadriceps", Equipment = "None", DefaultDurationSeconds = 30, RestSeconds = 10, CaloriesPerMinute = 2, IsActive = true },
            new() { Name = "Foam Rolling - IT Band", Description = "Myofascial release for the IT band.", Category = ExerciseCategory.Flexibility, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "IT Band,Outer Thigh", Equipment = "Foam Roller", DefaultDurationSeconds = 60, RestSeconds = 0, CaloriesPerMinute = 2, IsActive = true },

            // Bodyweight
            new() { Name = "Push-Up", Description = "Classic bodyweight chest and tricep exercise.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Chest,Triceps,Shoulders", Equipment = "None", DefaultSets = 3, DefaultReps = 15, RestSeconds = 60, CaloriesPerMinute = 5, IsActive = true },
            new() { Name = "Plank", Description = "Core stability exercise.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Core,Shoulders,Glutes", Equipment = "None", DefaultSets = 3, DefaultDurationSeconds = 60, RestSeconds = 45, CaloriesPerMinute = 4, IsActive = true },
            new() { Name = "Bodyweight Squat", Description = "Basic squat pattern without weight.", Category = ExerciseCategory.Strength, Difficulty = DifficultyLevel.Beginner, MuscleGroups = "Quadriceps,Glutes,Hamstrings", Equipment = "None", DefaultSets = 3, DefaultReps = 20, RestSeconds = 45, CaloriesPerMinute = 5, IsActive = true },
        };

        context.Exercises.AddRange(exercises);
    }

    private static async Task SeedFoodItemsAsync(AppDbContext context)
    {
        if (context.FoodItems.Any()) return;

        var foods = new List<FoodItem>
        {
            // Protein sources
            new() { Name = "Chicken Breast (cooked)", CaloriesPer100g = 165, ProteinPer100g = 31, CarbsPer100g = 0, FatPer100g = 3.6, FiberPer100g = 0, Category = "Protein", IsVerified = true },
            new() { Name = "Salmon (cooked)", CaloriesPer100g = 208, ProteinPer100g = 20, CarbsPer100g = 0, FatPer100g = 13, FiberPer100g = 0, Category = "Protein", IsVerified = true },
            new() { Name = "Whole Egg", CaloriesPer100g = 155, ProteinPer100g = 13, CarbsPer100g = 1.1, FatPer100g = 11, FiberPer100g = 0, Category = "Protein", IsVerified = true },
            new() { Name = "Greek Yogurt (0% fat)", CaloriesPer100g = 59, ProteinPer100g = 10, CarbsPer100g = 3.6, FatPer100g = 0.4, FiberPer100g = 0, Category = "Dairy", IsVerified = true },
            new() { Name = "Cottage Cheese", CaloriesPer100g = 98, ProteinPer100g = 11, CarbsPer100g = 3.4, FatPer100g = 4.3, FiberPer100g = 0, Category = "Dairy", IsVerified = true },
            new() { Name = "Tuna (canned in water)", CaloriesPer100g = 116, ProteinPer100g = 26, CarbsPer100g = 0, FatPer100g = 1, FiberPer100g = 0, Category = "Protein", IsVerified = true },
            new() { Name = "Whey Protein Powder", CaloriesPer100g = 370, ProteinPer100g = 74, CarbsPer100g = 8, FatPer100g = 4, FiberPer100g = 0, Category = "Supplements", IsVerified = true },

            // Carbohydrates
            new() { Name = "Brown Rice (cooked)", CaloriesPer100g = 111, ProteinPer100g = 2.6, CarbsPer100g = 23, FatPer100g = 0.9, FiberPer100g = 1.8, Category = "Grains", IsVerified = true },
            new() { Name = "Oats (dry)", CaloriesPer100g = 389, ProteinPer100g = 17, CarbsPer100g = 66, FatPer100g = 7, FiberPer100g = 10.6, Category = "Grains", IsVerified = true },
            new() { Name = "Sweet Potato (cooked)", CaloriesPer100g = 90, ProteinPer100g = 2, CarbsPer100g = 21, FatPer100g = 0.1, FiberPer100g = 3.3, Category = "Vegetables", IsVerified = true },
            new() { Name = "Banana", CaloriesPer100g = 89, ProteinPer100g = 1.1, CarbsPer100g = 23, FatPer100g = 0.3, FiberPer100g = 2.6, Category = "Fruit", IsVerified = true },
            new() { Name = "Apple", CaloriesPer100g = 52, ProteinPer100g = 0.3, CarbsPer100g = 14, FatPer100g = 0.2, FiberPer100g = 2.4, Category = "Fruit", IsVerified = true },
            new() { Name = "Whole Wheat Bread", CaloriesPer100g = 247, ProteinPer100g = 13, CarbsPer100g = 41, FatPer100g = 4.2, FiberPer100g = 6, Category = "Grains", IsVerified = true },

            // Fats
            new() { Name = "Avocado", CaloriesPer100g = 160, ProteinPer100g = 2, CarbsPer100g = 9, FatPer100g = 15, FiberPer100g = 7, Category = "Healthy Fats", IsVerified = true },
            new() { Name = "Almonds", CaloriesPer100g = 579, ProteinPer100g = 21, CarbsPer100g = 22, FatPer100g = 50, FiberPer100g = 12.5, Category = "Nuts", IsVerified = true },
            new() { Name = "Olive Oil", CaloriesPer100g = 884, ProteinPer100g = 0, CarbsPer100g = 0, FatPer100g = 100, FiberPer100g = 0, Category = "Oils", IsVerified = true },
            new() { Name = "Peanut Butter", CaloriesPer100g = 588, ProteinPer100g = 25, CarbsPer100g = 20, FatPer100g = 50, FiberPer100g = 6, Category = "Nuts", IsVerified = true },

            // Vegetables
            new() { Name = "Broccoli (cooked)", CaloriesPer100g = 35, ProteinPer100g = 2.4, CarbsPer100g = 7, FatPer100g = 0.4, FiberPer100g = 2.6, Category = "Vegetables", IsVerified = true },
            new() { Name = "Spinach (raw)", CaloriesPer100g = 23, ProteinPer100g = 2.9, CarbsPer100g = 3.6, FatPer100g = 0.4, FiberPer100g = 2.2, Category = "Vegetables", IsVerified = true },
            new() { Name = "Mixed Salad Greens", CaloriesPer100g = 15, ProteinPer100g = 1.5, CarbsPer100g = 2.5, FatPer100g = 0.2, FiberPer100g = 1.5, Category = "Vegetables", IsVerified = true },
        };

        context.FoodItems.AddRange(foods);
    }
}
