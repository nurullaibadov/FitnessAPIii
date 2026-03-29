using AutoMapper;
using FitnessAPI.Application.DTOs.User;
using FitnessAPI.Application.Interfaces;
using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FitnessAPI.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<ApiResponse<UserDto>> GetByIdAsync(int id)
    {
        var user = await _uow.Users.Query()
            .Include(u => u.Profile)
            .Include(u => u.Memberships).ThenInclude(m => m.MembershipPlan)
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);

        if (user == null) return ApiResponse<UserDto>.FailResult("User not found.", 404);

        var dto = _mapper.Map<UserDto>(user);
        dto.Profile = _mapper.Map<UserProfileDto>(user.Profile);
        return ApiResponse<UserDto>.SuccessResult(dto);
    }

    public async Task<ApiResponse<UserDto>> GetCurrentUserAsync(int userId) => await GetByIdAsync(userId);

    public async Task<ApiResponse<UserDto>> UpdateAsync(int userId, UpdateUserDto dto)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<UserDto>.FailResult("User not found.", 404);

        _mapper.Map(dto, user);
        user.UpdatedAt = DateTime.UtcNow;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(userId);
    }

    public async Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto)
    {
        var profile = await _uow.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
        if (profile == null)
        {
            profile = new UserProfile { UserId = userId };
            _mapper.Map(dto, profile);
            await _uow.UserProfiles.AddAsync(profile);
        }
        else
        {
            _mapper.Map(dto, profile);
            profile.UpdatedAt = DateTime.UtcNow;
            _uow.UserProfiles.Update(profile);
        }

        await _uow.SaveChangesAsync();
        return await GetByIdAsync(userId);
    }

    public async Task<PagedResponse<UserListDto>> GetAllUsersAsync(int page, int pageSize, string? search = null, string? role = null)
    {
        var query = _uow.Users.Query()
            .Include(u => u.Memberships)
            .Where(u => !u.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u => u.FirstName.Contains(search) || u.LastName.Contains(search) || u.Email.Contains(search));

        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<Domain.Enums.UserRole>(role, true, out var roleEnum))
            query = query.Where(u => u.Role == roleEnum);

        var total = await query.CountAsync();
        var users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PagedResponse<UserListDto>.Create(_mapper.Map<List<UserListDto>>(users), page, pageSize, total);
    }

    public async Task<ApiResponse<UserDto>> AdminUpdateUserAsync(int userId, AdminUpdateUserDto dto)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<UserDto>.FailResult("User not found.", 404);

        var emailTaken = await _uow.Users.AnyAsync(u => u.Email == dto.Email.ToLower() && u.Id != userId);
        if (emailTaken) return ApiResponse<UserDto>.FailResult("Email already in use.");

        _mapper.Map(dto, user);
        user.Email = dto.Email.ToLower();
        user.UpdatedAt = DateTime.UtcNow;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return await GetByIdAsync(userId);
    }

    public async Task<ApiResponse<string>> DeactivateUserAsync(int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<string>.FailResult("User not found.", 404);
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();
        return ApiResponse<string>.SuccessResult("User deactivated.");
    }

    public async Task<ApiResponse<string>> ActivateUserAsync(int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<string>.FailResult("User not found.", 404);
        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();
        return ApiResponse<string>.SuccessResult("User activated.");
    }

    public async Task<ApiResponse<string>> DeleteUserAsync(int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<string>.FailResult("User not found.", 404);
        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.IsActive = false;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();
        return ApiResponse<string>.SuccessResult("User deleted.");
    }
}
