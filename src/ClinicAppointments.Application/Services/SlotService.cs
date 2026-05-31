using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.Common.Mapping;
using ClinicAppointments.Application.DTOs.AppointmentSlot;
using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Enums;
using ClinicAppointments.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Application.Services;

public sealed class SlotService
{
    private readonly IClinicDbContext _db;

    public SlotService(IClinicDbContext db) => _db = db;

    public async Task<SlotDto> CreateAsync(CreateSlotDto dto, CancellationToken ct = default)
    {
        var doctor = await _db.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.Id == dto.DoctorId, ct)
            ?? throw new NotFoundException("Врач не найден.");

        var slot = new AppointmentSlot
        {
            Id = Guid.NewGuid(),
            DoctorId = doctor.Id,
            Doctor = doctor,
            StartUtc = DateTime.SpecifyKind(dto.StartUtc, DateTimeKind.Utc),
            EndUtc = DateTime.SpecifyKind(dto.EndUtc, DateTimeKind.Utc),
            Capacity = dto.Capacity,
            FreeSpots = dto.Capacity,
            Status = SlotStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        _db.AppointmentSlots.Add(slot);
        await _db.SaveChangesAsync(ct);
        return slot.ToDto();
    }

    public async Task<List<SlotDto>> GenerateAsync(GenerateSlotsDto dto, CancellationToken ct = default)
    {
        var doctor = await _db.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.Id == dto.DoctorId, ct)
            ?? throw new NotFoundException("Врач не найден.");

        var slots = new List<AppointmentSlot>();
        var current = dto.Date.ToDateTime(dto.WorkStart, DateTimeKind.Utc);
        var endOfDay = dto.Date.ToDateTime(dto.WorkEnd, DateTimeKind.Utc);
        var duration = TimeSpan.FromMinutes(dto.SlotMinutes);

        while (current.Add(duration) <= endOfDay)
        {
            slots.Add(new AppointmentSlot
            {
                Id = Guid.NewGuid(),
                DoctorId = doctor.Id,
                Doctor = doctor,
                StartUtc = current,
                EndUtc = current.Add(duration),
                Capacity = dto.Capacity,
                FreeSpots = dto.Capacity,
                Status = SlotStatus.Open,
                CreatedAt = DateTime.UtcNow
            });
            current = current.Add(duration);
        }

        _db.AppointmentSlots.AddRange(slots);
        await _db.SaveChangesAsync(ct);
        return slots.Select(s => s.ToDto()).ToList();
    }

    public async Task<List<SlotDto>> GetDoctorSlotsAsync(Guid doctorId, DateOnly? date, CancellationToken ct = default)
    {
        var query = _db.AppointmentSlots
            .Include(s => s.Doctor).ThenInclude(d => d.Specialty)
            .Where(s => s.DoctorId == doctorId && s.Status == SlotStatus.Open);

        if (date.HasValue)
        {
            var start = date.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var end = start.AddDays(1);
            query = query.Where(s => s.StartUtc >= start && s.StartUtc < end);
        }

        return await query.OrderBy(s => s.StartUtc).Select(s => s.ToDto()).ToListAsync(ct);
    }

    public async Task<List<SlotDto>> GetMyDoctorSlotsAsync(Guid doctorId, CancellationToken ct = default)
    {
        return await _db.AppointmentSlots
            .Include(s => s.Doctor).ThenInclude(d => d.Specialty)
            .Where(s => s.DoctorId == doctorId)
            .OrderByDescending(s => s.StartUtc)
            .Select(s => s.ToDto())
            .ToListAsync(ct);
    }

    public async Task CloseAsync(Guid slotId, CancellationToken ct = default)
    {
        var slot = await _db.AppointmentSlots.FindAsync(new object[] { slotId }, ct)
            ?? throw new NotFoundException("Слот не найден.");

        slot.Status = SlotStatus.Closed;
        await _db.SaveChangesAsync(ct);
    }
}
