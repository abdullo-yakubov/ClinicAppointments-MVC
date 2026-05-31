using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.Common.Mapping;
using ClinicAppointments.Application.Common.Models;
using ClinicAppointments.Application.DTOs.Doctor;
using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Application.Services;

public sealed class DoctorService
{
    private readonly IClinicDbContext _db;

    public DoctorService(IClinicDbContext db) => _db = db;

    public async Task<PagedList<DoctorDto>> GetListAsync(string? search, Guid? specialtyId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _db.Doctors
            .Include(d => d.Specialty)
            .Where(d => d.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.FullName.ToLower().Contains(search.ToLower()));

        if (specialtyId.HasValue)
            query = query.Where(d => d.SpecialtyId == specialtyId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(d => d.FullName).ThenBy(d => d.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(d => d.ToDto())
            .ToListAsync(ct);

        return new PagedList<DoctorDto>(items, page, pageSize, total);
    }

    public async Task<DoctorDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var doctor = await _db.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new NotFoundException("Врач не найден.");
        return doctor.ToDto();
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        var specialty = await _db.Specialties.FindAsync(new object[] { dto.SpecialtyId }, ct)
            ?? throw new NotFoundException("Специальность не найдена.");

        var doctor = new Doctor
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Bio = dto.Bio,
            PhotoUrl = dto.PhotoUrl,
            RoomNumber = dto.RoomNumber,
            SpecialtyId = specialty.Id,
            Specialty = specialty,
            IsActive = true
        };

        _db.Doctors.Add(doctor);
        await _db.SaveChangesAsync(ct);
        return doctor.ToDto();
    }

    public async Task<DoctorDto> UpdateAsync(Guid id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await _db.Doctors
            .Include(d => d.Specialty)
            .FirstOrDefaultAsync(d => d.Id == id, ct)
            ?? throw new NotFoundException("Врач не найден.");

        doctor.FullName = dto.FullName;
        doctor.Bio = dto.Bio;
        doctor.PhotoUrl = dto.PhotoUrl;
        doctor.RoomNumber = dto.RoomNumber;

        if (dto.SpecialtyId != doctor.SpecialtyId)
        {
            var specialty = await _db.Specialties.FindAsync(new object[] { dto.SpecialtyId }, ct)
                ?? throw new NotFoundException("Специальность не найдена.");
            doctor.SpecialtyId = specialty.Id;
            doctor.Specialty = specialty;
        }

        await _db.SaveChangesAsync(ct);
        return doctor.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var doctor = await _db.Doctors.FindAsync(new object[] { id }, ct)
            ?? throw new NotFoundException("Врач не найден.");

        bool hasHistory = await _db.Appointments.AnyAsync(a => a.Slot.DoctorId == id, ct);
        if (hasHistory)
            doctor.IsActive = false;
        else
            _db.Doctors.Remove(doctor);

        await _db.SaveChangesAsync(ct);
    }
}
