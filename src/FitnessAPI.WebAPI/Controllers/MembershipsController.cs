using FitnessAPI.Application.DTOs.Membership;
using FitnessAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAPI.WebAPI.Controllers;

/// <summary>
/// Membership plans, user memberships, and payments
/// </summary>
[Tags("Memberships")]
[Authorize]
public class MembershipsController : BaseController
{
    private readonly IMembershipService _membershipService;

    public MembershipsController(IMembershipService membershipService) => _membershipService = membershipService;

    // ─── PLANS ────────────────────────────────────────────────────────────────

    /// <summary>Get all active membership plans</summary>
    [HttpGet("plans")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPlans([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _membershipService.GetPlansAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>Get membership plan by ID</summary>
    [HttpGet("plans/{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPlanById(int id)
    {
        var result = await _membershipService.GetPlanByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Create a membership plan (Admin only)</summary>
    [HttpPost("plans")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> CreatePlan([FromBody] CreateMembershipPlanDto dto)
    {
        var result = await _membershipService.CreatePlanAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Update a membership plan (Admin only)</summary>
    [HttpPut("plans/{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> UpdatePlan(int id, [FromBody] CreateMembershipPlanDto dto)
    {
        var result = await _membershipService.UpdatePlanAsync(id, dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Delete a membership plan (Admin only)</summary>
    [HttpDelete("plans/{id:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> DeletePlan(int id)
    {
        var result = await _membershipService.DeletePlanAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    // ─── USER MEMBERSHIPS ─────────────────────────────────────────────────────

    /// <summary>Get current user's active membership</summary>
    [HttpGet("my")]
    public async Task<IActionResult> GetMyMembership()
    {
        var result = await _membershipService.GetUserMembershipAsync(CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Get membership for specific user (Admin only)</summary>
    [HttpGet("user/{userId:int}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> GetUserMembership(int userId)
    {
        var result = await _membershipService.GetUserMembershipAsync(userId);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Assign membership to user (Admin only)</summary>
    [HttpPost("assign")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> AssignMembership([FromBody] CreateMembershipDto dto)
    {
        var result = await _membershipService.AssignMembershipAsync(dto);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>Cancel user's membership</summary>
    [HttpPost("{membershipId:int}/cancel")]
    public async Task<IActionResult> CancelMembership(int membershipId)
    {
        var result = await _membershipService.CancelMembershipAsync(membershipId, CurrentUserId);
        return StatusCode(result.StatusCode, result);
    }

    // ─── PAYMENTS ─────────────────────────────────────────────────────────────

    /// <summary>Get all payments (Admin only)</summary>
    [HttpGet("payments")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> GetAllPayments([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _membershipService.GetPaymentsAsync(page, pageSize);
        return Ok(result);
    }

    /// <summary>Get current user's payments</summary>
    [HttpGet("payments/my")]
    public async Task<IActionResult> GetMyPayments([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _membershipService.GetPaymentsAsync(page, pageSize, CurrentUserId);
        return Ok(result);
    }

    /// <summary>Record a payment (Admin only)</summary>
    [HttpPost("payments")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentDto dto)
    {
        var result = await _membershipService.CreatePaymentAsync(dto);
        return StatusCode(result.StatusCode, result);
    }
}
