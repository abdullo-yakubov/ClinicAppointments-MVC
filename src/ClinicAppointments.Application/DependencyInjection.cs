using ClinicAppointments.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicAppointments.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<DoctorService>();
        services.AddScoped<SpecialtyService>();
        services.AddScoped<MedicalServiceService>();
        services.AddScoped<SlotService>();
        services.AddScoped<AppointmentService>();
        services.AddScoped<StatisticsService>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        return services;
    }
}
