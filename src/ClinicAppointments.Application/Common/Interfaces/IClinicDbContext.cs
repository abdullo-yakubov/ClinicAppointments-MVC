using ClinicAppointments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ClinicAppointments.Application.Common.Interfaces;

public interface IClinicDbContext
{
    DbSet<AppUser> Users { get; }
    DbSet<Specialty> Specialties { get; }
    DbSet<Doctor> Doctors { get; }
    DbSet<MedicalService> MedicalServices { get; }
    DbSet<AppointmentSlot> AppointmentSlots { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<RefreshToken> RefreshTokens { get; }

    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
