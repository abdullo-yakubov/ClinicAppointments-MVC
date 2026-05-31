namespace ClinicAppointments.Application.DTOs.MedicalService;

public sealed record CreateServiceDto(string Name, int DurationMinutes, decimal Price, Guid SpecialtyId);
