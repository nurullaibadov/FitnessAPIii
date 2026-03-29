using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FitnessAPI.Application.Services;
using FitnessAPI.Application.Interfaces;

namespace FitnessAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IExerciseService, ExerciseService>();
        services.AddScoped<IWorkoutService, WorkoutService>();
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<INutritionService, NutritionService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }
}
