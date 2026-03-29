using FluentValidation;
using FitnessAPI.Application.DTOs.Auth;
using FitnessAPI.Application.DTOs.Exercise;
using FitnessAPI.Application.DTOs.Workout;
using FitnessAPI.Application.DTOs.Membership;
using FitnessAPI.Application.DTOs.Nutrition;

namespace FitnessAPI.Application.Validators;

// ─── AUTH ─────────────────────────────────────────────────────────────────────
public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100).WithMessage("First name is required (max 100 chars).");
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100).WithMessage("Last name is required (max 100 chars).");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("A valid email is required.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Passwords do not match.");
        RuleFor(x => x.PhoneNumber).Matches(@"^\+?[\d\s\-\(\)]{7,20}$").When(x => !string.IsNullOrEmpty(x.PhoneNumber))
            .WithMessage("Invalid phone number format.");
    }
}

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class ForgotPasswordDtoValidator : AbstractValidator<ForgotPasswordDto>
{
    public ForgotPasswordDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

public class ResetPasswordDtoValidator : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordDtoValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[0-9]").WithMessage("Password must contain at least one digit.");
        RuleFor(x => x.ConfirmPassword).Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
    }
}

public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordDtoValidator()
    {
        RuleFor(x => x.CurrentPassword).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Must contain uppercase.")
            .Matches(@"[0-9]").WithMessage("Must contain a digit.");
        RuleFor(x => x.ConfirmPassword).Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
    }
}

// ─── EXERCISE ─────────────────────────────────────────────────────────────────
public class CreateExerciseDtoValidator : AbstractValidator<CreateExerciseDto>
{
    public CreateExerciseDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Difficulty).IsInEnum();
        RuleFor(x => x.DefaultSets).GreaterThan(0).When(x => x.DefaultSets.HasValue);
        RuleFor(x => x.DefaultReps).GreaterThan(0).When(x => x.DefaultReps.HasValue);
        RuleFor(x => x.DefaultWeightKg).GreaterThanOrEqualTo(0).When(x => x.DefaultWeightKg.HasValue);
        RuleFor(x => x.RestSeconds).GreaterThanOrEqualTo(0).When(x => x.RestSeconds.HasValue);
        RuleFor(x => x.CaloriesPerMinute).GreaterThan(0).When(x => x.CaloriesPerMinute.HasValue);
        RuleFor(x => x.VideoUrl).Must(uri => Uri.TryCreate(uri, UriKind.Absolute, out _))
            .When(x => !string.IsNullOrEmpty(x.VideoUrl)).WithMessage("Invalid video URL.");
    }
}

// ─── WORKOUT ──────────────────────────────────────────────────────────────────
public class CreateWorkoutDtoValidator : AbstractValidator<CreateWorkoutDto>
{
    public CreateWorkoutDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ScheduledDate).GreaterThan(DateTime.UtcNow.AddYears(-1))
            .WithMessage("Scheduled date is too far in the past.");
        RuleFor(x => x.Exercises).NotNull();
        RuleForEach(x => x.Exercises).ChildRules(e =>
        {
            e.RuleFor(x => x.ExerciseId).GreaterThan(0);
            e.RuleFor(x => x.OrderIndex).GreaterThanOrEqualTo(0);
            e.RuleFor(x => x.Sets).GreaterThan(0).When(x => x.Sets.HasValue);
            e.RuleFor(x => x.Reps).GreaterThan(0).When(x => x.Reps.HasValue);
            e.RuleFor(x => x.WeightKg).GreaterThanOrEqualTo(0).When(x => x.WeightKg.HasValue);
        });
    }
}

public class CompleteWorkoutDtoValidator : AbstractValidator<CompleteWorkoutDto>
{
    public CompleteWorkoutDtoValidator()
    {
        RuleFor(x => x.DurationMinutes).GreaterThan(0).LessThan(720)
            .WithMessage("Duration must be between 1 and 720 minutes.");
        RuleFor(x => x.CaloriesBurned).GreaterThanOrEqualTo(0).When(x => x.CaloriesBurned.HasValue);
        RuleFor(x => x.Rating).InclusiveBetween(1, 5).When(x => x.Rating.HasValue)
            .WithMessage("Rating must be between 1 and 5.");
    }
}

// ─── MEMBERSHIP ───────────────────────────────────────────────────────────────
public class CreateMembershipPlanDtoValidator : AbstractValidator<CreateMembershipPlanDto>
{
    public CreateMembershipPlanDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0.");
        RuleFor(x => x.DurationInDays).GreaterThan(0).WithMessage("Duration must be at least 1 day.");
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.MaxWorkoutsPerWeek).GreaterThan(0).When(x => x.MaxWorkoutsPerWeek.HasValue);
    }
}

public class CreateMembershipDtoValidator : AbstractValidator<CreateMembershipDto>
{
    public CreateMembershipDtoValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.MembershipPlanId).GreaterThan(0);
        RuleFor(x => x.StartDate).GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage("Start date cannot be in the past.");
    }
}

// ─── NUTRITION ────────────────────────────────────────────────────────────────
public class CreateFoodItemDtoValidator : AbstractValidator<CreateFoodItemDto>
{
    public CreateFoodItemDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.CaloriesPer100g).GreaterThanOrEqualTo(0).LessThan(10000);
        RuleFor(x => x.ProteinPer100g).GreaterThanOrEqualTo(0).LessThan(100);
        RuleFor(x => x.CarbsPer100g).GreaterThanOrEqualTo(0).LessThan(100);
        RuleFor(x => x.FatPer100g).GreaterThanOrEqualTo(0).LessThan(100);
    }
}

public class CreateNutritionLogDtoValidator : AbstractValidator<CreateNutritionLogDto>
{
    public CreateNutritionLogDtoValidator()
    {
        RuleFor(x => x.LogDate).LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
            .WithMessage("Cannot log nutrition for the future.");
        RuleFor(x => x.WaterIntakeLiters).InclusiveBetween(0, 20).When(x => x.WaterIntakeLiters.HasValue)
            .WithMessage("Water intake must be between 0 and 20 liters.");
        RuleForEach(x => x.Items).ChildRules(i =>
        {
            i.RuleFor(x => x.FoodItemId).GreaterThan(0);
            i.RuleFor(x => x.ServingAmount).GreaterThan(0).LessThan(10000);
            i.RuleFor(x => x.MealType).NotEmpty().Must(t =>
                new[] { "Breakfast", "Lunch", "Dinner", "Snack", "Pre-Workout", "Post-Workout" }.Contains(t))
                .WithMessage("MealType must be one of: Breakfast, Lunch, Dinner, Snack, Pre-Workout, Post-Workout.");
        });
    }
}
