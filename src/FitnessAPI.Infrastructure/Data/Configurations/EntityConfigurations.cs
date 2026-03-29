using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FitnessAPI.Domain.Entities;

namespace FitnessAPI.Infrastructure.Data.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.PhoneNumber).HasMaxLength(20);
        builder.Property(u => u.ProfileImageUrl).HasMaxLength(500);
        builder.Property(u => u.EmailVerificationToken).HasMaxLength(256);
        builder.Property(u => u.PasswordResetToken).HasMaxLength(256);
        builder.Property(u => u.RefreshToken).HasMaxLength(256);

        builder.HasOne(u => u.Profile)
               .WithOne(p => p.User)
               .HasForeignKey<UserProfile>(p => p.UserId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Bio).HasMaxLength(1000);
        builder.Property(p => p.MedicalConditions).HasMaxLength(500);
        builder.Property(p => p.Allergies).HasMaxLength(500);
        builder.Property(p => p.Address).HasMaxLength(300);
        builder.Property(p => p.City).HasMaxLength(100);
        builder.Property(p => p.Country).HasMaxLength(100);
    }
}

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.HasIndex(e => e.Name);
        builder.Property(e => e.Description).HasMaxLength(2000);
        builder.Property(e => e.MuscleGroups).HasMaxLength(500);
        builder.Property(e => e.Equipment).HasMaxLength(500);
        builder.Property(e => e.Instructions).HasMaxLength(5000);
        builder.Property(e => e.VideoUrl).HasMaxLength(500);
        builder.Property(e => e.ImageUrl).HasMaxLength(500);
    }
}

public class WorkoutConfiguration : IEntityTypeConfiguration<Workout>
{
    public void Configure(EntityTypeBuilder<Workout> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Name).IsRequired().HasMaxLength(200);
        builder.Property(w => w.Notes).HasMaxLength(1000);
        builder.Property(w => w.Feedback).HasMaxLength(1000);

        builder.HasOne(w => w.User)
               .WithMany(u => u.Workouts)
               .HasForeignKey(w => w.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(w => w.WorkoutPlan)
               .WithMany(p => p.Workouts)
               .HasForeignKey(w => w.WorkoutPlanId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}

public class WorkoutExerciseConfiguration : IEntityTypeConfiguration<WorkoutExercise>
{
    public void Configure(EntityTypeBuilder<WorkoutExercise> builder)
    {
        builder.HasKey(we => we.Id);
        builder.Property(we => we.Notes).HasMaxLength(500);

        builder.HasOne(we => we.Workout)
               .WithMany(w => w.WorkoutExercises)
               .HasForeignKey(we => we.WorkoutId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(we => we.Exercise)
               .WithMany(e => e.WorkoutExercises)
               .HasForeignKey(we => we.ExerciseId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class WorkoutPlanConfiguration : IEntityTypeConfiguration<WorkoutPlan>
{
    public void Configure(EntityTypeBuilder<WorkoutPlan> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(2000);

        builder.HasOne(p => p.User)
               .WithMany(u => u.WorkoutPlans)
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class WorkoutPlanDayConfiguration : IEntityTypeConfiguration<WorkoutPlanDay>
{
    public void Configure(EntityTypeBuilder<WorkoutPlanDay> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Name).IsRequired().HasMaxLength(200);
        builder.Property(d => d.Description).HasMaxLength(1000);

        builder.HasOne(d => d.WorkoutPlan)
               .WithMany(p => p.WorkoutPlanDays)
               .HasForeignKey(d => d.WorkoutPlanId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class WorkoutPlanExerciseConfiguration : IEntityTypeConfiguration<WorkoutPlanExercise>
{
    public void Configure(EntityTypeBuilder<WorkoutPlanExercise> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Notes).HasMaxLength(500);

        builder.HasOne(e => e.WorkoutPlanDay)
               .WithMany(d => d.Exercises)
               .HasForeignKey(e => e.WorkoutPlanDayId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.Exercise)
               .WithMany(ex => ex.WorkoutPlanExercises)
               .HasForeignKey(e => e.ExerciseId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MembershipPlanConfiguration : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.Features).HasMaxLength(2000);
    }
}

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Notes).HasMaxLength(500);

        builder.HasOne(m => m.User)
               .WithMany(u => u.Memberships)
               .HasForeignKey(m => m.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.MembershipPlan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(m => m.MembershipPlanId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Amount).HasPrecision(18, 2);
        builder.Property(p => p.TransactionId).HasMaxLength(256);
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.ReceiptUrl).HasMaxLength(500);

        builder.HasOne(p => p.User)
               .WithMany(u => u.Payments)
               .HasForeignKey(p => p.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Membership)
               .WithMany(m => m.Payments)
               .HasForeignKey(p => p.MembershipId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Notes).HasMaxLength(1000);
        builder.Property(a => a.Status).IsRequired().HasMaxLength(50);
        builder.Property(a => a.Location).HasMaxLength(300);
        builder.Property(a => a.MeetingLink).HasMaxLength(500);
        builder.Property(a => a.CancellationReason).HasMaxLength(500);

        builder.HasOne(a => a.Member)
               .WithMany(u => u.Appointments)
               .HasForeignKey(a => a.MemberId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Trainer)
               .WithMany(u => u.TrainerAppointments)
               .HasForeignKey(a => a.TrainerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class NutritionLogConfiguration : IEntityTypeConfiguration<NutritionLog>
{
    public void Configure(EntityTypeBuilder<NutritionLog> builder)
    {
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Notes).HasMaxLength(1000);

        builder.HasOne(l => l.User)
               .WithMany(u => u.NutritionLogs)
               .HasForeignKey(l => l.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class NutritionLogItemConfiguration : IEntityTypeConfiguration<NutritionLogItem>
{
    public void Configure(EntityTypeBuilder<NutritionLogItem> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.MealType).IsRequired().HasMaxLength(50);
        builder.Property(i => i.ServingUnit).IsRequired().HasMaxLength(20);

        builder.HasOne(i => i.NutritionLog)
               .WithMany(l => l.Items)
               .HasForeignKey(i => i.NutritionLogId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.FoodItem)
               .WithMany(f => f.NutritionLogItems)
               .HasForeignKey(i => i.FoodItemId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class FoodItemConfiguration : IEntityTypeConfiguration<FoodItem>
{
    public void Configure(EntityTypeBuilder<FoodItem> builder)
    {
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Name).IsRequired().HasMaxLength(300);
        builder.Property(f => f.Brand).HasMaxLength(200);
        builder.Property(f => f.Barcode).HasMaxLength(50);
        builder.Property(f => f.Category).HasMaxLength(100);
        builder.HasIndex(f => f.Barcode);
    }
}

public class BodyMeasurementConfiguration : IEntityTypeConfiguration<BodyMeasurement>
{
    public void Configure(EntityTypeBuilder<BodyMeasurement> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Notes).HasMaxLength(500);

        builder.HasOne(b => b.User)
               .WithMany(u => u.BodyMeasurements)
               .HasForeignKey(b => b.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
{
    public void Configure(EntityTypeBuilder<Achievement> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Title).IsRequired().HasMaxLength(200);
        builder.Property(a => a.Description).HasMaxLength(500);
        builder.Property(a => a.IconUrl).HasMaxLength(500);
        builder.Property(a => a.Type).IsRequired().HasMaxLength(50);

        builder.HasOne(a => a.User)
               .WithMany(u => u.Achievements)
               .HasForeignKey(a => a.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Title).IsRequired().HasMaxLength(300);
        builder.Property(a => a.Content).IsRequired().HasMaxLength(5000);
        builder.Property(a => a.ImageUrl).HasMaxLength(500);
        builder.Property(a => a.TargetAudience).HasMaxLength(50);
    }
}
