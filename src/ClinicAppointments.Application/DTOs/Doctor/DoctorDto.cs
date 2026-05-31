namespace ClinicAppointments.Application.DTOs.Doctor;

public sealed record DoctorDto(Guid Id, string FullName, string? Bio, string? PhotoUrl, string? RoomNumber, string SpecialtyName, bool IsActive);
