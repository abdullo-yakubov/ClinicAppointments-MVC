namespace ClinicAppointments.Infrastructure.Auth;

public sealed class JwtSettings
{
    public string Key { get; set; } = null!;
    public string Issuer { get; set; } = null!;
    public string Audience { get; set; } = null!;
    public int AccessMinutes { get; set; } = 15;
    public int RefreshDays { get; set; } = 7;
}
