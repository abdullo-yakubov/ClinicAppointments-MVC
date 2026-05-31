using ClinicAppointments.Domain.Entities;

namespace ClinicAppointments.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(AppUser user);
    (string Raw, RefreshToken Entity) GenerateRefreshToken(Guid userId, int refreshDays = 7);
    string HashToken(string token);
}
