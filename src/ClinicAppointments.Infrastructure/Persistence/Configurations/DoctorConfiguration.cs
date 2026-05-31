using ClinicAppointments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicAppointments.Infrastructure.Persistence.Configurations;

public sealed class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.FullName).IsRequired().HasMaxLength(150);
        builder.Property(d => d.Bio).HasMaxLength(1000);
        builder.Property(d => d.PhotoUrl).HasMaxLength(500);
        builder.Property(d => d.RoomNumber).HasMaxLength(50);

        builder.HasIndex(d => d.SpecialtyId);

        builder.HasMany(d => d.Slots)
            .WithOne(s => s.Doctor)
            .HasForeignKey(s => s.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
