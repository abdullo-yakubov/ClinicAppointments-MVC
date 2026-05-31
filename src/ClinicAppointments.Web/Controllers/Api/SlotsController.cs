using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.DTOs.AppointmentSlot;
using ClinicAppointments.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers.Api;

[ApiController]
[Route("api/v1/slots")]
public sealed class SlotsController : ControllerBase
{
    private readonly SlotService _slotService;
    private readonly ICurrentUser _currentUser;

    public SlotsController(SlotService slotService, ICurrentUser currentUser)
    {
        _slotService = slotService;
        _currentUser = currentUser;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SlotDto>> Create([FromBody] CreateSlotDto dto, CancellationToken ct)
        => Ok(await _slotService.CreateAsync(dto, ct));

    [HttpPost("generate")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<SlotDto>>> Generate([FromBody] GenerateSlotsDto dto, CancellationToken ct)
        => Ok(await _slotService.GenerateAsync(dto, ct));

    [HttpPatch("{id:guid}/close")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Close(Guid id, CancellationToken ct)
    {
        await _slotService.CloseAsync(id, ct);
        return NoContent();
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Doctor")]
    public async Task<ActionResult<List<SlotDto>>> GetMine(CancellationToken ct)
    {
        var doctorId = _currentUser.DoctorId
            ?? throw new UnauthorizedAccessException("DoctorId не найден в токене.");
        return Ok(await _slotService.GetMyDoctorSlotsAsync(doctorId, ct));
    }
}
