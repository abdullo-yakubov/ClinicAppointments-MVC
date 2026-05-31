using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.Common.Mapping;
using ClinicAppointments.Application.DTOs.Appointment;
using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Enums;
using ClinicAppointments.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Application.Services;

public sealed class AppointmentService
{
    private readonly IClinicDbContext _db;
    private const int BookingLeadMinutes = 30;
    private const int CancellationWindowHours = 2;

    private static readonly Dictionary<AppointmentStatus, AppointmentStatus[]> Allowed = new()
    {
        [AppointmentStatus.Booked]    = [AppointmentStatus.Completed, AppointmentStatus.Cancelled, AppointmentStatus.NoShow],
        [AppointmentStatus.Completed] = [],
        [AppointmentStatus.Cancelled] = [],
        [AppointmentStatus.NoShow]    = []
    };

    public AppointmentService(IClinicDbContext db) => _db = db;

    public async Task<AppointmentDto> BookAsync(Guid patientId, BookAppointmentDto dto, CancellationToken ct = default)
    {
        var slot = await _db.AppointmentSlots
            .Include(s => s.Doctor).ThenInclude(d => d.Specialty)
            .FirstOrDefaultAsync(s => s.Id == dto.SlotId, ct)
            ?? throw new NotFoundException("Слот не найден.");

        if (slot.Status != SlotStatus.Open)
            throw new DomainException("Слот недоступен для записи.");

        if (slot.StartUtc <= DateTime.UtcNow.AddMinutes(BookingLeadMinutes))
            throw new DomainException("Нельзя записаться на слот, который уже начался или вот-вот начнётся.");

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            int affected = await _db.AppointmentSlots
                .Where(s => s.Id == dto.SlotId && s.FreeSpots > 0 && s.Status == SlotStatus.Open)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.FreeSpots, x => x.FreeSpots - 1), ct);

            if (affected == 0)
                throw new DomainException("Свободных мест в этом слоте нет.");

            await _db.AppointmentSlots
                .Where(s => s.Id == dto.SlotId && s.FreeSpots == 0)
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, SlotStatus.FullyBooked), ct);

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientId = patientId,
                SlotId = dto.SlotId,
                ServiceId = dto.ServiceId,
                ReasonForVisit = dto.ReasonForVisit,
                Status = AppointmentStatus.Booked,
                BookedAt = DateTime.UtcNow
            };

            _db.Appointments.Add(appointment);
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            var full = await _db.Appointments
                .Include(a => a.Slot).ThenInclude(s => s.Doctor).ThenInclude(d => d.Specialty)
                .Include(a => a.Service)
                .FirstAsync(a => a.Id == appointment.Id, ct);

            return full.ToDto();
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            await tx.RollbackAsync(ct);
            throw new DomainException("Вы уже записаны на этот слот.");
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<List<AppointmentDto>> GetMyAppointmentsAsync(Guid patientId, CancellationToken ct = default)
    {
        return await _db.Appointments
            .Include(a => a.Slot).ThenInclude(s => s.Doctor).ThenInclude(d => d.Specialty)
            .Include(a => a.Service)
            .Include(a => a.Patient)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.Slot.StartUtc)
            .Select(a => a.ToDto())
            .ToListAsync(ct);
    }

    public async Task CancelAsync(Guid patientId, Guid appointmentId, string? reason, CancellationToken ct = default)
    {
        var appt = await _db.Appointments
            .Include(a => a.Slot)
            .FirstOrDefaultAsync(a => a.Id == appointmentId, ct)
            ?? throw new NotFoundException("Запись не найдена.");

        if (appt.PatientId != patientId)
            throw new ForbiddenException("Это не ваша запись.");

        EnsureTransition(appt.Status, AppointmentStatus.Cancelled);

        if (appt.Slot.StartUtc - DateTime.UtcNow < TimeSpan.FromHours(CancellationWindowHours))
            throw new DomainException($"Отмена возможна не позднее чем за {CancellationWindowHours} ч до приёма.");

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            appt.Status = AppointmentStatus.Cancelled;
            appt.CancelledAt = DateTime.UtcNow;
            appt.CancellationReason = reason;

            await _db.AppointmentSlots
                .Where(s => s.Id == appt.SlotId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.FreeSpots, x => x.FreeSpots + 1)
                    .SetProperty(x => x.Status, SlotStatus.Open), ct);

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task CompleteAsync(Guid doctorId, Guid appointmentId, string? visitNotes, CancellationToken ct = default)
    {
        var appt = await _db.Appointments
            .Include(a => a.Slot)
            .FirstOrDefaultAsync(a => a.Id == appointmentId, ct)
            ?? throw new NotFoundException("Запись не найдена.");

        if (appt.Slot.DoctorId != doctorId)
            throw new ForbiddenException("Это не ваш приём.");

        EnsureTransition(appt.Status, AppointmentStatus.Completed);

        appt.Status = AppointmentStatus.Completed;
        appt.CompletedAt = DateTime.UtcNow;
        appt.VisitNotes = visitNotes;
        await _db.SaveChangesAsync(ct);
    }

    public async Task NoShowAsync(Guid doctorId, Guid appointmentId, CancellationToken ct = default)
    {
        var appt = await _db.Appointments
            .Include(a => a.Slot)
            .FirstOrDefaultAsync(a => a.Id == appointmentId, ct)
            ?? throw new NotFoundException("Запись не найдена.");

        if (appt.Slot.DoctorId != doctorId)
            throw new ForbiddenException("Это не ваш приём.");

        EnsureTransition(appt.Status, AppointmentStatus.NoShow);

        appt.Status = AppointmentStatus.NoShow;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<List<AppointmentDto>> GetDoctorAppointmentsAsync(Guid doctorId, DateOnly? date, CancellationToken ct = default)
    {
        var query = _db.Appointments
            .Include(a => a.Slot).ThenInclude(s => s.Doctor).ThenInclude(d => d.Specialty)
            .Include(a => a.Service)
            .Where(a => a.Slot.DoctorId == doctorId);

        if (date.HasValue)
        {
            var start = date.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var end = start.AddDays(1);
            query = query.Where(a => a.Slot.StartUtc >= start && a.Slot.StartUtc < end);
        }

        return await query.OrderBy(a => a.Slot.StartUtc).Select(a => a.ToDto()).ToListAsync(ct);
    }

    public async Task<List<AppointmentDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Appointments
            .Include(a => a.Slot).ThenInclude(s => s.Doctor).ThenInclude(d => d.Specialty)
            .Include(a => a.Service)
            .Include(a => a.Patient)
            .OrderByDescending(a => a.BookedAt)
            .Select(a => a.ToDto())
            .ToListAsync(ct);
    }

    public async Task AdminSetStatusAsync(Guid appointmentId, string status, CancellationToken ct = default)
    {
        var appt = await _db.Appointments
            .Include(a => a.Slot)
            .FirstOrDefaultAsync(a => a.Id == appointmentId, ct)
            ?? throw new NotFoundException("Запись не найдена.");

        if (!Enum.TryParse<AppointmentStatus>(status, true, out var newStatus))
            throw new DomainException("Неверный статус.");

        if (newStatus == AppointmentStatus.Cancelled && appt.Status == AppointmentStatus.Booked)
        {
            await _db.AppointmentSlots
                .Where(s => s.Id == appt.SlotId)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.FreeSpots, x => x.FreeSpots + 1)
                    .SetProperty(x => x.Status, SlotStatus.Open), ct);
            appt.CancelledAt = DateTime.UtcNow;
        }

        appt.Status = newStatus;
        if (newStatus == AppointmentStatus.Completed)
            appt.CompletedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
    }

    private static void EnsureTransition(AppointmentStatus current, AppointmentStatus next)
    {
        if (!Allowed[current].Contains(next))
            throw new DomainException($"Недопустимый переход статуса: {current} → {next}.");
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
        => ex.InnerException?.Message.Contains("duplicate key") == true
        || ex.InnerException?.Message.Contains("unique") == true;
}
