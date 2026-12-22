using ClinicAppointments.Application.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin,Doctor")]
public sealed class StatisticsController : Controller
{
    private readonly StatisticsService _statisticsService;

    public StatisticsController(StatisticsService statisticsService) => _statisticsService = statisticsService;

    public async Task<IActionResult> Index()
    {
        var stats = await _statisticsService.GetAsync();
        return View(stats);
    }
}
