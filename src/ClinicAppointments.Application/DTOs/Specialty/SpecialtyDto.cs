namespace ClinicAppointments.Application.DTOs.Specialty;

public sealed record SpecialtyDto(Guid Id, string Name, string? Description, int DoctorsCount);
