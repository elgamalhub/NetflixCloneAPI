using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Portal.Application;
using Portal.Infrastructure;
using Portal.Infrastructure.Data.Seeders;
using Portal.Infrastructure.Persistence;
using Portal.Infrastructure.Persistence.Seeders;
using Portal.WebApi;
using Scalar.AspNetCore;

// Load environment variables from .env file
Env.Load();

var builder = WebApplication.CreateBuilder(args);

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

// Add error handling that preserves CORS headers
app.UseExceptionHandler("/error");

// Then HTTPS redirection (if needed)
app.UseHttpsRedirection();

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
