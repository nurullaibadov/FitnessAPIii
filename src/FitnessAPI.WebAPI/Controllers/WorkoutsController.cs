using FitnessAPI.Application.DTOs.Workout;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// Workout session management
/// </summary>
[Tags("Workouts")]
[Authorize]
public class WorkoutsController : BaseController
{
    private readonly IWorkoutService _workoutService;

    public WorkoutsController(IWorkoutService workoutService) => _workoutService = workoutService;

    /// <summary>Get all workouts for current user</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyWorkouts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var result = await _workoutService.GetUserWorkoutsAsync(CurrentUserId, page, pageSize);
        return Ok(result);
    }

    /// <summary>Get workout by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _workoutService.GetByIdAsync(id, CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get workout summary/statistics for current user</summary>
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _workoutService.GetWorkoutSummaryAsync(CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a new workout</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkoutDto dto)
    {
        var result = await _workoutService.CreateAsync(CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update workout details</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkoutDto dto)
    {
        var result = await _workoutService.UpdateAsync(id, CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Start a planned workout</summary>
    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> Start(int id)
    {
        var result = await _workoutService.StartWorkoutAsync(id, CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Complete a workout with results</summary>
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, [FromBody] CompleteWorkoutDto dto)
    {
        var result = await _workoutService.CompleteWorkoutAsync(id, CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Delete a workout</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _workoutService.DeleteAsync(id, CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }
}
