using Microsoft.Extensions.DependencyInjection;
using Portal.Application.Mapping;

namespace Portal.Application
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Register MediatR (will auto-discover all handlers in this assembly)
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly));

            // Register AutoMapper Profiles
            services.AddAutoMapper(typeof(UserProfile).Assembly);
            services.AddAutoMapper(typeof(TodoProfile).Assembly);
            
            return services;
        }
    }
}
