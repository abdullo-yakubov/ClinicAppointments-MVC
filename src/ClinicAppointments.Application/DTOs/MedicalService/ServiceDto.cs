namespace ClinicAppointments.Application.DTOs.MedicalService;

public sealed record ServiceDto(Guid Id, string Name, int DurationMinutes, decimal Price, string SpecialtyName, bool IsActive);
