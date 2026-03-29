using FitnessAPI.Application.DTOs.User;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// User profile management
/// </summary>
[Tags("Users")]
[Authorize]
public class UsersController : BaseController
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService) => _userService = userService;

    /// <summary>Get current logged-in user's profile</summary>
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var result = await _userService.GetCurrentUserAsync(CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get user by ID (Admin only)</summary>
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _userService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get all users with pagination and filtering (Admin only)</summary>
    [HttpGet]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? role = null)
    {
        var result = await _userService.GetAllUsersAsync(page, pageSize, search, role);
        return Ok(result);
    }

    /// <summary>Update current user's basic info</summary>
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateUserDto dto)
    {
        var result = await _userService.UpdateAsync(CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update current user's fitness profile</summary>
    [HttpPut("me/profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var result = await _userService.UpdateProfileAsync(CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Admin update any user</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> AdminUpdate(int id, [FromBody] AdminUpdateUserDto dto)
    {
        var result = await _userService.AdminUpdateUserAsync(id, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Deactivate a user (Admin only)</summary>
    [HttpPost("{id:int}/deactivate")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result = await _userService.DeactivateUserAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Activate a user (Admin only)</summary>
    [HttpPost("{id:int}/activate")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Activate(int id)
    {
        var result = await _userService.ActivateUserAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Soft delete a user (Admin only)</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _userService.DeleteUserAsync(id);
        return StatusCode(result.StatusCode, result);
    }
}
