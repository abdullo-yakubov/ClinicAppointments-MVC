namespace ClinicAppointments.Application.DTOs.Statistics;

public sealed record StatisticsDto(int TotalAppointments, int TotalPatients, int ActiveDoctors, int TodayCount, IReadOnlyList<StatusCountDto> ByStatus, IReadOnlyList<BusyDoctorDto> BusiestDoctors, IReadOnlyList<SpecialtyStatDto> BySpecialty);
