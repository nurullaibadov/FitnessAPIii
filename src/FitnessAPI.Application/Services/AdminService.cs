using AutoMapper;
using FitnessAPI.Application.DTOs.Admin;
using FitnessAPI.Application.Interfaces;
using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Enums;
using FitnessAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessAPI.Application.Services;

public class AdminService : IAdminService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AdminService(IUnitOfWork uow, IMapper mapper) { _uow = uow; _mapper = mapper; }

    public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);

        var totalUsers = await _uow.Users.CountAsync(u => !u.IsDeleted);
        var activeMembers = await _uow.Users.CountAsync(u => !u.IsDeleted && u.Role == UserRole.Member && u.IsActive);
        var totalTrainers = await _uow.Users.CountAsync(u => !u.IsDeleted && u.Role == UserRole.Trainer);
        var activeMemberships = await _uow.Memberships.CountAsync(m => !m.IsDeleted && m.Status == MembershipStatus.Active && m.EndDate > now);
        var newUsersThisMonth = await _uow.Users.CountAsync(u => !u.IsDeleted && u.CreatedAt >= startOfMonth);
        var totalExercises = await _uow.Exercises.CountAsync(e => !e.IsDeleted && e.IsActive);
        var pendingAppointments = await _uow.Appointments.CountAsync(a => !a.IsDeleted && a.Status == "Scheduled");

        var allPayments = await _uow.Payments.Query().Where(p => !p.IsDeleted && p.Status == PaymentStatus.Completed).ToListAsync();
        var totalRevenue = allPayments.Sum(p => p.Amount);
        var monthlyRevenue = allPayments.Where(p => p.PaymentDate >= startOfMonth).Sum(p => p.Amount);

        var totalWorkoutsToday = await _uow.Workouts.CountAsync(w => !w.IsDeleted && w.ScheduledDate.Date == now.Date);

        // Revenue by month (last 6 months)
        var revenueByMonth = allPayments
            .Where(p => p.PaymentDate >= now.AddMonths(-6))
            .GroupBy(p => new { p.PaymentDate.Year, p.PaymentDate.Month })
            .Select(g => new RevenueByMonthDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM"),
                Revenue = g.Sum(p => p.Amount)
            })
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .ToList();

        // Membership distribution
        var memberships = await _uow.Memberships.Query()
            .Include(m => m.MembershipPlan)
            .Where(m => !m.IsDeleted && m.Status == MembershipStatus.Active)
            .ToListAsync();

        var totalActive = memberships.Count;
        var distribution = memberships
            .GroupBy(m => m.MembershipPlan?.Name ?? "Unknown")
            .Select(g => new MembershipDistributionDto
            {
                PlanName = g.Key,
                Count = g.Count(),
                Percentage = totalActive > 0 ? Math.Round((double)g.Count() / totalActive * 100, 2) : 0
            }).ToList();

        return ApiResponse<DashboardStatsDto>.SuccessResult(new DashboardStatsDto
        {
            TotalUsers = totalUsers,
            ActiveMembers = activeMembers,
            TotalTrainers = totalTrainers,
            ActiveMemberships = activeMemberships,
            TotalRevenue = totalRevenue,
            MonthlyRevenue = monthlyRevenue,
            TotalWorkoutsToday = totalWorkoutsToday,
            NewUsersThisMonth = newUsersThisMonth,
            TotalExercises = totalExercises,
            PendingAppointments = pendingAppointments,
            RevenueByMonth = revenueByMonth,
            MembershipDistribution = distribution
        });
    }

    public async Task<PagedResponse<AnnouncementDto>> GetAnnouncementsAsync(int page, int pageSize)
    {
        var query = _uow.Announcements.Query().Where(a => !a.IsDeleted);
        var total = await query.CountAsync();
        var announcements = await query.OrderByDescending(a => a.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return PagedResponse<AnnouncementDto>.Create(_mapper.Map<List<AnnouncementDto>>(announcements), page, pageSize, total);
    }

    public async Task<ApiResponse<AnnouncementDto>> CreateAnnouncementAsync(CreateAnnouncementDto dto)
    {
        var announcement = _mapper.Map<Announcement>(dto);
        announcement.IsActive = true;
        await _uow.Announcements.AddAsync(announcement);
        await _uow.SaveChangesAsync();
        return ApiResponse<AnnouncementDto>.SuccessResult(_mapper.Map<AnnouncementDto>(announcement), "Announcement created.", 201);
    }

    public async Task<ApiResponse<AnnouncementDto>> UpdateAnnouncementAsync(int id, CreateAnnouncementDto dto)
    {
        var announcement = await _uow.Announcements.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        if (announcement == null) return ApiResponse<AnnouncementDto>.FailResult("Announcement not found.", 404);
        _mapper.Map(dto, announcement);
        announcement.UpdatedAt = DateTime.UtcNow;
        _uow.Announcements.Update(announcement);
        await _uow.SaveChangesAsync();
        return ApiResponse<AnnouncementDto>.SuccessResult(_mapper.Map<AnnouncementDto>(announcement));
    }

    public async Task<ApiResponse<string>> DeleteAnnouncementAsync(int id)
    {
        var announcement = await _uow.Announcements.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        if (announcement == null) return ApiResponse<string>.FailResult("Announcement not found.", 404);
        announcement.IsDeleted = true;
        announcement.DeletedAt = DateTime.UtcNow;
        _uow.Announcements.Update(announcement);
        await _uow.SaveChangesAsync();
        return ApiResponse<string>.SuccessResult("Announcement deleted.");
    }

    public async Task<PagedResponse<AppointmentDto>> GetAppointmentsAsync(int page, int pageSize, int? userId = null)
    {
        var query = _uow.Appointments.Query()
            .Include(a => a.Member).Include(a => a.Trainer)
            .Where(a => !a.IsDeleted);
        if (userId.HasValue) query = query.Where(a => a.MemberId == userId.Value || a.TrainerId == userId.Value);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(a => a.AppointmentDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return PagedResponse<AppointmentDto>.Create(_mapper.Map<List<AppointmentDto>>(items), page, pageSize, total);
    }

    public async Task<ApiResponse<AppointmentDto>> CreateAppointmentAsync(int memberId, CreateAppointmentDto dto)
    {
        var trainer = await _uow.Users.FirstOrDefaultAsync(u => u.Id == dto.TrainerId && u.Role == UserRole.Trainer);
        if (trainer == null) return ApiResponse<AppointmentDto>.FailResult("Trainer not found.", 404);

        var appointment = new Appointment
        {
            MemberId = memberId,
            TrainerId = dto.TrainerId,
            AppointmentDate = dto.AppointmentDate,
            DurationMinutes = dto.DurationMinutes,
            Notes = dto.Notes,
            Location = dto.Location,
            IsOnline = dto.IsOnline,
            MeetingLink = dto.MeetingLink,
            Status = "Scheduled"
        };

        await _uow.Appointments.AddAsync(appointment);
        await _uow.SaveChangesAsync();

        var saved = await _uow.Appointments.Query()
            .Include(a => a.Member).Include(a => a.Trainer)
            .FirstOrDefaultAsync(a => a.Id == appointment.Id);

        return ApiResponse<AppointmentDto>.SuccessResult(_mapper.Map<AppointmentDto>(saved), "Appointment created.", 201);
    }

    public async Task<ApiResponse<string>> UpdateAppointmentStatusAsync(int id, string status)
    {
        var appointment = await _uow.Appointments.FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        if (appointment == null) return ApiResponse<string>.FailResult("Appointment not found.", 404);
        appointment.Status = status;
        appointment.UpdatedAt = DateTime.UtcNow;
        _uow.Appointments.Update(appointment);
        await _uow.SaveChangesAsync();
        return ApiResponse<string>.SuccessResult("Appointment status updated.");
    }

    public async Task<ApiResponse<BodyMeasurementDto>> AddBodyMeasurementAsync(int userId, CreateBodyMeasurementDto dto)
    {
        var measurement = _mapper.Map<BodyMeasurement>(dto);
        measurement.UserId = userId;

        if (dto.WeightKg.HasValue && dto.HeightCm.HasValue)
            measurement.BMI = Math.Round(dto.WeightKg.Value / Math.Pow(dto.HeightCm.Value / 100, 2), 2);

        await _uow.BodyMeasurements.AddAsync(measurement);
        await _uow.SaveChangesAsync();
        return ApiResponse<BodyMeasurementDto>.SuccessResult(_mapper.Map<BodyMeasurementDto>(measurement), "Measurement recorded.", 201);
    }

    public async Task<PagedResponse<BodyMeasurementDto>> GetBodyMeasurementsAsync(int userId, int page, int pageSize)
    {
        var query = _uow.BodyMeasurements.Query().Where(b => b.UserId == userId && !b.IsDeleted);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(b => b.MeasurementDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return PagedResponse<BodyMeasurementDto>.Create(_mapper.Map<List<BodyMeasurementDto>>(items), page, pageSize, total);
    }
}
