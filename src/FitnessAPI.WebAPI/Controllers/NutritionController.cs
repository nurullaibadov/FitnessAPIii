using FitnessAPI.Application.DTOs.Nutrition;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// Nutrition logging and food database
/// </summary>
[Tags("Nutrition")]
[Authorize]
public class NutritionController : BaseController
{
    private readonly INutritionService _nutritionService;

    public NutritionController(INutritionService nutritionService) => _nutritionService = nutritionService;

    // ─── FOOD ITEMS ───────────────────────────────────────────────────────────

    /// <summary>Search food items</summary>
    [HttpGet("foods")]
    public async Task<IActionResult> GetFoodItems(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null)
    {
        var result = await _nutritionService.GetFoodItemsAsync(page, pageSize, search);
        return Ok(result);
    }

    /// <summary>Get food item by ID</summary>
    [HttpGet("foods/{id:int}")]
    public async Task<IActionResult> GetFoodItem(int id)
    {
        var result = await _nutritionService.GetFoodItemByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a food item</summary>
    [HttpPost("foods")]
    public async Task<IActionResult> CreateFoodItem([FromBody] CreateFoodItemDto dto)
    {
        var result = await _nutritionService.CreateFoodItemAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    // ─── NUTRITION LOGS ───────────────────────────────────────────────────────

    /// <summary>Get all nutrition logs for current user</summary>
    [HttpGet("logs")]
    public async Task<IActionResult> GetLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _nutritionService.GetLogsAsync(CurrentUserId, page, pageSize);
        return Ok(result);
    }

    /// <summary>Get nutrition log for a specific date</summary>
    [HttpGet("logs/{date}")]
    public async Task<IActionResult> GetLogByDate(DateTime date)
    {
        var result = await _nutritionService.GetLogByDateAsync(CurrentUserId, date);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get today's nutrition log</summary>
    [HttpGet("logs/today")]
    public async Task<IActionResult> GetTodayLog()
    {
        var result = await _nutritionService.GetLogByDateAsync(CurrentUserId, DateTime.UtcNow);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create or update a daily nutrition log</summary>
    [HttpPost("logs")]
    public async Task<IActionResult> CreateOrUpdateLog([FromBody] CreateNutritionLogDto dto)
    {
        var result = await _nutritionService.CreateOrUpdateLogAsync(CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get daily nutrition summary</summary>
    [HttpGet("summary/{date}")]
    public async Task<IActionResult> GetDailySummary(DateTime date)
    {
        var result = await _nutritionService.GetDailySummaryAsync(CurrentUserId, date);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get today's nutrition summary</summary>
    [HttpGet("summary/today")]
    public async Task<IActionResult> GetTodaySummary()
    {
        var result = await _nutritionService.GetDailySummaryAsync(CurrentUserId, DateTime.UtcNow);
        return StatusCode(result.StatusCode, result);
    }
}
