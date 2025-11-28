using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Portal.Application.Interfaces;
using Portal.WebApi.Services;
using System.Text;

namespace Portal.WebApi;

public static class DependencyInjection
{
    public static IServiceCollection AddWebApiServices(
     this IServiceCollection services,
        IConfiguration configuration)
    {
     // Add Controllers
 services.AddControllers();
        services.AddEndpointsApiExplorer();

    // Configure CORS
   services.AddCorsPolicy(configuration);

 // Configure Swagger
    services.AddSwaggerGen(c =>
        {
      c.SwaggerDoc("v1", new OpenApiInfo { Title = "Portal API", Version = "v1" });

       // Add JWT authentication to Swagger
         c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
       {
      Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
    Name = "Authorization",
       In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
     Scheme = "Bearer"
      });

   c.AddSecurityRequirement(new OpenApiSecurityRequirement
       {
{
    new OpenApiSecurityScheme
       {
            Reference = new OpenApiReference
   {
      Type = ReferenceType.SecurityScheme,
      Id = "Bearer"
   }
       },
   Array.Empty<string>()
       }
     });
   });

 // Configure JWT Authentication
   services.AddJwtAuthentication(configuration);

   // Configure Authorization
        services.AddAuthorization();
        
        // Register Notification Service
        services.AddScoped<INotificationService, NotificationService>();

  return services;
    }

    private static IServiceCollection AddCorsPolicy(
        this IServiceCollection services,
        IConfiguration configuration)
    {
     var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200" };

   services.AddCors(options =>
        {
   options.AddPolicy("AllowFrontend", builder =>
  {
            builder.WithOrigins(allowedOrigins)
       .AllowAnyMethod()
         .AllowAnyHeader()
   .AllowCredentials();
        });
   });

      return services;
    }

    private static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
  IConfiguration configuration)
    {
   var jwtSettings = configuration.GetSection("Jwt");
 var secretKey = jwtSettings["SecretKey"] 
            ?? throw new InvalidOperationException("JWT SecretKey not configured");

        services.AddAuthentication(options =>
        {
 options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
     })
  .AddJwtBearer(options =>
        {
options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
  ValidateIssuer = true,
          ValidIssuer = jwtSettings["Issuer"],
    ValidateAudience = true,
      ValidAudience = jwtSettings["Audience"],
 ValidateLifetime = true,
      ClockSkew = TimeSpan.Zero
   };
        });

        return services;
    }
}
