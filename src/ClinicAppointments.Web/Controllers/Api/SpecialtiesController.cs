using ClinicAppointments.Application.DTOs.Specialty;
using ClinicAppointments.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers.Api;

[ApiController]
[Route("api/v1/specialties")]
public sealed class SpecialtiesController : ControllerBase
{
    private readonly SpecialtyService _specialtyService;

    public SpecialtiesController(SpecialtyService specialtyService) => _specialtyService = specialtyService;

    [HttpGet]
    public async Task<ActionResult<List<SpecialtyDto>>> GetAll(CancellationToken ct)
        => Ok(await _specialtyService.GetAllAsync(ct));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SpecialtyDto>> Create([FromBody] CreateSpecialtyDto dto, CancellationToken ct)
        => CreatedAtAction(nameof(GetAll), await _specialtyService.CreateAsync(dto, ct));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SpecialtyDto>> Update(Guid id, [FromBody] CreateSpecialtyDto dto, CancellationToken ct)
        => Ok(await _specialtyService.UpdateAsync(id, dto, ct));
}
