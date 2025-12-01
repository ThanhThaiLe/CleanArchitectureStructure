using CleanArchitectureStructure.Application.Common.Interfaces;
using CleanArchitectureStructure.Infrastructure.Caching;
using CleanArchitectureStructure.Infrastructure.Persistence.Read;
using CleanArchitectureStructure.Infrastructure.Persistence.Write;
using CleanArchitectureStructure.Infrastructure.Services;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CleanArchitectureStructure.Infrastructure
{
    // ============================================
    // Infrastructure/DependencyInjection.cs
    // ============================================
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // SQL Server
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
                          .EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null)));

            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            // MongoDB
            services.AddSingleton<IReadDbContext, ReadDbContext>();

            // Redis
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var config = ConfigurationOptions.Parse(sp.GetRequiredService<IConfiguration>().GetConnectionString("Redis"));
                config.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(config);
            });

            services.AddSingleton<ICacheService, RedisCacheService>();

            // Services
            services.AddScoped<IEventBus, EventBusService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // Hangfire
            services.AddHangfire(config => config.UseSqlServerStorage(configuration.GetConnectionString("DefaultConnection")));
            services.AddHangfireServer();

            return services;
        }
    }
}
