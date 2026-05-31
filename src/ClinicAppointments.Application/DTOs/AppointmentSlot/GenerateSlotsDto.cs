namespace ClinicAppointments.Application.DTOs.AppointmentSlot;

public sealed record GenerateSlotsDto(Guid DoctorId, DateOnly Date, TimeOnly WorkStart, TimeOnly WorkEnd, int SlotMinutes, int Capacity);
