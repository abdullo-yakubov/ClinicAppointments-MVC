using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.DTOs.Statistics;
using ClinicAppointments.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers.Api;

[ApiController]
[Route("api/v1/statistics")]
[Authorize(Roles = "Admin")]
public sealed class StatisticsController : ControllerBase
{
    private readonly StatisticsService _statisticsService;
    private readonly ICacheService _cache;

    public StatisticsController(StatisticsService statisticsService, ICacheService cache)
    {
        _statisticsService = statisticsService;
        _cache = cache;
    }

    [HttpGet]
    public async Task<ActionResult<StatisticsDto>> Get(CancellationToken ct)
    {
        var cached = await _cache.GetAsync<StatisticsDto>("statistics");
        if (cached is not null) return Ok(cached);

        var stats = await _statisticsService.GetAsync(ct);
        await _cache.SetAsync("statistics", stats, TimeSpan.FromMinutes(5));
        return Ok(stats);
    }
}
