using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.DTOs.Statistics;
using ClinicAppointments.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Application.Services;

public sealed class StatisticsService
{
    private readonly IClinicDbContext _db;

    public StatisticsService(IClinicDbContext db) => _db = db;

    public async Task<StatisticsDto> GetAsync(CancellationToken ct = default)
    {
        var totalAppointments = await _db.Appointments
            .CountAsync(a => a.Status != AppointmentStatus.Cancelled, ct);

        var totalPatients = await _db.Appointments
            .Where(a => a.Status != AppointmentStatus.Cancelled)
            .Select(a => a.PatientId).Distinct().CountAsync(ct);

        var activeDoctors = await _db.Doctors.CountAsync(d => d.IsActive, ct);

        var todayStart = DateTime.UtcNow.Date;
        var todayEnd = todayStart.AddDays(1);
        var todayCount = await _db.Appointments
            .CountAsync(a => a.Slot.StartUtc >= todayStart && a.Slot.StartUtc < todayEnd
                          && a.Status != AppointmentStatus.Cancelled, ct);

        var byStatus = await _db.Appointments
            .GroupBy(a => a.Status)
            .Select(g => new StatusCountDto(g.Key.ToString(), g.Count()))
            .ToListAsync(ct);

        var busiest = await _db.Appointments
            .Where(a => a.Status != AppointmentStatus.Cancelled)
            .GroupBy(a => new { a.Slot.DoctorId, a.Slot.Doctor.FullName })
            .Select(g => new BusyDoctorDto(g.Key.DoctorId, g.Key.FullName, g.Count()))
            .OrderByDescending(d => d.AppointmentsCount)
            .Take(5)
            .ToListAsync(ct);

        var bySpecialty = await _db.Appointments
            .Where(a => a.Status != AppointmentStatus.Cancelled)
            .GroupBy(a => a.Slot.Doctor.Specialty.Name)
            .Select(g => new SpecialtyStatDto(g.Key, g.Select(x => x.PatientId).Distinct().Count()))
            .ToListAsync(ct);

        return new StatisticsDto(totalAppointments, totalPatients, activeDoctors, todayCount, byStatus, busiest, bySpecialty);
    }
}
