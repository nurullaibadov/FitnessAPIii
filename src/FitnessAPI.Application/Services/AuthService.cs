using FitnessAPI.Application.DTOs.Auth;
using FitnessAPI.Application.Interfaces;
using FitnessAPI.Domain.Common;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Domain.Enums;
using FitnessAPI.Domain.Interfaces;
using BCrypt.Net;

namespace FitnessAPI.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;

    public AuthService(IUnitOfWork uow, ITokenService tokenService, IEmailService emailService)
    {
        _uow = uow;
        _tokenService = tokenService;
        _emailService = emailService;
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        if (dto.Password != dto.ConfirmPassword)
            return ApiResponse<AuthResponseDto>.FailResult("Passwords do not match.");

        var existingUser = await _uow.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());
        if (existingUser != null)
            return ApiResponse<AuthResponseDto>.FailResult("Email is already registered.");

        var user = new User
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = dto.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            Role = UserRole.Member,
            EmailVerificationToken = _tokenService.GenerateRandomToken(),
            EmailVerificationTokenExpiry = DateTime.UtcNow.AddDays(1)
        };

        await _uow.Users.AddAsync(user);

        var profile = new UserProfile { UserId = user.Id };
        await _uow.UserProfiles.AddAsync(profile);

        await _uow.SaveChangesAsync();

        // Re-fetch to get Id after save
        var savedUser = await _uow.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
        if (savedUser == null)
            return ApiResponse<AuthResponseDto>.FailResult("Registration failed.");

        // Create profile with correct userId
        var savedProfile = await _uow.UserProfiles.FirstOrDefaultAsync(p => p.UserId == savedUser.Id);
        if (savedProfile == null)
        {
            var newProfile = new UserProfile { UserId = savedUser.Id };
            await _uow.UserProfiles.AddAsync(newProfile);
            await _uow.SaveChangesAsync();
        }

        try { await _emailService.SendEmailVerificationAsync(savedUser.Email, savedUser.FullName, savedUser.EmailVerificationToken!); }
        catch { /* log but don't fail registration */ }

        try { await _emailService.SendWelcomeEmailAsync(savedUser.Email, savedUser.FullName); }
        catch { /* log but don't fail registration */ }

        var accessToken = _tokenService.GenerateAccessToken(savedUser);
        var refreshToken = _tokenService.GenerateRefreshToken();

        savedUser.RefreshToken = refreshToken;
        savedUser.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        _uow.Users.Update(savedUser);
        await _uow.SaveChangesAsync();

        return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
        {
            UserId = savedUser.Id,
            FullName = savedUser.FullName,
            Email = savedUser.Email,
            Role = savedUser.Role.ToString(),
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiry = DateTime.UtcNow.AddHours(1),
            IsEmailVerified = savedUser.IsEmailVerified
        }, "Registration successful. Please verify your email.", 201);
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _uow.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return ApiResponse<AuthResponseDto>.FailResult("Invalid email or password.", 401);

        if (!user.IsActive)
            return ApiResponse<AuthResponseDto>.FailResult("Your account has been deactivated. Contact support.", 403);

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiry = dto.RememberMe ? DateTime.UtcNow.AddDays(30) : DateTime.UtcNow.AddDays(7);
        user.LastLoginAt = DateTime.UtcNow;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiry = DateTime.UtcNow.AddHours(1),
            IsEmailVerified = user.IsEmailVerified
        });
    }

    public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var userId = _tokenService.GetUserIdFromToken(dto.AccessToken);
        if (userId == null)
            return ApiResponse<AuthResponseDto>.FailResult("Invalid token.", 401);

        var user = await _uow.Users.GetByIdAsync(userId.Value);
        if (user == null || user.RefreshToken != dto.RefreshToken || user.RefreshTokenExpiry < DateTime.UtcNow)
            return ApiResponse<AuthResponseDto>.FailResult("Invalid or expired refresh token.", 401);

        var newAccessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return ApiResponse<AuthResponseDto>.SuccessResult(new AuthResponseDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString(),
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            AccessTokenExpiry = DateTime.UtcNow.AddHours(1),
            IsEmailVerified = user.IsEmailVerified
        });
    }

    public async Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var user = await _uow.Users.FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower());
        // Always return success to prevent email enumeration
        if (user == null)
            return ApiResponse<string>.SuccessResult("If your email is registered, you will receive a password reset link.");

        user.PasswordResetToken = _tokenService.GenerateRandomToken();
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(2);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        try { await _emailService.SendPasswordResetAsync(user.Email, user.FullName, user.PasswordResetToken); }
        catch { /* log */ }

        return ApiResponse<string>.SuccessResult("If your email is registered, you will receive a password reset link.");
    }

    public async Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            return ApiResponse<string>.FailResult("Passwords do not match.");

        var user = await _uow.Users.FirstOrDefaultAsync(u =>
            u.Email == dto.Email.ToLower() &&
            u.PasswordResetToken == dto.Token &&
            u.PasswordResetTokenExpiry > DateTime.UtcNow);

        if (user == null)
            return ApiResponse<string>.FailResult("Invalid or expired reset token.", 400);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        user.RefreshToken = null;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return ApiResponse<string>.SuccessResult("Password reset successfully.");
    }

    public async Task<ApiResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
    {
        if (dto.NewPassword != dto.ConfirmPassword)
            return ApiResponse<string>.FailResult("Passwords do not match.");

        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null)
            return ApiResponse<string>.FailResult("User not found.", 404);

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            return ApiResponse<string>.FailResult("Current password is incorrect.", 400);

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.RefreshToken = null;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return ApiResponse<string>.SuccessResult("Password changed successfully.");
    }

    public async Task<ApiResponse<string>> VerifyEmailAsync(VerifyEmailDto dto)
    {
        var user = await _uow.Users.FirstOrDefaultAsync(u =>
            u.Email == dto.Email.ToLower() &&
            u.EmailVerificationToken == dto.Token &&
            u.EmailVerificationTokenExpiry > DateTime.UtcNow);

        if (user == null)
            return ApiResponse<string>.FailResult("Invalid or expired verification token.", 400);

        user.IsEmailVerified = true;
        user.EmailVerificationToken = null;
        user.EmailVerificationTokenExpiry = null;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return ApiResponse<string>.SuccessResult("Email verified successfully.");
    }

    public async Task<ApiResponse<string>> ResendVerificationEmailAsync(string email)
    {
        var user = await _uow.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());
        if (user == null || user.IsEmailVerified)
            return ApiResponse<string>.SuccessResult("If applicable, a verification email has been sent.");

        user.EmailVerificationToken = _tokenService.GenerateRandomToken();
        user.EmailVerificationTokenExpiry = DateTime.UtcNow.AddDays(1);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        try { await _emailService.SendEmailVerificationAsync(user.Email, user.FullName, user.EmailVerificationToken); }
        catch { /* log */ }

        return ApiResponse<string>.SuccessResult("Verification email sent.");
    }

    public async Task<ApiResponse<string>> LogoutAsync(int userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return ApiResponse<string>.FailResult("User not found.", 404);

        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();

        return ApiResponse<string>.SuccessResult("Logged out successfully.");
    }
}
