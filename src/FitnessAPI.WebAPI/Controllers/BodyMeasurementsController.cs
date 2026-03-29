using FitnessAPI.Application.DTOs.Admin;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// Body measurements and progress tracking
/// </summary>
[Tags("Body Measurements")]
[Authorize]
public class BodyMeasurementsController : BaseController
{
    private readonly IAdminService _adminService;

    public BodyMeasurementsController(IAdminService adminService) => _adminService = adminService;

    /// <summary>Get all body measurements for current user</summary>
    [HttpGet]
    public async Task<IActionResult> GetMy([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _adminService.GetBodyMeasurementsAsync(CurrentUserId, page, pageSize);
        return Ok(result);
    }

    /// <summary>Get body measurements for a specific user (Admin/Trainer only)</summary>
    [HttpGet("user/{userId:int}")]
    [Authorize(Roles = "Admin,SuperAdmin,Trainer")]
    public async Task<IActionResult> GetForUser(int userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _adminService.GetBodyMeasurementsAsync(userId, page, pageSize);
        return Ok(result);
    }

    /// <summary>Log a new body measurement</summary>
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateBodyMeasurementDto dto)
    {
        var result = await _adminService.AddBodyMeasurementAsync(CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Admin adds measurement for specific user</summary>
    [HttpPost("user/{userId:int}")]
    [Authorize(Roles = "Admin,SuperAdmin,Trainer")]
    public async Task<IActionResult> AddForUser(int userId, [FromBody] CreateBodyMeasurementDto dto)
    {
        var result = await _adminService.AddBodyMeasurementAsync(userId, dto);
        return StatusCode(result.StatusCode, result);
    }
}
