using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.Common.Mapping;
using ClinicAppointments.Application.DTOs.Specialty;
using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Application.Services;

public sealed class SpecialtyService
{
    private readonly IClinicDbContext _db;

    public SpecialtyService(IClinicDbContext db) => _db = db;

    public async Task<List<SpecialtyDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.Specialties
            .Include(s => s.Doctors)
            .OrderBy(s => s.Name)
            .Select(s => s.ToDto())
            .ToListAsync(ct);
    }

    public async Task<SpecialtyDto> CreateAsync(CreateSpecialtyDto dto, CancellationToken ct = default)
    {
        var specialty = new Specialty
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description
        };

        _db.Specialties.Add(specialty);
        await _db.SaveChangesAsync(ct);
        specialty.Doctors = new List<Doctor>();
        return specialty.ToDto();
    }

    public async Task<SpecialtyDto> UpdateAsync(Guid id, CreateSpecialtyDto dto, CancellationToken ct = default)
    {
        var specialty = await _db.Specialties
            .Include(s => s.Doctors)
            .FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException("Специальность не найдена.");

        specialty.Name = dto.Name;
        specialty.Description = dto.Description;
        await _db.SaveChangesAsync(ct);
        return specialty.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var specialty = await _db.Specialties
            .Include(s => s.Doctors)
            .FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException("Специальность не найдена.");

        if (specialty.Doctors.Any(d => d.IsActive))
            throw new DomainException("Нельзя удалить специальность, к которой прикреплены активные врачи.");

        _db.Specialties.Remove(specialty);
        await _db.SaveChangesAsync(ct);
    }
}
