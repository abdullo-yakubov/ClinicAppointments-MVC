using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.DTOs.Appointment;
using ClinicAppointments.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers.Api;

[ApiController]
[Route("api/v1/appointments")]
public sealed class AppointmentsController : ControllerBase
{
    private readonly AppointmentService _appointmentService;
    private readonly ICurrentUser _currentUser;

    public AppointmentsController(AppointmentService appointmentService, ICurrentUser currentUser)
    {
        _appointmentService = appointmentService;
        _currentUser = currentUser;
    }

    [HttpPost]
    [Authorize(Roles = "Patient")]
    public async Task<ActionResult<AppointmentDto>> Book([FromBody] BookAppointmentDto dto, CancellationToken ct)
    {
        var patientId = _currentUser.UserId!.Value;
        return Ok(await _appointmentService.BookAsync(patientId, dto, ct));
    }

    [HttpGet("my")]
    [Authorize(Roles = "Patient")]
    public async Task<ActionResult<List<AppointmentDto>>> GetMy(CancellationToken ct)
    {
        var patientId = _currentUser.UserId!.Value;
        return Ok(await _appointmentService.GetMyAppointmentsAsync(patientId, ct));
    }

    [HttpPatch("{id:guid}/cancel")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelAppointmentDto dto, CancellationToken ct)
    {
        var patientId = _currentUser.UserId!.Value;
        await _appointmentService.CancelAsync(patientId, id, dto.Reason, ct);
        return NoContent();
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<List<AppointmentDto>>> GetDoctorMine([FromQuery] DateOnly? date, CancellationToken ct)
    {
        var doctorId = _currentUser.DoctorId!.Value;
        return Ok(await _appointmentService.GetDoctorAppointmentsAsync(doctorId, date, ct));
    }

    [HttpPatch("{id:guid}/complete")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Complete(Guid id, [FromBody] CompleteAppointmentDto dto, CancellationToken ct)
    {
        var doctorId = _currentUser.DoctorId!.Value;
        await _appointmentService.CompleteAsync(doctorId, id, dto.VisitNotes, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/no-show")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> NoShow(Guid id, CancellationToken ct)
    {
        var doctorId = _currentUser.DoctorId!.Value;
        await _appointmentService.NoShowAsync(doctorId, id, ct);
        return NoContent();
    }

    [HttpGet("all")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<AppointmentDto>>> GetAll(CancellationToken ct)
        => Ok(await _appointmentService.GetAllAsync(ct));
}
