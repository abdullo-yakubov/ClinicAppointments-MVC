namespace ClinicAppointments.Application.DTOs.Appointment;

public sealed record MyAppointmentDto(Guid Id, DateTime StartUtc, string DoctorName, string SpecialtyName, string? ServiceName, string Status);
