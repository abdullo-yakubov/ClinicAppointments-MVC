using System.Security.Claims;
using ClinicAppointments.Application.DTOs.Doctor;
using ClinicAppointments.Application.Services;
using ClinicAppointments.Web.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicAppointments.Web.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public sealed class DoctorsController : Controller
{
    private readonly DoctorService _doctorService;
    private readonly SpecialtyService _specialtyService;

    public DoctorsController(DoctorService doctorService, SpecialtyService specialtyService)
    {
        _doctorService = doctorService;
        _specialtyService = specialtyService;
    }

    public async Task<IActionResult> Index(string? search, Guid? specialtyId, int page = 1)
    {
        var specialties = await _specialtyService.GetAllAsync();
        var doctors = await _doctorService.GetListAsync(search, specialtyId, page, 6);

        var vm = new DoctorIndexViewModel
        {
            Doctors = doctors,
            Specialties = specialties,
            Search = search,
            SpecialtyId = specialtyId,
            Page = page
        };
        return View(vm);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        try
        {
            var doctor = await _doctorService.GetByIdAsync(id);
            return View(doctor);
        }
        catch
        {
            return NotFound();
        }
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var vm = new DoctorFormViewModel
        {
            Specialties = await GetSpecialtySelectListAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> Create(DoctorFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Specialties = await GetSpecialtySelectListAsync();
            return View(vm);
        }

        try
        {
            await _doctorService.CreateAsync(new CreateDoctorDto(vm.FullName, vm.Bio, vm.PhotoUrl, vm.RoomNumber, vm.SpecialtyId));
            TempData["Success"] = "Врач успешно добавлен.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            vm.Specialties = await GetSpecialtySelectListAsync();
            return View(vm);
        }
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> Edit(Guid id)
    {
        try
        {
            var doctor = await _doctorService.GetByIdAsync(id);
            var specialties = await _specialtyService.GetAllAsync();
            var vm = new DoctorFormViewModel
            {
                FullName = doctor.FullName,
                Bio = doctor.Bio,
                PhotoUrl = doctor.PhotoUrl,
                RoomNumber = doctor.RoomNumber,
                SpecialtyId = specialties.First(s => s.Name == doctor.SpecialtyName).Id,
                Specialties = specialties.Select(s => new SelectListItem(s.Name, s.Id.ToString())).ToList()
            };
            ViewData["DoctorId"] = id;
            return View(vm);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> Edit(Guid id, DoctorFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Specialties = await GetSpecialtySelectListAsync();
            ViewData["DoctorId"] = id;
            return View(vm);
        }

        try
        {
            await _doctorService.UpdateAsync(id, new UpdateDoctorDto(vm.FullName, vm.Bio, vm.PhotoUrl, vm.RoomNumber, vm.SpecialtyId, true));
            TempData["Success"] = "Данные врача обновлены.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            vm.Specialties = await GetSpecialtySelectListAsync();
            ViewData["DoctorId"] = id;
            return View(vm);
        }
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            var doctor = await _doctorService.GetByIdAsync(id);
            return View(doctor);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        try
        {
            await _doctorService.DeleteAsync(id);
            TempData["Success"] = "Врач удалён.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<List<SelectListItem>> GetSpecialtySelectListAsync()
    {
        var specialties = await _specialtyService.GetAllAsync();
        return specialties.Select(s => new SelectListItem(s.Name, s.Id.ToString())).ToList();
    }
}
