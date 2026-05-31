using ClinicAppointments.Application.Common.Models;
using ClinicAppointments.Application.DTOs.Doctor;
using ClinicAppointments.Application.DTOs.Specialty;

namespace ClinicAppointments.Web.ViewModels;

public sealed class DoctorIndexViewModel
{
    public PagedList<DoctorDto> Doctors { get; set; } = null!;
    public List<SpecialtyDto> Specialties { get; set; } = new();
    public string? Search { get; set; }
    public Guid? SpecialtyId { get; set; }
    public int Page { get; set; } = 1;
}
