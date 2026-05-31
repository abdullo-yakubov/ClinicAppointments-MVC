using FluentValidation;
using ClinicAppointments.Application.DTOs.Appointment;

namespace ClinicAppointments.Application.Validators;

public sealed class BookAppointmentDtoValidator : AbstractValidator<BookAppointmentDto>
{
    public BookAppointmentDtoValidator()
    {
        RuleFor(x => x.SlotId).NotEmpty();
        RuleFor(x => x.ReasonForVisit).MaximumLength(1000);
    }
}
