using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicAppointments.Web.ViewModels;

public sealed class DoctorFormViewModel
{
    [Required(ErrorMessage = "Введите ФИО врача")]
    [MaxLength(200, ErrorMessage = "Не более 200 символов")]
    [Display(Name = "ФИО врача")]
    public string FullName { get; set; } = "";

    [MaxLength(1000, ErrorMessage = "Не более 1000 символов")]
    [Display(Name = "Биография")]
    public string? Bio { get; set; }

    [MaxLength(500)]
    [Display(Name = "URL фото")]
    public string? PhotoUrl { get; set; }

    [MaxLength(20)]
    [Display(Name = "Номер кабинета")]
    public string? RoomNumber { get; set; }

    [Required(ErrorMessage = "Выберите специальность")]
    [Display(Name = "Специальность")]
    public Guid SpecialtyId { get; set; }

    public List<SelectListItem> Specialties { get; set; } = new();
}
