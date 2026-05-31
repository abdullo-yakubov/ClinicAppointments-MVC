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
        if (!ModelState.IsValid) return View(vm);

        try
        {
            var result = await _authService.LoginAsync(new LoginDto(vm.Email, vm.Password));
            await SignInWithCookieAsync(result, vm.RememberMe);
            return RedirectToLocal(returnUrl);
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
            var result = await _authService.RegisterAsync(
                new RegisterDto(vm.Email, vm.Password, vm.FullName, vm.Phone));
            await SignInWithCookieAsync(result, false);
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

    private async Task SignInWithCookieAsync(AuthResultDto result, bool isPersistent)
    {
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(result.Token);

        // Map JWT short claim names back to CLR claim type URIs
        var inboundMap = JwtSecurityTokenHandler.DefaultInboundClaimTypeMap;
        var claims = jwtToken.Claims
            .Select(c => inboundMap.TryGetValue(c.Type, out var mapped)
                ? new Claim(mapped, c.Value)
                : new Claim(c.Type, c.Value))
            .ToList();

        claims.Add(new Claim(ClaimTypes.Name, result.FullName));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
            });
    }

    private IActionResult RedirectToLocal(string? returnUrl)
    {
        if (Url.IsLocalUrl(returnUrl))
            return Redirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }
}
