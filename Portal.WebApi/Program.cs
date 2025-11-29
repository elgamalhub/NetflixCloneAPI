using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Portal.Application;
using Portal.Infrastructure;
using Portal.Infrastructure.Data.Seeders;
using Portal.Infrastructure.Persistence;
using Portal.Infrastructure.Persistence.Seeders;
using Portal.WebApi;
using Scalar.AspNetCore;

// Load environment variables from .env file (but don't override existing env vars)
// Only load .env if ASPNETCORE_ENVIRONMENT is not already set
if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")))
{
    Env.Load();
}

var builder = WebApplication.CreateBuilder(args);

// Force Production environment if running in Docker/Production
// This ensures Production settings are used even if .env file says otherwise
if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true")
{
    builder.Environment.EnvironmentName = "Production";
}

// DEBUG: Log which environment and configuration is being used
var environment = builder.Environment.EnvironmentName;
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

Console.WriteLine($"=== CONFIGURATION DEBUG ===");
Console.WriteLine($"Environment: {environment}");
Console.WriteLine($"ASPNETCORE_ENVIRONMENT: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");
Console.WriteLine($"CORS Origins Count: {corsOrigins?.Length ?? 0}");
if (corsOrigins != null)
{
    Console.WriteLine($"CORS Origins: {string.Join(", ", corsOrigins)}");
}
Console.WriteLine($"Connection String Server: {(connectionString?.Contains("DESKTOP-E0GTB2L") == true ? "PRODUCTION" : "DEVELOPMENT")}");
Console.WriteLine($"===========================");

// Add services from each layer
builder.Services.AddWebApiServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddEmailInfrastructure(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddSignalR();
builder.Services.AddOpenApi();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
   
    // Apply database migrations automatically in development
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();

    // Seed data in the correct order
    await PlanTypeSeeder.SeedAsync(dbContext);
    await PaymentTypeSeeder.SeedAsync(dbContext);
    await LookUpseeder.SeedAsync(dbContext);
    await SubscriptionPlanSeeder.SeedAsync(dbContext);
    await UserSubscriptionSeeder.SeedAsync(dbContext); // NEW: Seed user subscriptions
    await UserCardSeeder.SeedAsync(dbContext); // NEW: Seed user cards
    await ProfileSeeder.SeedAsync(dbContext);
}

// Enable CORS FIRST - before any other middleware that might modify responses
app.UseCors("AllowFrontend");

// Remove the broken exception handler - it's causing 404 errors
// app.UseExceptionHandler("/error");  // REMOVE THIS LINE

// Only use HTTPS redirection in development (production uses HTTP on port 80)
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Map SignalR hub AFTER CORS is enabled
app.MapHub<NotificationHub>("/notificationHub");

// Redirect root to Swagger UI

app.UseSwagger();
app.UseSwaggerUI();
app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger/index.html");
    return Task.CompletedTask;
});
app.Run();
