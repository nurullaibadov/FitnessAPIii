using FitnessAPI.Application.DTOs.Exercise;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// Exercise library management
/// </summary>
[Tags("Exercises")]
[Authorize]
public class ExercisesController : BaseController
{
    private readonly IExerciseService _exerciseService;

    public ExercisesController(IExerciseService exerciseService) => _exerciseService = exerciseService;

    /// <summary>Get all exercises with filtering and pagination</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ExerciseFilterDto filter)
    {
        var result = await _exerciseService.GetAllAsync(filter);
        return Ok(result);
    }

    /// <summary>Get exercise by ID</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _exerciseService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a new exercise (Admin/Trainer only)</summary>
    [HttpPost]
    [Authorize(Roles = "Admin,SuperAdmin,Trainer")]
    public async Task<IActionResult> Create([FromBody] CreateExerciseDto dto)
    {
        var result = await _exerciseService.CreateAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update an exercise (Admin/Trainer only)</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin,Trainer")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateExerciseDto dto)
    {
        var result = await _exerciseService.UpdateAsync(id, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Delete an exercise (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _exerciseService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}
