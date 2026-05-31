using System.ComponentModel.DataAnnotations;
using ClinicAppointments.Application.DTOs.AppointmentSlot;
using ClinicAppointments.Application.DTOs.Doctor;

namespace ClinicAppointments.Web.ViewModels;

public sealed class BookViewModel
{
    public DoctorDto Doctor { get; set; } = null!;
    public List<SlotDto> Slots { get; set; } = new();

    [Required(ErrorMessage = "Выберите время приёма")]
    [Display(Name = "Время приёма")]
    public Guid SlotId { get; set; }

    [MaxLength(500, ErrorMessage = "Не более 500 символов")]
    [Display(Name = "Причина визита")]
    public string? ReasonForVisit { get; set; }
}
