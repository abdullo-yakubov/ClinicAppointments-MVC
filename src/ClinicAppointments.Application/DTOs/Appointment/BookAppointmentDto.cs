namespace ClinicAppointments.Application.DTOs.Appointment;

public sealed record BookAppointmentDto(Guid SlotId, Guid? ServiceId, string? ReasonForVisit);
