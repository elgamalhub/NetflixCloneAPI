using Application.Common.Interfaces;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Portal.Application.Interfaces;
using Portal.Domain.Interfaces;
using Portal.Infrastructure.Persistence;
using Portal.Infrastructure.Repositories;
using Portal.Infrastructure.Services;

namespace Portal.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database Configuration
        services.AddDbContext<AppDbContext>(options =>
      options.UseSqlServer(
          configuration.GetConnectionString("DefaultConnection"),
          b => b.MigrationsAssembly("Portal.Infrastructure")));

   // Register Unit of Work
 services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register Infrastructure Services (only used internally by handlers)
services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IJwtService, JwtService>();
      services.AddScoped<IPasswordHasher, PasswordHasherService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IStripeService, StripeService>();
        
        // Configure Stripe Settings from environment variables
        services.Configure<StripeSettings>(options =>
        {
  var stripeSettings = new StripeSettings(configuration);
      options.PublishableKey = stripeSettings.PublishableKey;
            options.SecretKey = stripeSettings.SecretKey;
            options.WebhookSecret = stripeSettings.WebhookSecret;
        options.IsTestMode = stripeSettings.IsTestMode;
        });

    return services;
    }
}
