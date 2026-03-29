using FitnessAPI.Application.DTOs.Admin;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// Trainer appointments
/// </summary>
[Tags("Appointments")]
[Authorize]
public class AppointmentsController : BaseController
{
    private readonly IAdminService _adminService;

    public AppointmentsController(IAdminService adminService) => _adminService = adminService;

    /// <summary>Get my appointments (member or trainer)</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyAppointments([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _adminService.GetAppointmentsAsync(page, pageSize, CurrentUserId);
        return Ok(result);
    }

    /// <summary>Book an appointment with a trainer</summary>
    [HttpPost]
    public async Task<IActionResult> BookAppointment([FromBody] CreateAppointmentDto dto)
    {
        var result = await _adminService.CreateAppointmentAsync(CurrentUserId, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update appointment status (trainer can confirm/cancel)</summary>
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
    {
        var result = await _adminService.UpdateAppointmentStatusAsync(id, status);
        return StatusCode(result.StatusCode, result);
    }
}
