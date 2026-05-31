using System.ComponentModel.DataAnnotations;

namespace ClinicAppointments.Web.ViewModels;

public sealed class SpecialtyFormViewModel
{
    [Required(ErrorMessage = "Введите название специальности")]
    [MaxLength(100, ErrorMessage = "Не более 100 символов")]
    [Display(Name = "Название")]
    public string Name { get; set; } = "";

    [MaxLength(500, ErrorMessage = "Не более 500 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }
}
