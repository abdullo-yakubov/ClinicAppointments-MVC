using ClinicAppointments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicAppointments.Infrastructure.Persistence.Configurations;

public sealed class AppointmentSlotConfiguration : IEntityTypeConfiguration<AppointmentSlot>
{
    public void Configure(EntityTypeBuilder<AppointmentSlot> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.StartUtc).IsRequired();
        builder.Property(s => s.EndUtc).IsRequired();
        builder.Property(s => s.Capacity).IsRequired();
        builder.Property(s => s.FreeSpots).IsRequired();
        builder.Property(s => s.CreatedAt).IsRequired();
        builder.Property(s => s.RowVersion).IsRowVersion();

        builder.HasIndex(s => s.DoctorId);
        builder.HasIndex(s => new { s.DoctorId, s.StartUtc });
        builder.HasIndex(s => s.Status);

        builder.ToTable(t => t.HasCheckConstraint("CK_Slot_FreeSpots", "\"FreeSpots\" >= 0"));

        builder.HasMany(s => s.Appointments)
            .WithOne(a => a.Slot)
            .HasForeignKey(a => a.SlotId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
