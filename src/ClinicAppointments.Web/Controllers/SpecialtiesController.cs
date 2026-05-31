using ClinicAppointments.Application.DTOs.Specialty;
using ClinicAppointments.Application.Services;
using ClinicAppointments.Web.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Web.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public sealed class SpecialtiesController : Controller
{
    private readonly SpecialtyService _specialtyService;

    public SpecialtiesController(SpecialtyService specialtyService) => _specialtyService = specialtyService;

    public async Task<IActionResult> Index()
    {
        var specialties = await _specialtyService.GetAllAsync();
        return View(specialties);
    }

    public IActionResult Create() => View(new SpecialtyFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SpecialtyFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        try
        {
            await _specialtyService.CreateAsync(new CreateSpecialtyDto(vm.Name, vm.Description));
            TempData["Success"] = "Специальность добавлена.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(vm);
        }
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var specialties = await _specialtyService.GetAllAsync();
        var specialty = specialties.FirstOrDefault(s => s.Id == id);
        if (specialty is null) return NotFound();

        return View(new SpecialtyFormViewModel { Name = specialty.Name, Description = specialty.Description });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, SpecialtyFormViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        try
        {
            await _specialtyService.UpdateAsync(id, new CreateSpecialtyDto(vm.Name, vm.Description));
            TempData["Success"] = "Специальность обновлена.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(vm);
        }
    }

    public async Task<IActionResult> Delete(Guid id)
    {
        var specialties = await _specialtyService.GetAllAsync();
        var specialty = specialties.FirstOrDefault(s => s.Id == id);
        if (specialty is null) return NotFound();
        return View(specialty);
    }

    [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        try
        {
            await _specialtyService.DeleteAsync(id);
            TempData["Success"] = "Специальность удалена.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
