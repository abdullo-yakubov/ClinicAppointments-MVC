using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Infrastructure.Auth;
using ClinicAppointments.Infrastructure.BackgroundServices;
using ClinicAppointments.Infrastructure.Caching;
using ClinicAppointments.Infrastructure.Persistence;
using ClinicAppointments.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicAppointments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseNpgsql(config.GetConnectionString("Default")));

        services.AddScoped<IClinicDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.Configure<JwtSettings>(config.GetSection("JwtSettings"));
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        services.AddSingleton<ICacheService, CacheService>();
        services.AddMemoryCache();
        services.AddHttpContextAccessor();

        services.AddHostedService<AppointmentMaintenanceService>();

        return services;
    }
}
