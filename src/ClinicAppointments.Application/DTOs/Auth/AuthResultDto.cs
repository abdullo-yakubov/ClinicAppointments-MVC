namespace ClinicAppointments.Application.DTOs.Auth;

public sealed record AuthResultDto(string Token, string RefreshToken, string Role, string FullName, DateTime ExpiresAt);
