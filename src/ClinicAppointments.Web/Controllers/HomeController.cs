using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers;

public sealed class HomeController : Controller
{
    public IActionResult Index() => View();
}
