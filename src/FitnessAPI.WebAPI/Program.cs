using FitnessAPI.Application;
using FitnessAPI.Infrastructure;
using FitnessAPI.Infrastructure.Data;
using FitnessAPI.WebAPI.Extensions;
using FitnessAPI.WebAPI.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ─── Serilog ─────────────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/fitnessapi-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// ─── Services ─────────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Auth, Swagger, CORS
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerDocumentation();
builder.Services.AddCorsPolicy(builder.Configuration);

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddHealthChecks();

// ─── App Pipeline ────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseExceptionMiddleware();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FitnessAPI v1");
        c.RoutePrefix = string.Empty; // Swagger at root
        c.DisplayRequestDuration();
        c.EnableDeepLinking();
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseSerilogRequestLogging();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

// ─── Auto-migrate on startup ─────────────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<FitnessAPI.Infrastructure.Data.AppDbContext>();
        context.Database.EnsureCreated();
        if (builder.Configuration.GetValue<bool>("App:SeedDatabase", true))
            await DbSeeder.SeedAsync(context);
        Log.Information("Database ready.");
    }
    catch (Exception ex)
    {
        Log.Warning("Could not connect to database: {Message}", ex.Message);
    }
}

Log.Information("FitnessAPI started on {Env} environment", app.Environment.EnvironmentName);
app.Run();
