using ClinicAppointments.Domain.Enums;

namespace ClinicAppointments.Domain.Entities;

public class Appointment
{
    public Guid Id { get; set; }
    public AppointmentStatus Status { get; set; }
    public DateTime BookedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? ReasonForVisit { get; set; }
    public string? VisitNotes { get; set; }
    public string? CancellationReason { get; set; }

    public Guid SlotId { get; set; }
    public AppointmentSlot Slot { get; set; } = null!;

    public Guid PatientId { get; set; }
    public AppUser Patient { get; set; } = null!;

    public Guid? ServiceId { get; set; }
    public MedicalService? Service { get; set; }
}
