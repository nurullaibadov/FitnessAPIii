using FitnessAPI.Application.DTOs.Auth;
using FitnessAPI.Application.DTOs.User;
using FitnessAPI.Application.DTOs.Workout;
using FitnessAPI.Application.DTOs.Exercise;
using FitnessAPI.Application.DTOs.Membership;
using FitnessAPI.Application.DTOs.Nutrition;
using FitnessAPI.Application.DTOs.Admin;
using FitnessAPI.Domain.Common;

namespace FitnessAPI.Application.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);
    Task<ApiResponse<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<ApiResponse<string>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<ApiResponse<string>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
    Task<ApiResponse<string>> VerifyEmailAsync(VerifyEmailDto dto);
    Task<ApiResponse<string>> ResendVerificationEmailAsync(string email);
    Task<ApiResponse<string>> LogoutAsync(int userId);
}

public interface IUserService
{
    Task<ApiResponse<UserDto>> GetByIdAsync(int id);
    Task<ApiResponse<UserDto>> GetCurrentUserAsync(int userId);
    Task<ApiResponse<UserDto>> UpdateAsync(int userId, UpdateUserDto dto);
    Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto);
    Task<PagedResponse<UserListDto>> GetAllUsersAsync(int page, int pageSize, string? search = null, string? role = null);
    Task<ApiResponse<UserDto>> AdminUpdateUserAsync(int userId, AdminUpdateUserDto dto);
    Task<ApiResponse<string>> DeactivateUserAsync(int userId);
    Task<ApiResponse<string>> ActivateUserAsync(int userId);
    Task<ApiResponse<string>> DeleteUserAsync(int userId);
}

public interface IExerciseService
{
    Task<ApiResponse<ExerciseDto>> GetByIdAsync(int id);
    Task<PagedResponse<ExerciseDto>> GetAllAsync(ExerciseFilterDto filter);
    Task<ApiResponse<ExerciseDto>> CreateAsync(CreateExerciseDto dto);
    Task<ApiResponse<ExerciseDto>> UpdateAsync(int id, UpdateExerciseDto dto);
    Task<ApiResponse<string>> DeleteAsync(int id);
}

public interface IWorkoutService
{
    Task<ApiResponse<WorkoutDto>> GetByIdAsync(int id, int userId);
    Task<PagedResponse<WorkoutDto>> GetUserWorkoutsAsync(int userId, int page, int pageSize);
    Task<ApiResponse<WorkoutDto>> CreateAsync(int userId, CreateWorkoutDto dto);
    Task<ApiResponse<WorkoutDto>> UpdateAsync(int workoutId, int userId, UpdateWorkoutDto dto);
    Task<ApiResponse<string>> DeleteAsync(int workoutId, int userId);
    Task<ApiResponse<WorkoutDto>> StartWorkoutAsync(int workoutId, int userId);
    Task<ApiResponse<WorkoutDto>> CompleteWorkoutAsync(int workoutId, int userId, CompleteWorkoutDto dto);
    Task<ApiResponse<WorkoutSummaryDto>> GetWorkoutSummaryAsync(int userId);
}

public interface IMembershipService
{
    Task<PagedResponse<MembershipPlanDto>> GetPlansAsync(int page, int pageSize);
    Task<ApiResponse<MembershipPlanDto>> GetPlanByIdAsync(int id);
    Task<ApiResponse<MembershipPlanDto>> CreatePlanAsync(CreateMembershipPlanDto dto);
    Task<ApiResponse<MembershipPlanDto>> UpdatePlanAsync(int id, CreateMembershipPlanDto dto);
    Task<ApiResponse<string>> DeletePlanAsync(int id);
    Task<ApiResponse<MembershipDto>> GetUserMembershipAsync(int userId);
    Task<ApiResponse<MembershipDto>> AssignMembershipAsync(CreateMembershipDto dto);
    Task<ApiResponse<string>> CancelMembershipAsync(int membershipId, int userId);
    Task<PagedResponse<PaymentDto>> GetPaymentsAsync(int page, int pageSize, int? userId = null);
    Task<ApiResponse<PaymentDto>> CreatePaymentAsync(CreatePaymentDto dto);
}

public interface INutritionService
{
    Task<PagedResponse<FoodItemDto>> GetFoodItemsAsync(int page, int pageSize, string? search = null);
    Task<ApiResponse<FoodItemDto>> GetFoodItemByIdAsync(int id);
    Task<ApiResponse<FoodItemDto>> CreateFoodItemAsync(CreateFoodItemDto dto);
    Task<ApiResponse<NutritionLogDto>> GetLogByDateAsync(int userId, DateTime date);
    Task<ApiResponse<NutritionLogDto>> CreateOrUpdateLogAsync(int userId, CreateNutritionLogDto dto);
    Task<ApiResponse<NutritionSummaryDto>> GetDailySummaryAsync(int userId, DateTime date);
    Task<PagedResponse<NutritionLogDto>> GetLogsAsync(int userId, int page, int pageSize);
}

public interface IAdminService
{
    Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync();
    Task<PagedResponse<AnnouncementDto>> GetAnnouncementsAsync(int page, int pageSize);
    Task<ApiResponse<AnnouncementDto>> CreateAnnouncementAsync(CreateAnnouncementDto dto);
    Task<ApiResponse<AnnouncementDto>> UpdateAnnouncementAsync(int id, CreateAnnouncementDto dto);
    Task<ApiResponse<string>> DeleteAnnouncementAsync(int id);
    Task<PagedResponse<AppointmentDto>> GetAppointmentsAsync(int page, int pageSize, int? userId = null);
    Task<ApiResponse<AppointmentDto>> CreateAppointmentAsync(int memberId, CreateAppointmentDto dto);
    Task<ApiResponse<string>> UpdateAppointmentStatusAsync(int id, string status);
    Task<ApiResponse<BodyMeasurementDto>> AddBodyMeasurementAsync(int userId, CreateBodyMeasurementDto dto);
    Task<PagedResponse<BodyMeasurementDto>> GetBodyMeasurementsAsync(int userId, int page, int pageSize);
}

public interface IEmailService
{
    Task SendEmailVerificationAsync(string email, string name, string token);
    Task SendPasswordResetAsync(string email, string name, string token);
    Task SendWelcomeEmailAsync(string email, string name);
    Task SendMembershipConfirmationAsync(string email, string name, string planName, DateTime endDate);
}

public interface ITokenService
{
    string GenerateAccessToken(Domain.Entities.User user);
    string GenerateRefreshToken();
    string GenerateRandomToken();
    int? GetUserIdFromToken(string token);
}
