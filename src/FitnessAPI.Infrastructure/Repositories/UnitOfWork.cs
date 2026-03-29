using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Interfaces;
using FitnessAPI.Infrastructure.Data;
using FitnessAPI.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace FitnessAPI.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    private IGenericRepository<User>? _users;
    private IGenericRepository<UserProfile>? _userProfiles;
    private IGenericRepository<Membership>? _memberships;
    private IGenericRepository<MembershipPlan>? _membershipPlans;
    private IGenericRepository<Exercise>? _exercises;
    private IGenericRepository<Workout>? _workouts;
    private IGenericRepository<WorkoutExercise>? _workoutExercises;
    private IGenericRepository<WorkoutPlan>? _workoutPlans;
    private IGenericRepository<WorkoutPlanDay>? _workoutPlanDays;
    private IGenericRepository<WorkoutPlanExercise>? _workoutPlanExercises;
    private IGenericRepository<NutritionLog>? _nutritionLogs;
    private IGenericRepository<NutritionLogItem>? _nutritionLogItems;
    private IGenericRepository<FoodItem>? _foodItems;
    private IGenericRepository<Payment>? _payments;
    private IGenericRepository<Appointment>? _appointments;
    private IGenericRepository<BodyMeasurement>? _bodyMeasurements;
    private IGenericRepository<Achievement>? _achievements;
    private IGenericRepository<Announcement>? _announcements;

    public UnitOfWork(AppDbContext context) => _context = context;

    public IGenericRepository<User> Users => _users ??= new GenericRepository<User>(_context);
    public IGenericRepository<UserProfile> UserProfiles => _userProfiles ??= new GenericRepository<UserProfile>(_context);
    public IGenericRepository<Membership> Memberships => _memberships ??= new GenericRepository<Membership>(_context);
    public IGenericRepository<MembershipPlan> MembershipPlans => _membershipPlans ??= new GenericRepository<MembershipPlan>(_context);
    public IGenericRepository<Exercise> Exercises => _exercises ??= new GenericRepository<Exercise>(_context);
    public IGenericRepository<Workout> Workouts => _workouts ??= new GenericRepository<Workout>(_context);
    public IGenericRepository<WorkoutExercise> WorkoutExercises => _workoutExercises ??= new GenericRepository<WorkoutExercise>(_context);
    public IGenericRepository<WorkoutPlan> WorkoutPlans => _workoutPlans ??= new GenericRepository<WorkoutPlan>(_context);
    public IGenericRepository<WorkoutPlanDay> WorkoutPlanDays => _workoutPlanDays ??= new GenericRepository<WorkoutPlanDay>(_context);
    public IGenericRepository<WorkoutPlanExercise> WorkoutPlanExercises => _workoutPlanExercises ??= new GenericRepository<WorkoutPlanExercise>(_context);
    public IGenericRepository<NutritionLog> NutritionLogs => _nutritionLogs ??= new GenericRepository<NutritionLog>(_context);
    public IGenericRepository<NutritionLogItem> NutritionLogItems => _nutritionLogItems ??= new GenericRepository<NutritionLogItem>(_context);
    public IGenericRepository<FoodItem> FoodItems => _foodItems ??= new GenericRepository<FoodItem>(_context);
    public IGenericRepository<Payment> Payments => _payments ??= new GenericRepository<Payment>(_context);
    public IGenericRepository<Appointment> Appointments => _appointments ??= new GenericRepository<Appointment>(_context);
    public IGenericRepository<BodyMeasurement> BodyMeasurements => _bodyMeasurements ??= new GenericRepository<BodyMeasurement>(_context);
    public IGenericRepository<Achievement> Achievements => _achievements ??= new GenericRepository<Achievement>(_context);
    public IGenericRepository<Announcement> Announcements => _announcements ??= new GenericRepository<Announcement>(_context);

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
        => _transaction = await _context.Database.BeginTransactionAsync();

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
