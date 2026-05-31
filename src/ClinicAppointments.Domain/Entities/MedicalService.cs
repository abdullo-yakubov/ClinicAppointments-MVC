namespace ClinicAppointments.Domain.Entities;

public class MedicalService
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid SpecialtyId { get; set; }
    public Specialty Specialty { get; set; } = null!;
}
