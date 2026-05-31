namespace ClinicAppointments.Application.DTOs.Doctor;

public sealed record CreateDoctorDto(string FullName, string? Bio, string? PhotoUrl, string? RoomNumber, Guid SpecialtyId);
