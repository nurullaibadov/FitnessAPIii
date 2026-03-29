using AutoMapper;
using FitnessAPI.Application.DTOs.Exercise;
using FitnessAPI.Application.Interfaces;
using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessAPI.Application.Services;

public class ExerciseService : IExerciseService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ExerciseService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ApiResponse<ExerciseDto>> GetByIdAsync(int id)
    {
        var exercise = await _uow.Exercises.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        if (exercise == null) return ApiResponse<ExerciseDto>.FailResult("Exercise not found.", 404);
        return ApiResponse<ExerciseDto>.SuccessResult(_mapper.Map<ExerciseDto>(exercise));
    }

    public async Task<PagedResponse<ExerciseDto>> GetAllAsync(ExerciseFilterDto filter)
    {
        var query = _uow.Exercises.Query().Where(e => !e.IsDeleted && e.IsActive);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(e => e.Name.Contains(filter.Search) || e.Description.Contains(filter.Search));

        if (filter.Category.HasValue)
            query = query.Where(e => e.Category == filter.Category.Value);

        if (filter.Difficulty.HasValue)
            query = query.Where(e => e.Difficulty == filter.Difficulty.Value);

        if (!string.IsNullOrWhiteSpace(filter.MuscleGroup))
            query = query.Where(e => e.MuscleGroups != null && e.MuscleGroups.Contains(filter.MuscleGroup));

        var total = await query.CountAsync();
        var exercises = await query
            .OrderBy(e => e.Name)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return PagedResponse<ExerciseDto>.Create(_mapper.Map<List<ExerciseDto>>(exercises), filter.PageNumber, filter.PageSize, total);
    }

    public async Task<ApiResponse<ExerciseDto>> CreateAsync(CreateExerciseDto dto)
    {
        var exists = await _uow.Exercises.AnyAsync(e => e.Name == dto.Name && !e.IsDeleted);
        if (exists) return ApiResponse<ExerciseDto>.FailResult("An exercise with this name already exists.");

        var exercise = _mapper.Map<Exercise>(dto);
        await _uow.Exercises.AddAsync(exercise);
        await _uow.SaveChangesAsync();

        return ApiResponse<ExerciseDto>.SuccessResult(_mapper.Map<ExerciseDto>(exercise), "Exercise created.", 201);
    }

    public async Task<ApiResponse<ExerciseDto>> UpdateAsync(int id, UpdateExerciseDto dto)
    {
        var exercise = await _uow.Exercises.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        if (exercise == null) return ApiResponse<ExerciseDto>.FailResult("Exercise not found.", 404);

        _mapper.Map(dto, exercise);
        exercise.UpdatedAt = DateTime.UtcNow;
        _uow.Exercises.Update(exercise);
        await _uow.SaveChangesAsync();

        return ApiResponse<ExerciseDto>.SuccessResult(_mapper.Map<ExerciseDto>(exercise));
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var exercise = await _uow.Exercises.FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
        if (exercise == null) return ApiResponse<string>.FailResult("Exercise not found.", 404);

        exercise.IsDeleted = true;
        exercise.DeletedAt = DateTime.UtcNow;
        _uow.Exercises.Update(exercise);
        await _uow.SaveChangesAsync();

        return ApiResponse<string>.SuccessResult("Exercise deleted.");
    }
}
