using System.Security.Claims;
using ClinicAppointments.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ClinicAppointments.Infrastructure.Auth;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    private ClaimsPrincipal? User => _accessor.HttpContext?.User;

    public Guid? UserId => Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public string? Role => User?.FindFirstValue(ClaimTypes.Role);

    public Guid? DoctorId => Guid.TryParse(User?.FindFirstValue("doctorId"), out var id) ? id : null;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;
}
