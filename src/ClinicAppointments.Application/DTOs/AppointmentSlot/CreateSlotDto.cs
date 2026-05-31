namespace ClinicAppointments.Application.DTOs.AppointmentSlot;

public sealed record CreateSlotDto(Guid DoctorId, DateTime StartUtc, DateTime EndUtc, int Capacity);
