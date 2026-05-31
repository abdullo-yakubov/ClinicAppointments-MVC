using ClinicAppointments.Application.DTOs.Appointment;
using ClinicAppointments.Application.DTOs.AppointmentSlot;
using ClinicAppointments.Application.DTOs.Doctor;
using ClinicAppointments.Application.DTOs.MedicalService;
using ClinicAppointments.Application.DTOs.Specialty;
using ClinicAppointments.Application.DTOs.Statistics;
using ClinicAppointments.Domain.Entities;

namespace ClinicAppointments.Application.Common.Mapping;

public static class MappingExtensions
{
    public static DoctorDto ToDto(this Doctor doctor) => new(
        doctor.Id,
        doctor.FullName,
        doctor.Bio,
        doctor.PhotoUrl,
        doctor.RoomNumber,
        doctor.Specialty.Name,
        doctor.IsActive);

    public static SpecialtyDto ToDto(this Specialty specialty) => new(
        specialty.Id,
        specialty.Name,
        specialty.Description,
        specialty.Doctors.Count);

    public static ServiceDto ToDto(this MedicalService service) => new(
        service.Id,
        service.Name,
        service.DurationMinutes,
        service.Price,
        service.Specialty.Name,
        service.IsActive);

    public static SlotDto ToDto(this AppointmentSlot slot) => new(
        slot.Id,
        slot.DoctorId,
        slot.Doctor.FullName,
        slot.Doctor.Specialty.Name,
        slot.StartUtc,
        slot.EndUtc,
        slot.Capacity,
        slot.FreeSpots,
        slot.Status.ToString());

    public static AppointmentDto ToDto(this Appointment appointment) => new(
        appointment.Id,
        appointment.SlotId,
        appointment.Slot.StartUtc,
        appointment.Slot.EndUtc,
        appointment.Slot.Doctor.FullName,
        appointment.Slot.Doctor.Specialty.Name,
        appointment.Service?.Name,
        appointment.Status.ToString(),
        appointment.ReasonForVisit,
        appointment.BookedAt,
        appointment.CompletedAt,
        appointment.Patient?.FullName);

    public static MyAppointmentDto ToMyAppointmentDto(this Appointment appointment) => new(
        appointment.Id,
        appointment.Slot.StartUtc,
        appointment.Slot.Doctor.FullName,
        appointment.Slot.Doctor.Specialty.Name,
        appointment.Service?.Name,
        appointment.Status.ToString());
}
