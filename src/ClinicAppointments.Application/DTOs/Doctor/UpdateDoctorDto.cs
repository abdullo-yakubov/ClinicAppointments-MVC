namespace ClinicAppointments.Application.DTOs.Doctor;

public sealed record UpdateDoctorDto(string FullName, string? Bio, string? PhotoUrl, string? RoomNumber, Guid SpecialtyId, bool IsActive);
