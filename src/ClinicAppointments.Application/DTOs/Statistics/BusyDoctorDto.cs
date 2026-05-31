namespace ClinicAppointments.Application.DTOs.Statistics;

public sealed record BusyDoctorDto(Guid DoctorId, string DoctorName, int AppointmentsCount);
