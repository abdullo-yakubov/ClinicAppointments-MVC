using ClinicAppointments.Application.DTOs.MedicalService;
using ClinicAppointments.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers.Api;

[ApiController]
[Route("api/v1/services")]
public sealed class ServicesController : ControllerBase
{
    private readonly MedicalServiceService _serviceService;

    public ServicesController(MedicalServiceService serviceService) => _serviceService = serviceService;

    [HttpGet]
    public async Task<ActionResult<List<ServiceDto>>> GetAll(CancellationToken ct)
        => Ok(await _serviceService.GetAllAsync(ct));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ServiceDto>> Create([FromBody] CreateServiceDto dto, CancellationToken ct)
        => CreatedAtAction(nameof(GetAll), await _serviceService.CreateAsync(dto, ct));

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ServiceDto>> Update(Guid id, [FromBody] CreateServiceDto dto, CancellationToken ct)
        => Ok(await _serviceService.UpdateAsync(id, dto, ct));
}
