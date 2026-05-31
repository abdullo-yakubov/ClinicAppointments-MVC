using FluentValidation;
using ClinicAppointments.Application.DTOs.AppointmentSlot;

namespace ClinicAppointments.Application.Validators;

public sealed class CreateSlotDtoValidator : AbstractValidator<CreateSlotDto>
{
    public CreateSlotDtoValidator()
    {
        RuleFor(x => x.DoctorId).NotEmpty();
        RuleFor(x => x.Capacity).GreaterThan(0).LessThanOrEqualTo(100);
        RuleFor(x => x.EndUtc).GreaterThan(x => x.StartUtc)
            .WithMessage("Конец слота должен быть позже начала.");
        RuleFor(x => x.StartUtc).Must(BeInFuture)
            .WithMessage("Слот должен быть в будущем.");
    }

    private static bool BeInFuture(DateTime utc) => utc > DateTime.UtcNow;
}
