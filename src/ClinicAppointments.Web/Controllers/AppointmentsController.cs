using System.Security.Claims;
using ClinicAppointments.Application.DTOs.Appointment;
using ClinicAppointments.Application.Services;
using ClinicAppointments.Web.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public sealed class AppointmentsController : Controller
{
    private readonly AppointmentService _appointmentService;
    private readonly DoctorService _doctorService;
    private readonly SlotService _slotService;

    public AppointmentsController(
        AppointmentService appointmentService,
        DoctorService doctorService,
        SlotService slotService)
    {
        _appointmentService = appointmentService;
        _doctorService = doctorService;
        _slotService = slotService;
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Patient")]
    public async Task<IActionResult> My()
    {
        var patientId = GetCurrentUserId();
        var appointments = await _appointmentService.GetMyAppointmentsAsync(patientId);
        return View(appointments);
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> All()
    {
        var appointments = await _appointmentService.GetAllAsync();
        return View(appointments);
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Patient")]
    public async Task<IActionResult> Book(Guid doctorId)
    {
        try
        {
            var doctor = await _doctorService.GetByIdAsync(doctorId);
            var slots = await _slotService.GetDoctorSlotsAsync(doctorId, null);
            var vm = new BookViewModel { Doctor = doctor, Slots = slots };
            return View(vm);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Patient")]
    public async Task<IActionResult> Book(Guid doctorId, BookViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            var doctor = await _doctorService.GetByIdAsync(doctorId);
            vm.Doctor = doctor;
            vm.Slots = await _slotService.GetDoctorSlotsAsync(doctorId, null);
            return View(vm);
        }

        try
        {
            var patientId = GetCurrentUserId();
            await _appointmentService.BookAsync(patientId, new BookAppointmentDto(vm.SlotId, null, vm.ReasonForVisit));
            TempData["Success"] = "Вы успешно записались на приём!";
            return RedirectToAction(nameof(My));
        }
        catch (Exception ex)
        {
            var doctor = await _doctorService.GetByIdAsync(doctorId);
            vm.Doctor = doctor;
            vm.Slots = await _slotService.GetDoctorSlotsAsync(doctorId, null);
            ModelState.AddModelError("", ex.Message);
            return View(vm);
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Patient")]
    public async Task<IActionResult> Cancel(Guid id, string? reason)
    {
        try
        {
            var patientId = GetCurrentUserId();
            await _appointmentService.CancelAsync(patientId, id, reason);
            TempData["Success"] = "Запись отменена.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(My));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> SetStatus(Guid id, string status)
    {
        try
        {
            await _appointmentService.AdminSetStatusAsync(id, status);
            TempData["Success"] = "Статус записи изменён.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(All));
    }

    private Guid GetCurrentUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
