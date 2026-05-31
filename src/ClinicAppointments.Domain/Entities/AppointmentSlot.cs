using ClinicAppointments.Domain.Enums;

namespace ClinicAppointments.Domain.Entities;

public class AppointmentSlot
{
    public Guid Id { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public int Capacity { get; set; }
    public int FreeSpots { get; set; }
    public SlotStatus Status { get; set; }
    public uint RowVersion { get; set; }
    public DateTime CreatedAt { get; set; }

    public Guid DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
