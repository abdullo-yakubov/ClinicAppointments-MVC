using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var cardiology = new Specialty { Id = Guid.NewGuid(), Name = "Кардиология", Description = "Заболевания сердца и сосудов" };
        var therapy    = new Specialty { Id = Guid.NewGuid(), Name = "Терапия",    Description = "Общая терапия" };
        var neurology  = new Specialty { Id = Guid.NewGuid(), Name = "Неврология", Description = "Нервная система" };
        db.Specialties.AddRange(cardiology, therapy, neurology);

        var docIvanov = new Doctor { Id = Guid.NewGuid(), FullName = "Иванов Пётр Сергеевич",  SpecialtyId = cardiology.Id, Specialty = cardiology, RoomNumber = "101", IsActive = true };
        var docPetrov = new Doctor { Id = Guid.NewGuid(), FullName = "Петрова Анна Владимировна", SpecialtyId = therapy.Id,    Specialty = therapy,    RoomNumber = "202", IsActive = true };
        db.Doctors.AddRange(docIvanov, docPetrov);

        db.MedicalServices.AddRange(
            new MedicalService { Id = Guid.NewGuid(), Name = "Первичная консультация", DurationMinutes = 30, Price = 2000, SpecialtyId = cardiology.Id, Specialty = cardiology },
            new MedicalService { Id = Guid.NewGuid(), Name = "ЭКГ",                   DurationMinutes = 20, Price = 1500, SpecialtyId = cardiology.Id, Specialty = cardiology },
            new MedicalService { Id = Guid.NewGuid(), Name = "Осмотр терапевта",      DurationMinutes = 25, Price = 1200, SpecialtyId = therapy.Id,    Specialty = therapy    }
        );

        var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!");
        var admin = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = "admin@clinic.ru",
            PasswordHash = adminPasswordHash,
            FullName = "Администратор",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow
        };

        var doctorUserIvanov = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = "ivanov@clinic.ru",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor123!"),
            FullName = docIvanov.FullName,
            Role = UserRole.Doctor,
            DoctorId = docIvanov.Id,
            CreatedAt = DateTime.UtcNow
        };

        db.Users.AddRange(admin, doctorUserIvanov);

        var slots = new List<AppointmentSlot>();
        var slotHours = new[] { 9, 10, 11, 14, 15, 16 };
        foreach (var doc in new[] { docIvanov, docPetrov })
        {
            for (int dayOffset = 1; dayOffset <= 7; dayOffset++)
            {
                var date = DateTime.UtcNow.Date.AddDays(dayOffset);
                foreach (var hour in slotHours)
                {
                    slots.Add(new AppointmentSlot
                    {
                        Id = Guid.NewGuid(),
                        DoctorId = doc.Id,
                        Doctor = doc,
                        StartUtc = date.AddHours(hour),
                        EndUtc = date.AddHours(hour).AddMinutes(30),
                        Capacity = 1,
                        FreeSpots = 1,
                        Status = SlotStatus.Open,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }
        db.AppointmentSlots.AddRange(slots);

        await db.SaveChangesAsync();
    }
}
