namespace ClinicAppointments.Application.DTOs.Appointment;

public sealed record AppointmentDto(Guid Id, Guid SlotId, DateTime StartUtc, DateTime EndUtc, string DoctorName, string SpecialtyName, string? ServiceName, string Status, string? ReasonForVisit, DateTime BookedAt, DateTime? CompletedAt, string? PatientName);
