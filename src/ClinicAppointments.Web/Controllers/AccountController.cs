using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ClinicAppointments.Application.DTOs.Auth;
using ClinicAppointments.Application.Services;
using ClinicAppointments.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers;

public sealed class AccountController : Controller
{
    private readonly AuthService _authService;

    public AccountController(AuthService authService) => _authService = authService;

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        try
        {
            var result = await _authService.LoginAsync(new LoginDto(vm.Email, vm.Password));
            await SignInWithCookieAsync(result, vm.RememberMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(vm);
        }
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        try
        {
            var result = await _authService.RegisterAsync(new RegisterDto(vm.Email, vm.Password, vm.FullName, vm.Phone));
            await SignInWithCookieAsync(result, false);
            TempData["ToastSuccess"] = $"Добро пожаловать, {result.FullName}!";
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(vm);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    private async Task SignInWithCookieAsync(AuthResultDto result, bool rememberMe)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(result.Token);

        var userId = jwt.Claims.FirstOrDefault(c =>
            c.Type == ClaimTypes.NameIdentifier || c.Type == JwtRegisteredClaimNames.Sub)?.Value ?? "";

        var email = jwt.Claims.FirstOrDefault(c =>
            c.Type == ClaimTypes.Email || c.Type == JwtRegisteredClaimNames.Email)?.Value ?? result.Token;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, result.FullName),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Role, result.Role)
        };

        var doctorId = jwt.Claims.FirstOrDefault(c => c.Type == "doctorId")?.Value;
        if (doctorId is not null)
            claims.Add(new Claim("doctorId", doctorId));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var props = new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(rememberMe ? 14 : 1)
        };

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);
    }
}
