using FitnessAPI.Domain.Entities;

namespace FitnessAPI.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<User> Users { get; }
    IGenericRepository<UserProfile> UserProfiles { get; }
    IGenericRepository<Membership> Memberships { get; }
    IGenericRepository<MembershipPlan> MembershipPlans { get; }
    IGenericRepository<Exercise> Exercises { get; }
    IGenericRepository<Workout> Workouts { get; }
    IGenericRepository<WorkoutExercise> WorkoutExercises { get; }
    IGenericRepository<WorkoutPlan> WorkoutPlans { get; }
    IGenericRepository<WorkoutPlanDay> WorkoutPlanDays { get; }
    IGenericRepository<WorkoutPlanExercise> WorkoutPlanExercises { get; }
    IGenericRepository<NutritionLog> NutritionLogs { get; }
    IGenericRepository<NutritionLogItem> NutritionLogItems { get; }
    IGenericRepository<FoodItem> FoodItems { get; }
    IGenericRepository<Payment> Payments { get; }
    IGenericRepository<Appointment> Appointments { get; }
    IGenericRepository<BodyMeasurement> BodyMeasurements { get; }
    IGenericRepository<Achievement> Achievements { get; }
    IGenericRepository<Announcement> Announcements { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
