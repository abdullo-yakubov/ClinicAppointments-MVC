namespace ClinicAppointments.Domain.Entities;

public class Specialty
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public ICollection<MedicalService> Services { get; set; } = new List<MedicalService>();
}
