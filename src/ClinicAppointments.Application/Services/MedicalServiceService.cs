using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.Common.Mapping;
using ClinicAppointments.Application.DTOs.MedicalService;
using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Application.Services;

public sealed class MedicalServiceService
{
    private readonly IClinicDbContext _db;

    public MedicalServiceService(IClinicDbContext db) => _db = db;

    public async Task<List<ServiceDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.MedicalServices
            .Include(s => s.Specialty)
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => s.ToDto())
            .ToListAsync(ct);
    }

    public async Task<ServiceDto> CreateAsync(CreateServiceDto dto, CancellationToken ct = default)
    {
        var specialty = await _db.Specialties.FindAsync(new object[] { dto.SpecialtyId }, ct)
            ?? throw new NotFoundException("Специальность не найдена.");

        var service = new MedicalService
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            DurationMinutes = dto.DurationMinutes,
            Price = dto.Price,
            SpecialtyId = specialty.Id,
            Specialty = specialty,
            IsActive = true
        };

        _db.MedicalServices.Add(service);
        await _db.SaveChangesAsync(ct);
        return service.ToDto();
    }

    public async Task<ServiceDto> UpdateAsync(Guid id, CreateServiceDto dto, CancellationToken ct = default)
    {
        var service = await _db.MedicalServices
            .Include(s => s.Specialty)
            .FirstOrDefaultAsync(s => s.Id == id, ct)
            ?? throw new NotFoundException("Услуга не найдена.");

        var specialty = await _db.Specialties.FindAsync(new object[] { dto.SpecialtyId }, ct)
            ?? throw new NotFoundException("Специальность не найдена.");

        service.Name = dto.Name;
        service.DurationMinutes = dto.DurationMinutes;
        service.Price = dto.Price;
        service.SpecialtyId = specialty.Id;
        service.Specialty = specialty;
        await _db.SaveChangesAsync(ct);
        return service.ToDto();
    }
}
