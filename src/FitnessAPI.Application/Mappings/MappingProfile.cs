using AutoMapper;
using FitnessAPI.Domain.Entities;
using FitnessAPI.Application.DTOs.Auth;
using FitnessAPI.Application.DTOs.User;
using FitnessAPI.Application.DTOs.Workout;
using FitnessAPI.Application.DTOs.Exercise;
using FitnessAPI.Application.DTOs.Membership;
using FitnessAPI.Application.DTOs.Nutrition;
using FitnessAPI.Application.DTOs.Admin;

namespace FitnessAPI.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()));

        CreateMap<User, UserListDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.FullName))
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()))
            .ForMember(d => d.MembershipStatus, o => o.MapFrom(s =>
                s.Memberships.OrderByDescending(m => m.CreatedAt).FirstOrDefault() != null
                ? s.Memberships.OrderByDescending(m => m.CreatedAt).First().Status.ToString()
                : null));

        CreateMap<UserProfile, UserProfileDto>()
            .ForMember(d => d.GoalType, o => o.MapFrom(s => s.GoalType.ToString()))
            .ForMember(d => d.FitnessLevel, o => o.MapFrom(s => s.FitnessLevel.ToString()))
            .ForMember(d => d.BMI, o => o.MapFrom(s =>
                s.Height.HasValue && s.Weight.HasValue
                ? Math.Round(s.Weight.Value / Math.Pow(s.Height.Value / 100, 2), 2)
                : (double?)null));

        CreateMap<UpdateUserDto, User>();
        CreateMap<UpdateProfileDto, UserProfile>();
        CreateMap<AdminUpdateUserDto, User>();

        // Exercise mappings
        CreateMap<Exercise, ExerciseDto>()
            .ForMember(d => d.Category, o => o.MapFrom(s => s.Category.ToString()))
            .ForMember(d => d.Difficulty, o => o.MapFrom(s => s.Difficulty.ToString()));
        CreateMap<CreateExerciseDto, Exercise>();
        CreateMap<UpdateExerciseDto, Exercise>();

        // Workout mappings
        CreateMap<Workout, WorkoutDto>()
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Exercises, o => o.MapFrom(s => s.WorkoutExercises));

        CreateMap<WorkoutExercise, WorkoutExerciseDto>()
            .ForMember(d => d.ExerciseName, o => o.MapFrom(s => s.Exercise != null ? s.Exercise.Name : string.Empty))
            .ForMember(d => d.ExerciseImageUrl, o => o.MapFrom(s => s.Exercise != null ? s.Exercise.ImageUrl : null));

        CreateMap<CreateWorkoutDto, Workout>();
        CreateMap<CreateWorkoutExerciseDto, WorkoutExercise>();
        CreateMap<UpdateWorkoutDto, Workout>();

        // Membership mappings
        CreateMap<MembershipPlan, MembershipPlanDto>()
            .ForMember(d => d.Type, o => o.MapFrom(s => s.Type.ToString()));
        CreateMap<CreateMembershipPlanDto, MembershipPlan>();

        CreateMap<Membership, MembershipDto>()
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty))
            .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MembershipPlan != null ? s.MembershipPlan.Name : string.Empty))
            .ForMember(d => d.PlanType, o => o.MapFrom(s => s.MembershipPlan != null ? s.MembershipPlan.Type.ToString() : string.Empty))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.DaysRemaining, o => o.MapFrom(s =>
                s.EndDate > DateTime.UtcNow ? (int)(s.EndDate - DateTime.UtcNow).TotalDays : 0));

        CreateMap<Payment, PaymentDto>()
            .ForMember(d => d.UserName, o => o.MapFrom(s => s.User != null ? s.User.FullName : string.Empty))
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.Method, o => o.MapFrom(s => s.Method.ToString()));

        // Nutrition mappings
        CreateMap<FoodItem, FoodItemDto>();
        CreateMap<CreateFoodItemDto, FoodItem>();

        CreateMap<NutritionLog, NutritionLogDto>()
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));

        CreateMap<NutritionLogItem, NutritionLogItemDto>()
            .ForMember(d => d.FoodName, o => o.MapFrom(s => s.FoodItem != null ? s.FoodItem.Name : string.Empty))
            .ForMember(d => d.Calories, o => o.MapFrom(s =>
                s.FoodItem != null ? Math.Round(s.FoodItem.CaloriesPer100g * s.ServingAmount / 100, 2) : 0))
            .ForMember(d => d.Protein, o => o.MapFrom(s =>
                s.FoodItem != null ? Math.Round(s.FoodItem.ProteinPer100g * s.ServingAmount / 100, 2) : 0))
            .ForMember(d => d.Carbs, o => o.MapFrom(s =>
                s.FoodItem != null ? Math.Round(s.FoodItem.CarbsPer100g * s.ServingAmount / 100, 2) : 0))
            .ForMember(d => d.Fat, o => o.MapFrom(s =>
                s.FoodItem != null ? Math.Round(s.FoodItem.FatPer100g * s.ServingAmount / 100, 2) : 0));

        // Admin mappings
        CreateMap<Announcement, AnnouncementDto>();
        CreateMap<CreateAnnouncementDto, Announcement>();

        CreateMap<Appointment, AppointmentDto>()
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member != null ? s.Member.FullName : string.Empty))
            .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer != null ? s.Trainer.FullName : string.Empty));

        CreateMap<BodyMeasurement, BodyMeasurementDto>();
        CreateMap<CreateBodyMeasurementDto, BodyMeasurement>();
    }
}
