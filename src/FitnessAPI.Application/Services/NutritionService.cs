using AutoMapper;
using FitnessAPI.Application.DTOs.Nutrition;
using FitnessAPI.Application.Interfaces;
using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessAPI.Application.Services;

public class NutritionService : INutritionService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public NutritionService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<PagedResponse<FoodItemDto>> GetFoodItemsAsync(int page, int pageSize, string? search = null)
    {
        var query = _uow.FoodItems.Query().Where(f => !f.IsDeleted);
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(f => f.Name.Contains(search) || (f.Brand != null && f.Brand.Contains(search)));
        var total = await query.CountAsync();
        var items = await query.OrderBy(f => f.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return PagedResponse<FoodItemDto>.Create(_mapper.Map<List<FoodItemDto>>(items), page, pageSize, total);
    }

    public async Task<ApiResponse<FoodItemDto>> GetFoodItemByIdAsync(int id)
    {
        var item = await _uow.FoodItems.FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted);
        if (item == null) return ApiResponse<FoodItemDto>.FailResult("Food item not found.", 404);
        return ApiResponse<FoodItemDto>.SuccessResult(_mapper.Map<FoodItemDto>(item));
    }

    public async Task<ApiResponse<FoodItemDto>> CreateFoodItemAsync(CreateFoodItemDto dto)
    {
        var item = _mapper.Map<FoodItem>(dto);
        await _uow.FoodItems.AddAsync(item);
        await _uow.SaveChangesAsync();
        return ApiResponse<FoodItemDto>.SuccessResult(_mapper.Map<FoodItemDto>(item), "Food item created.", 201);
    }

    public async Task<ApiResponse<NutritionLogDto>> GetLogByDateAsync(int userId, DateTime date)
    {
        var log = await _uow.NutritionLogs.Query()
            .Include(l => l.Items).ThenInclude(i => i.FoodItem)
            .FirstOrDefaultAsync(l => l.UserId == userId && l.LogDate.Date == date.Date && !l.IsDeleted);

        if (log == null) return ApiResponse<NutritionLogDto>.FailResult("No log found for this date.", 404);
        return ApiResponse<NutritionLogDto>.SuccessResult(_mapper.Map<NutritionLogDto>(log));
    }

    public async Task<ApiResponse<NutritionLogDto>> CreateOrUpdateLogAsync(int userId, CreateNutritionLogDto dto)
    {
        var existing = await _uow.NutritionLogs.Query()
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.UserId == userId && l.LogDate.Date == dto.LogDate.Date && !l.IsDeleted);

        NutritionLog log;
        if (existing != null)
        {
            existing.WaterIntakeLiters = dto.WaterIntakeLiters;
            existing.Notes = dto.Notes;
            existing.UpdatedAt = DateTime.UtcNow;
            // Remove old items
            _uow.NutritionLogItems.RemoveRange(existing.Items);
            log = existing;
            _uow.NutritionLogs.Update(log);
        }
        else
        {
            log = new NutritionLog
            {
                UserId = userId,
                LogDate = dto.LogDate.Date,
                WaterIntakeLiters = dto.WaterIntakeLiters,
                Notes = dto.Notes
            };
            await _uow.NutritionLogs.AddAsync(log);
        }

        await _uow.SaveChangesAsync();

        // Add new items
        foreach (var itemDto in dto.Items)
        {
            var foodItem = await _uow.FoodItems.GetByIdAsync(itemDto.FoodItemId);
            if (foodItem == null) continue;

            await _uow.NutritionLogItems.AddAsync(new NutritionLogItem
            {
                NutritionLogId = log.Id,
                FoodItemId = itemDto.FoodItemId,
                MealType = itemDto.MealType,
                ServingAmount = itemDto.ServingAmount,
                ServingUnit = itemDto.ServingUnit
            });
        }

        // Recalculate totals
        var allItems = await _uow.NutritionLogItems.Query()
            .Include(i => i.FoodItem)
            .Where(i => i.NutritionLogId == log.Id)
            .ToListAsync();

        log.TotalCalories = allItems.Sum(i => i.FoodItem.CaloriesPer100g * i.ServingAmount / 100);
        log.TotalProtein = allItems.Sum(i => i.FoodItem.ProteinPer100g * i.ServingAmount / 100);
        log.TotalCarbs = allItems.Sum(i => i.FoodItem.CarbsPer100g * i.ServingAmount / 100);
        log.TotalFat = allItems.Sum(i => i.FoodItem.FatPer100g * i.ServingAmount / 100);
        log.TotalFiber = allItems.Sum(i => (i.FoodItem.FiberPer100g ?? 0) * i.ServingAmount / 100);

        _uow.NutritionLogs.Update(log);
        await _uow.SaveChangesAsync();

        return await GetLogByDateAsync(userId, dto.LogDate);
    }

    public async Task<ApiResponse<NutritionSummaryDto>> GetDailySummaryAsync(int userId, DateTime date)
    {
        var log = await _uow.NutritionLogs.Query()
            .Include(l => l.Items).ThenInclude(i => i.FoodItem)
            .FirstOrDefaultAsync(l => l.UserId == userId && l.LogDate.Date == date.Date && !l.IsDeleted);

        if (log == null)
            return ApiResponse<NutritionSummaryDto>.SuccessResult(new NutritionSummaryDto());

        var mealBreakdown = log.Items
            .GroupBy(i => i.MealType)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(i => i.FoodItem.CaloriesPer100g * i.ServingAmount / 100)
            );

        return ApiResponse<NutritionSummaryDto>.SuccessResult(new NutritionSummaryDto
        {
            ConsumedCalories = log.TotalCalories ?? 0,
            ConsumedProtein = log.TotalProtein ?? 0,
            ConsumedCarbs = log.TotalCarbs ?? 0,
            ConsumedFat = log.TotalFat ?? 0,
            WaterIntakeLiters = log.WaterIntakeLiters,
            MealBreakdown = mealBreakdown
        });
    }

    public async Task<PagedResponse<NutritionLogDto>> GetLogsAsync(int userId, int page, int pageSize)
    {
        var query = _uow.NutritionLogs.Query()
            .Include(l => l.Items).ThenInclude(i => i.FoodItem)
            .Where(l => l.UserId == userId && !l.IsDeleted);
        var total = await query.CountAsync();
        var logs = await query.OrderByDescending(l => l.LogDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return PagedResponse<NutritionLogDto>.Create(_mapper.Map<List<NutritionLogDto>>(logs), page, pageSize, total);
    }
}
