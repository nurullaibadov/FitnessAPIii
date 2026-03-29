using AutoMapper;
using FitnessAPI.Application.DTOs.Membership;
using FitnessAPI.Application.Interfaces;
using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Enums;
using FitnessAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessAPI.Application.Services;

public class MembershipService : IMembershipService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IEmailService _emailService;

    public MembershipService(IUnitOfWork uow, IMapper mapper, IEmailService emailService)
    {
        _uow = uow;
        _mapper = mapper;
        _emailService = emailService;
    }

    public async Task<PagedResponse<MembershipPlanDto>> GetPlansAsync(int page, int pageSize)
    {
        var query = _uow.MembershipPlans.Query().Where(p => !p.IsDeleted && p.IsActive);
        var total = await query.CountAsync();
        var plans = await query.OrderBy(p => p.Price).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return PagedResponse<MembershipPlanDto>.Create(_mapper.Map<List<MembershipPlanDto>>(plans), page, pageSize, total);
    }

    public async Task<ApiResponse<MembershipPlanDto>> GetPlanByIdAsync(int id)
    {
        var plan = await _uow.MembershipPlans.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        if (plan == null) return ApiResponse<MembershipPlanDto>.FailResult("Plan not found.", 404);
        return ApiResponse<MembershipPlanDto>.SuccessResult(_mapper.Map<MembershipPlanDto>(plan));
    }

    public async Task<ApiResponse<MembershipPlanDto>> CreatePlanAsync(CreateMembershipPlanDto dto)
    {
        var plan = _mapper.Map<MembershipPlan>(dto);
        await _uow.MembershipPlans.AddAsync(plan);
        await _uow.SaveChangesAsync();
        return ApiResponse<MembershipPlanDto>.SuccessResult(_mapper.Map<MembershipPlanDto>(plan), "Plan created.", 201);
    }

    public async Task<ApiResponse<MembershipPlanDto>> UpdatePlanAsync(int id, CreateMembershipPlanDto dto)
    {
        var plan = await _uow.MembershipPlans.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        if (plan == null) return ApiResponse<MembershipPlanDto>.FailResult("Plan not found.", 404);
        _mapper.Map(dto, plan);
        plan.UpdatedAt = DateTime.UtcNow;
        _uow.MembershipPlans.Update(plan);
        await _uow.SaveChangesAsync();
        return ApiResponse<MembershipPlanDto>.SuccessResult(_mapper.Map<MembershipPlanDto>(plan));
    }

    public async Task<ApiResponse<string>> DeletePlanAsync(int id)
    {
        var plan = await _uow.MembershipPlans.FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        if (plan == null) return ApiResponse<string>.FailResult("Plan not found.", 404);
        plan.IsDeleted = true;
        plan.IsActive = false;
        plan.DeletedAt = DateTime.UtcNow;
        _uow.MembershipPlans.Update(plan);
        await _uow.SaveChangesAsync();
        return ApiResponse<string>.SuccessResult("Plan deleted.");
    }

    public async Task<ApiResponse<MembershipDto>> GetUserMembershipAsync(int userId)
    {
        var membership = await _uow.Memberships.Query()
            .Include(m => m.User)
            .Include(m => m.MembershipPlan)
            .Where(m => m.UserId == userId && !m.IsDeleted)
            .OrderByDescending(m => m.CreatedAt)
            .FirstOrDefaultAsync();

        if (membership == null) return ApiResponse<MembershipDto>.FailResult("No membership found.", 404);
        return ApiResponse<MembershipDto>.SuccessResult(_mapper.Map<MembershipDto>(membership));
    }

    public async Task<ApiResponse<MembershipDto>> AssignMembershipAsync(CreateMembershipDto dto)
    {
        var plan = await _uow.MembershipPlans.GetByIdAsync(dto.MembershipPlanId);
        if (plan == null) return ApiResponse<MembershipDto>.FailResult("Membership plan not found.", 404);

        var user = await _uow.Users.GetByIdAsync(dto.UserId);
        if (user == null) return ApiResponse<MembershipDto>.FailResult("User not found.", 404);

        // Expire existing active memberships
        var existing = await _uow.Memberships.FindAsync(m => m.UserId == dto.UserId && m.Status == MembershipStatus.Active);
        foreach (var m in existing)
        {
            m.Status = MembershipStatus.Expired;
            _uow.Memberships.Update(m);
        }

        var membership = new Membership
        {
            UserId = dto.UserId,
            MembershipPlanId = dto.MembershipPlanId,
            Status = MembershipStatus.Active,
            StartDate = dto.StartDate,
            EndDate = dto.StartDate.AddDays(plan.DurationInDays),
            AutoRenew = dto.AutoRenew,
            Notes = dto.Notes
        };

        await _uow.Memberships.AddAsync(membership);
        await _uow.SaveChangesAsync();

        try { await _emailService.SendMembershipConfirmationAsync(user.Email, user.FullName, plan.Name, membership.EndDate); }
        catch { /* log */ }

        var saved = await _uow.Memberships.Query()
            .Include(m => m.User).Include(m => m.MembershipPlan)
            .FirstOrDefaultAsync(m => m.Id == membership.Id);

        return ApiResponse<MembershipDto>.SuccessResult(_mapper.Map<MembershipDto>(saved), "Membership assigned.", 201);
    }

    public async Task<ApiResponse<string>> CancelMembershipAsync(int membershipId, int userId)
    {
        var membership = await _uow.Memberships.FirstOrDefaultAsync(m => m.Id == membershipId && m.UserId == userId);
        if (membership == null) return ApiResponse<string>.FailResult("Membership not found.", 404);
        membership.Status = MembershipStatus.Cancelled;
        membership.UpdatedAt = DateTime.UtcNow;
        _uow.Memberships.Update(membership);
        await _uow.SaveChangesAsync();
        return ApiResponse<string>.SuccessResult("Membership cancelled.");
    }

    public async Task<PagedResponse<PaymentDto>> GetPaymentsAsync(int page, int pageSize, int? userId = null)
    {
        var query = _uow.Payments.Query().Include(p => p.User).Where(p => !p.IsDeleted);
        if (userId.HasValue) query = query.Where(p => p.UserId == userId.Value);
        var total = await query.CountAsync();
        var payments = await query.OrderByDescending(p => p.PaymentDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return PagedResponse<PaymentDto>.Create(_mapper.Map<List<PaymentDto>>(payments), page, pageSize, total);
    }

    public async Task<ApiResponse<PaymentDto>> CreatePaymentAsync(CreatePaymentDto dto)
    {
        var payment = new Payment
        {
            UserId = dto.UserId,
            MembershipId = dto.MembershipId,
            Amount = dto.Amount,
            Method = dto.Method,
            Description = dto.Description,
            Status = PaymentStatus.Completed,
            PaymentDate = DateTime.UtcNow
        };
        await _uow.Payments.AddAsync(payment);
        await _uow.SaveChangesAsync();

        var saved = await _uow.Payments.Query().Include(p => p.User).FirstOrDefaultAsync(p => p.Id == payment.Id);
        return ApiResponse<PaymentDto>.SuccessResult(_mapper.Map<PaymentDto>(saved), "Payment recorded.", 201);
    }
}
