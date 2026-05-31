using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.DTOs.Appointment;
using ClinicAppointments.Application.DTOs.AppointmentSlot;
using ClinicAppointments.Application.DTOs.Doctor;
using ClinicAppointments.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers.Api;

[ApiController]
[Route("api/v1/doctors")]
public sealed class DoctorsController : ControllerBase
{
    private readonly DoctorService _doctorService;
    private readonly SlotService _slotService;
    private readonly AppointmentService _appointmentService;

    public DoctorsController(DoctorService doctorService, SlotService slotService, AppointmentService appointmentService)
    {
        _doctorService = doctorService;
        _slotService = slotService;
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetList([FromQuery] string? search, [FromQuery] Guid? specialtyId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        => Ok(await _doctorService.GetListAsync(search, specialtyId, page, pageSize, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DoctorDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _doctorService.GetByIdAsync(id, ct));

    [HttpGet("{id:guid}/slots")]
    public async Task<ActionResult<List<SlotDto>>> GetSlots(Guid id, [FromQuery] DateOnly? date, CancellationToken ct)
        => Ok(await _slotService.GetDoctorSlotsAsync(id, date, ct));

    [HttpGet("{id:guid}/appointments")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<AppointmentDto>>> GetAppointments(Guid id, CancellationToken ct)
        => Ok(await _appointmentService.GetDoctorAppointmentsAsync(id, null, ct));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorDto>> Create([FromBody] CreateDoctorDto dto, CancellationToken ct)
        => CreatedAtAction(nameof(GetById), new { id = (object)"new" }, await _doctorService.CreateAsync(dto, ct));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DoctorDto>> Update(Guid id, [FromBody] UpdateDoctorDto dto, CancellationToken ct)
        => Ok(await _doctorService.UpdateAsync(id, dto, ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _doctorService.DeleteAsync(id, ct);
        return NoContent();
    }
}
