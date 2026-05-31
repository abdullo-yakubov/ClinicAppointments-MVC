using ClinicAppointments.Domain.Enums;
using ClinicAppointments.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ClinicAppointments.Infrastructure.BackgroundServices;

public sealed class AppointmentMaintenanceService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AppointmentMaintenanceService> _logger;

    public AppointmentMaintenanceService(IServiceScopeFactory scopeFactory, ILogger<AppointmentMaintenanceService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                await db.RefreshTokens
                    .Where(t => t.ExpiresAt < DateTime.UtcNow)
                    .ExecuteDeleteAsync(stoppingToken);

                await db.AppointmentSlots
                    .Where(s => s.EndUtc < DateTime.UtcNow && s.Status == SlotStatus.Open)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, SlotStatus.Closed), stoppingToken);
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Сбой в фоновой задаче обслуживания записей");
            }

            await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
        }
    }
}
