using ClinicAppointments.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicAppointments.Infrastructure.Persistence.Configurations;

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Status).IsRequired();
        builder.Property(a => a.BookedAt).IsRequired();
        builder.Property(a => a.ReasonForVisit).HasMaxLength(1000);
        builder.Property(a => a.VisitNotes).HasMaxLength(2000);
        builder.Property(a => a.CancellationReason).HasMaxLength(500);

        builder.HasIndex(a => a.PatientId);
        builder.HasIndex(a => a.SlotId);
        builder.HasIndex(a => new { a.SlotId, a.PatientId })
            .IsUnique()
            .HasFilter("\"Status\" = 0");

        builder.HasIndex(a => a.ServiceId);
    }
}
