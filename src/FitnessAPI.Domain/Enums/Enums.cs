namespace FitnessAPI.Domain.Enums;

public enum UserRole
{
    Member = 1,
    Trainer = 2,
    Admin = 3,
    SuperAdmin = 4
}

public enum MembershipType
{
    Basic = 1,
    Standard = 2,
    Premium = 3,
    VIP = 4
}

public enum MembershipStatus
{
    Active = 1,
    Expired = 2,
    Suspended = 3,
    Cancelled = 4,
    Pending = 5
}

public enum WorkoutStatus
{
    Planned = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

public enum ExerciseCategory
{
    Cardio = 1,
    Strength = 2,
    Flexibility = 3,
    Balance = 4,
    HIIT = 5,
    Yoga = 6,
    Pilates = 7,
    CrossFit = 8
}

public enum DifficultyLevel
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3,
    Expert = 4
}

public enum Gender
{
    Male = 1,
    Female = 2,
    Other = 3,
    PreferNotToSay = 4
}

public enum GoalType
{
    WeightLoss = 1,
    MuscleGain = 2,
    Endurance = 3,
    Flexibility = 4,
    GeneralFitness = 5,
    Rehabilitation = 6
}

public enum PaymentStatus
{
    Pending = 1,
    Completed = 2,
    Failed = 3,
    Refunded = 4
}

public enum PaymentMethod
{
    CreditCard = 1,
    DebitCard = 2,
    BankTransfer = 3,
    Cash = 4,
    Online = 5
}
