namespace ClinicAppointments.Application.DTOs.AppointmentSlot;

public sealed record SlotDto(Guid Id, Guid DoctorId, string DoctorName, string SpecialtyName, DateTime StartUtc, DateTime EndUtc, int Capacity, int FreeSpots, string Status);
