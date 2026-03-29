# 💪 FitnessAPI

A full-featured Fitness Website REST API built with **ASP.NET Core 8** using **Onion Architecture**, **Generic Repository Pattern**, and **SQL Server**.

---

## 🏗️ Architecture

```
FitnessAPI/
├── src/
│   ├── FitnessAPI.Domain/          ← Core (Entities, Interfaces, Enums, Common)
│   ├── FitnessAPI.Application/     ← Business Logic (Services, DTOs, Validators, Mappings)
│   ├── FitnessAPI.Infrastructure/  ← Data Access (EF Core, Repositories, Email, Token)
│   └── FitnessAPI.WebAPI/          ← API Layer (Controllers, Middleware, Extensions)
```

### Onion Architecture Dependency Flow
```
WebAPI → Application → Domain
Infrastructure → Application → Domain
(Domain has NO external dependencies)
```

---

## 📦 NuGet Packages

### Domain
- No external dependencies

### Application
| Package | Version | Purpose |
|---------|---------|---------|
| AutoMapper | 13.0.1 | Object mapping |
| AutoMapper.Extensions.Microsoft.DependencyInjection | 12.0.1 | DI integration |
| FluentValidation | 11.9.2 | Input validation |
| FluentValidation.DependencyInjectionExtensions | 11.9.2 | DI integration |
| BCrypt.Net-Next | 4.0.3 | Password hashing |
| System.IdentityModel.Tokens.Jwt | 8.3.3 | JWT generation |
| Microsoft.IdentityModel.Tokens | 8.3.3 | Token validation |

### Infrastructure
| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.EntityFrameworkCore | 8.0.11 | ORM |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.11 | SQL Server provider |
| Microsoft.EntityFrameworkCore.Tools | 8.0.11 | Migrations CLI |
| MailKit | 4.8.0 | Email sending |
| MimeKit | 4.8.0 | Email construction |

### WebAPI
| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.11 | JWT middleware |
| Swashbuckle.AspNetCore | 6.9.0 | Swagger/OpenAPI |
| Serilog.AspNetCore | 8.0.3 | Structured logging |
| Serilog.Sinks.Console | 6.0.0 | Console logging |
| Serilog.Sinks.File | 6.0.0 | File logging |
| FluentValidation.AspNetCore | 11.3.0 | Validation pipeline |

---

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB, Express, or full)
- Visual Studio 2022 / VS Code / Rider

### 1. Clone & Open
```bash
git clone <repo-url>
cd FitnessAPI
```

### 2. Configure Connection String
Edit `src/FitnessAPI.WebAPI/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=FitnessDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 3. Configure JWT
```json
{
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyHere_MustBeAtLeast32Characters!!",
    "Issuer": "FitnessAPI",
    "Audience": "FitnessAPIClients"
  }
}
```

### 4. Configure Email (Gmail example)
```json
{
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": "587",
    "Username": "your-email@gmail.com",
    "Password": "your-app-password"
  }
}
```

### 5. Run Migrations
```bash
cd src/FitnessAPI.WebAPI
dotnet ef migrations add InitialCreate --project ../FitnessAPI.Infrastructure
dotnet ef database update --project ../FitnessAPI.Infrastructure
```

### 6. Run
```bash
dotnet run --project src/FitnessAPI.WebAPI
```

Swagger UI: `https://localhost:7001`

---

## 🔑 Default Seeded Accounts

| Role | Email | Password |
|------|-------|----------|
| SuperAdmin | admin@fitnessapi.com | Admin@123456 |
| Trainer | trainer@fitnessapi.com | Trainer@123456 |
| Member | member@fitnessapi.com | Member@123456 |

---

## 📋 API Endpoints

### Authentication (`/api/auth`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/register` | Public | Register new user |
| POST | `/login` | Public | Login |
| POST | `/refresh-token` | Public | Refresh JWT |
| POST | `/forgot-password` | Public | Send reset email |
| POST | `/reset-password` | Public | Reset password |
| POST | `/change-password` | 🔒 | Change password |
| POST | `/verify-email` | Public | Verify email token |
| POST | `/resend-verification` | Public | Resend verification |
| POST | `/logout` | 🔒 | Logout |

### Users (`/api/users`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/me` | 🔒 | Get current user |
| PUT | `/me` | 🔒 | Update current user |
| PUT | `/me/profile` | 🔒 | Update fitness profile |
| GET | `/` | 👑 Admin | List all users |
| GET | `/{id}` | 👑 Admin | Get user by ID |
| PUT | `/{id}` | 👑 Admin | Admin update user |
| POST | `/{id}/activate` | 👑 Admin | Activate user |
| POST | `/{id}/deactivate` | 👑 Admin | Deactivate user |
| DELETE | `/{id}` | 👑 Admin | Soft delete user |

### Exercises (`/api/exercises`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | 🔒 | List exercises (filter/paginate) |
| GET | `/{id}` | 🔒 | Get exercise |
| POST | `/` | 🏋️ Trainer/Admin | Create exercise |
| PUT | `/{id}` | 🏋️ Trainer/Admin | Update exercise |
| DELETE | `/{id}` | 👑 Admin | Delete exercise |

### Workouts (`/api/workouts`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | 🔒 | Get my workouts |
| GET | `/summary` | 🔒 | Get workout statistics |
| GET | `/{id}` | 🔒 | Get workout |
| POST | `/` | 🔒 | Create workout |
| PUT | `/{id}` | 🔒 | Update workout |
| POST | `/{id}/start` | 🔒 | Start workout |
| POST | `/{id}/complete` | 🔒 | Complete workout |
| DELETE | `/{id}` | 🔒 | Delete workout |

### Memberships (`/api/memberships`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/plans` | Public | List membership plans |
| GET | `/plans/{id}` | Public | Get plan |
| POST | `/plans` | 👑 Admin | Create plan |
| PUT | `/plans/{id}` | 👑 Admin | Update plan |
| DELETE | `/plans/{id}` | 👑 Admin | Delete plan |
| GET | `/my` | 🔒 | Get my membership |
| POST | `/assign` | 👑 Admin | Assign membership |
| POST | `/{id}/cancel` | 🔒 | Cancel membership |
| GET | `/payments` | 👑 Admin | All payments |
| GET | `/payments/my` | 🔒 | My payments |
| POST | `/payments` | 👑 Admin | Record payment |

### Nutrition (`/api/nutrition`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/foods` | 🔒 | Search food items |
| GET | `/foods/{id}` | 🔒 | Get food item |
| POST | `/foods` | 🔒 | Add food item |
| GET | `/logs` | 🔒 | Get nutrition logs |
| GET | `/logs/today` | 🔒 | Today's log |
| GET | `/logs/{date}` | 🔒 | Log for date |
| POST | `/logs` | 🔒 | Create/update log |
| GET | `/summary/today` | 🔒 | Today's summary |
| GET | `/summary/{date}` | 🔒 | Summary for date |

### Admin (`/api/admin`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/dashboard` | 👑 Admin | Dashboard stats |
| GET | `/announcements` | Public | List announcements |
| POST | `/announcements` | 👑 Admin | Create announcement |
| PUT | `/announcements/{id}` | 👑 Admin | Update announcement |
| DELETE | `/announcements/{id}` | 👑 Admin | Delete announcement |
| GET | `/appointments` | 👑 Admin | All appointments |
| PATCH | `/appointments/{id}/status` | 👑 Admin | Update status |

### Appointments (`/api/appointments`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | 🔒 | My appointments |
| POST | `/` | 🔒 | Book appointment |
| PATCH | `/{id}/status` | 🔒 | Update status |

### Body Measurements (`/api/bodymeasurements`)
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/` | 🔒 | My measurements |
| POST | `/` | 🔒 | Add measurement |
| GET | `/user/{id}` | 🏋️ Trainer/Admin | User measurements |
| POST | `/user/{id}` | 🏋️ Trainer/Admin | Add for user |

---

## 🗃️ Database Schema (Key Tables)

```
Users → UserProfiles (1:1)
Users → Memberships → MembershipPlans
Users → Workouts → WorkoutExercises → Exercises
Users → WorkoutPlans → WorkoutPlanDays → WorkoutPlanExercises
Users → NutritionLogs → NutritionLogItems → FoodItems
Users → Payments → Memberships
Users → Appointments (as Member/Trainer)
Users → BodyMeasurements
Users → Achievements
Announcements
```

---

## 🔐 Authorization Roles

| Role | Level | Access |
|------|-------|--------|
| Member | 1 | Own data + public endpoints |
| Trainer | 2 | Member access + manage exercises + view client data |
| Admin | 3 | Full access to all endpoints |
| SuperAdmin | 4 | Full access + cannot be modified by regular admins |

---

## 🎯 Features

- ✅ JWT Authentication + Refresh Tokens
- ✅ Role-based Authorization (Member, Trainer, Admin, SuperAdmin)
- ✅ Email Verification + Password Reset
- ✅ Onion Architecture with Generic Repository + Unit of Work
- ✅ AutoMapper for DTO mapping
- ✅ FluentValidation for request validation
- ✅ Soft Delete (IsDeleted flag)
- ✅ Global Exception Handling Middleware
- ✅ Serilog structured logging
- ✅ Swagger/OpenAPI documentation
- ✅ CORS support
- ✅ Health check endpoint (`/health`)
- ✅ Database seeding (Admin, Trainer, Member + exercises + food items + plans)
- ✅ Paginated responses
- ✅ Workout tracking (start, complete, rate)
- ✅ Nutrition logging with macros
- ✅ Body measurement tracking
- ✅ Appointment scheduling
- ✅ Admin dashboard with analytics
