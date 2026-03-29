using FitnessAPI.Application.DTOs.Admin;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// Admin panel - Dashboard, Announcements, Appointments, Body Measurements
/// </summary>
[Tags("Admin")]
[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminController : BaseController
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService) => _adminService = adminService;

    // ─── DASHBOARD ────────────────────────────────────────────────────────────

    /// <summary>Get admin dashboard statistics</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await _adminService.GetDashboardStatsAsync();
        return StatusCode(result.StatusCode, result);
    }

    // ─── ANNOUNCEMENTS ────────────────────────────────────────────────────────

    /// <summary>Get all announcements</summary>
    [HttpGet("announcements")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAnnouncements([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _adminService.GetAnnouncementsAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>Create announcement</summary>
    [HttpPost("announcements")]
    public async Task<IActionResult> CreateAnnouncement([FromBody] CreateAnnouncementDto dto)
    {
        var result = await _adminService.CreateAnnouncementAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update announcement</summary>
    [HttpPut("announcements/{id:int}")]
    public async Task<IActionResult> UpdateAnnouncement(int id, [FromBody] CreateAnnouncementDto dto)
    {
        var result = await _adminService.UpdateAnnouncementAsync(id, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Delete announcement</summary>
    [HttpDelete("announcements/{id:int}")]
    public async Task<IActionResult> DeleteAnnouncement(int id)
    {
        var result = await _adminService.DeleteAnnouncementAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    // ─── APPOINTMENTS ─────────────────────────────────────────────────────────

    /// <summary>Get all appointments</summary>
    [HttpGet("appointments")]
    public async Task<IActionResult> GetAllAppointments([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _adminService.GetAppointmentsAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>Update appointment status</summary>
    [HttpPatch("appointments/{id:int}/status")]
    public async Task<IActionResult> UpdateAppointmentStatus(int id, [FromQuery] string status)
    {
        var result = await _adminService.UpdateAppointmentStatusAsync(id, status);
        return StatusCode(result.StatusCode, result);
    }
}
