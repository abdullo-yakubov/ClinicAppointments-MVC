namespace ClinicAppointments.Application.Common.Interfaces;

public interface ICurrentUser
{
    Guid? UserId { get; }
    string? Role { get; }
    Guid? DoctorId { get; }
    bool IsAuthenticated { get; }
}
