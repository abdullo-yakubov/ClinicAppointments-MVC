namespace ClinicAppointments.Domain.Entities;

public class Doctor
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
    public string? RoomNumber { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid SpecialtyId { get; set; }
    public Specialty Specialty { get; set; } = null!;

    public ICollection<AppointmentSlot> Slots { get; set; } = new List<AppointmentSlot>();
}
