using AutoMapper;
using FitnessAPI.Application.DTOs.Workout;
using FitnessAPI.Application.Interfaces;
using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Enums;
using FitnessAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessAPI.Application.Services;

public class WorkoutService : IWorkoutService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public WorkoutService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ApiResponse<WorkoutDto>> GetByIdAsync(int id, int userId)
    {
        var workout = await _uow.Workouts.Query()
            .Include(w => w.User)
            .Include(w => w.WorkoutExercises).ThenInclude(we => we.Exercise)
            .FirstOrDefaultAsync(w => w.Id == id && !w.IsDeleted);

        if (workout == null) return ApiResponse<WorkoutDto>.FailResult("Workout not found.", 404);
        return ApiResponse<WorkoutDto>.SuccessResult(_mapper.Map<WorkoutDto>(workout));
    }

    public async Task<PagedResponse<WorkoutDto>> GetUserWorkoutsAsync(int userId, int page, int pageSize)
    {
        var query = _uow.Workouts.Query()
            .Include(w => w.User)
            .Include(w => w.WorkoutExercises).ThenInclude(we => we.Exercise)
            .Where(w => w.UserId == userId && !w.IsDeleted);

        var total = await query.CountAsync();
        var workouts = await query
            .OrderByDescending(w => w.ScheduledDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PagedResponse<WorkoutDto>.Create(_mapper.Map<List<WorkoutDto>>(workouts), page, pageSize, total);
    }

    public async Task<ApiResponse<WorkoutDto>> CreateAsync(int userId, CreateWorkoutDto dto)
    {
        var workout = _mapper.Map<Workout>(dto);
        workout.UserId = userId;
        workout.Status = WorkoutStatus.Planned;

        await _uow.Workouts.AddAsync(workout);
        await _uow.SaveChangesAsync();

        foreach (var exDto in dto.Exercises)
        {
            var we = _mapper.Map<WorkoutExercise>(exDto);
            we.WorkoutId = workout.Id;
            await _uow.WorkoutExercises.AddAsync(we);
        }
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(workout.Id, userId);
    }

    public async Task<ApiResponse<WorkoutDto>> UpdateAsync(int workoutId, int userId, UpdateWorkoutDto dto)
    {
        var workout = await _uow.Workouts.FirstOrDefaultAsync(w => w.Id == workoutId && w.UserId == userId && !w.IsDeleted);
        if (workout == null) return ApiResponse<WorkoutDto>.FailResult("Workout not found.", 404);

        _mapper.Map(dto, workout);
        workout.UpdatedAt = DateTime.UtcNow;
        _uow.Workouts.Update(workout);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(workoutId, userId);
    }

    public async Task<ApiResponse<string>> DeleteAsync(int workoutId, int userId)
    {
        var workout = await _uow.Workouts.FirstOrDefaultAsync(w => w.Id == workoutId && w.UserId == userId && !w.IsDeleted);
        if (workout == null) return ApiResponse<string>.FailResult("Workout not found.", 404);

        workout.IsDeleted = true;
        workout.DeletedAt = DateTime.UtcNow;
        _uow.Workouts.Update(workout);
        await _uow.SaveChangesAsync();

        return ApiResponse<string>.SuccessResult("Workout deleted.");
    }

    public async Task<ApiResponse<WorkoutDto>> StartWorkoutAsync(int workoutId, int userId)
    {
        var workout = await _uow.Workouts.FirstOrDefaultAsync(w => w.Id == workoutId && w.UserId == userId && !w.IsDeleted);
        if (workout == null) return ApiResponse<WorkoutDto>.FailResult("Workout not found.", 404);
        if (workout.Status != WorkoutStatus.Planned) return ApiResponse<WorkoutDto>.FailResult("Workout cannot be started.");

        workout.Status = WorkoutStatus.InProgress;
        workout.StartedAt = DateTime.UtcNow;
        workout.UpdatedAt = DateTime.UtcNow;
        _uow.Workouts.Update(workout);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(workoutId, userId);
    }

    public async Task<ApiResponse<WorkoutDto>> CompleteWorkoutAsync(int workoutId, int userId, CompleteWorkoutDto dto)
    {
        var workout = await _uow.Workouts.Query()
            .Include(w => w.WorkoutExercises)
            .FirstOrDefaultAsync(w => w.Id == workoutId && w.UserId == userId && !w.IsDeleted);

        if (workout == null) return ApiResponse<WorkoutDto>.FailResult("Workout not found.", 404);

        workout.Status = WorkoutStatus.Completed;
        workout.CompletedAt = DateTime.UtcNow;
        workout.DurationMinutes = dto.DurationMinutes;
        workout.CaloriesBurned = dto.CaloriesBurned;
        workout.Rating = dto.Rating;
        workout.Feedback = dto.Feedback;
        workout.UpdatedAt = DateTime.UtcNow;

        foreach (var completed in dto.CompletedExercises)
        {
            var we = workout.WorkoutExercises.FirstOrDefault(e => e.Id == completed.WorkoutExerciseId);
            if (we != null)
            {
                we.IsCompleted = completed.IsCompleted;
                we.ActualSets = completed.ActualSets;
                we.ActualReps = completed.ActualReps;
                we.ActualWeightKg = completed.ActualWeightKg;
                _uow.WorkoutExercises.Update(we);
            }
        }

        _uow.Workouts.Update(workout);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(workoutId, userId);
    }

    public async Task<ApiResponse<WorkoutSummaryDto>> GetWorkoutSummaryAsync(int userId)
    {
        var workouts = await _uow.Workouts.Query()
            .Where(w => w.UserId == userId && !w.IsDeleted)
            .ToListAsync();

        var completed = workouts.Where(w => w.Status == WorkoutStatus.Completed).ToList();

        var summary = new WorkoutSummaryDto
        {
            TotalWorkouts = workouts.Count,
            CompletedWorkouts = completed.Count,
            TotalDurationMinutes = completed.Sum(w => w.DurationMinutes ?? 0),
            TotalCaloriesBurned = completed.Sum(w => w.CaloriesBurned ?? 0),
            AverageRating = completed.Where(w => w.Rating.HasValue).Any()
                ? completed.Where(w => w.Rating.HasValue).Average(w => w.Rating!.Value)
                : 0
        };

        // Calculate streak
        var completedDates = completed
            .Where(w => w.CompletedAt.HasValue)
            .Select(w => w.CompletedAt!.Value.Date)
            .Distinct()
            .OrderByDescending(d => d)
            .ToList();

        int currentStreak = 0, longestStreak = 0, tempStreak = 0;
        DateTime? prev = null;
        bool streakBroken = false;

        for (int i = 0; i < completedDates.Count; i++)
        {
            if (i == 0)
            {
                tempStreak = 1;
                if (!streakBroken && completedDates[0] >= DateTime.Today.AddDays(-1))
                    currentStreak = 1;
            }
            else
            {
                if ((completedDates[i - 1] - completedDates[i]).Days == 1)
                {
                    tempStreak++;
                    if (!streakBroken) currentStreak = tempStreak;
                }
                else
                {
                    streakBroken = true;
                    longestStreak = Math.Max(longestStreak, tempStreak);
                    tempStreak = 1;
                }
            }
        }
        longestStreak = Math.Max(longestStreak, tempStreak);

        summary.CurrentStreak = currentStreak;
        summary.LongestStreak = longestStreak;

        return ApiResponse<WorkoutSummaryDto>.SuccessResult(summary);
    }
}
