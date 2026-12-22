using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Doctors.CountAsync() >= 8) return;

        // Очищаем старые данные перед повторным заполнением
        db.Appointments.RemoveRange(db.Appointments);
        db.AppointmentSlots.RemoveRange(db.AppointmentSlots);
        db.MedicalServices.RemoveRange(db.MedicalServices);
        db.Users.RemoveRange(db.Users);
        db.Doctors.RemoveRange(db.Doctors);
        db.Specialties.RemoveRange(db.Specialties);
        await db.SaveChangesAsync();

        // ── Специальности ────────────────────────────────────────────────────
        var cardiology   = new Specialty { Id = Guid.NewGuid(), Name = "Кардиология",   Description = "Заболевания сердца и сосудов" };
        var therapy      = new Specialty { Id = Guid.NewGuid(), Name = "Терапия",        Description = "Общая терапия и первичный приём" };
        var neurology    = new Specialty { Id = Guid.NewGuid(), Name = "Неврология",     Description = "Заболевания нервной системы" };
        var surgery      = new Specialty { Id = Guid.NewGuid(), Name = "Хирургия",       Description = "Общая и плановая хирургия" };
        var ophthalmology = new Specialty { Id = Guid.NewGuid(), Name = "Офтальмология", Description = "Заболевания органов зрения" };
        var pediatrics   = new Specialty { Id = Guid.NewGuid(), Name = "Педиатрия",      Description = "Лечение детей и подростков" };
        db.Specialties.AddRange(cardiology, therapy, neurology, surgery, ophthalmology, pediatrics);

        // ── Врачи ─────────────────────────────────────────────────────────────
        var docIvanov    = new Doctor { Id = Guid.NewGuid(), FullName = "Иванов Пётр Сергеевич",       SpecialtyId = cardiology.Id,    Specialty = cardiology,    RoomNumber = "101", Bio = "Кардиолог высшей категории, 18 лет опыта.",          IsActive = true };
        var docPetrov    = new Doctor { Id = Guid.NewGuid(), FullName = "Петрова Анна Владимировна",    SpecialtyId = therapy.Id,       Specialty = therapy,       RoomNumber = "202", Bio = "Терапевт, специалист по диагностике.",               IsActive = true };
        var docSidorov   = new Doctor { Id = Guid.NewGuid(), FullName = "Сидоров Михаил Юрьевич",      SpecialtyId = neurology.Id,     Specialty = neurology,     RoomNumber = "305", Bio = "Невролог, к.м.н., лечение головных болей и мигрени.", IsActive = true };
        var docKorolev   = new Doctor { Id = Guid.NewGuid(), FullName = "Королёв Денис Александрович",  SpecialtyId = surgery.Id,       Specialty = surgery,       RoomNumber = "410", Bio = "Хирург первой категории, лапароскопия.",             IsActive = true };
        var docNovikova  = new Doctor { Id = Guid.NewGuid(), FullName = "Новикова Елена Ивановна",      SpecialtyId = ophthalmology.Id, Specialty = ophthalmology, RoomNumber = "115", Bio = "Офтальмолог, лазерная коррекция зрения.",            IsActive = true };
        var docVolkov    = new Doctor { Id = Guid.NewGuid(), FullName = "Волков Сергей Николаевич",     SpecialtyId = pediatrics.Id,    Specialty = pediatrics,    RoomNumber = "220", Bio = "Педиатр, 12 лет работы с детьми.",                   IsActive = true };
        var docMorozova  = new Doctor { Id = Guid.NewGuid(), FullName = "Морозова Татьяна Павловна",    SpecialtyId = cardiology.Id,    Specialty = cardiology,    RoomNumber = "102", Bio = "Кардиолог, ЭхоКГ и суточный мониторинг.",            IsActive = true };
        var docZaitsev   = new Doctor { Id = Guid.NewGuid(), FullName = "Зайцев Андрей Борисович",      SpecialtyId = therapy.Id,       Specialty = therapy,       RoomNumber = "203", Bio = "Терапевт, ведение хронических заболеваний.",         IsActive = true };
        db.Doctors.AddRange(docIvanov, docPetrov, docSidorov, docKorolev, docNovikova, docVolkov, docMorozova, docZaitsev);

        // ── Медицинские услуги ────────────────────────────────────────────────
        db.MedicalServices.AddRange(
            new MedicalService { Id = Guid.NewGuid(), Name = "Первичная консультация кардиолога", DurationMinutes = 40, Price = 2500, SpecialtyId = cardiology.Id,    Specialty = cardiology    },
            new MedicalService { Id = Guid.NewGuid(), Name = "ЭКГ",                               DurationMinutes = 20, Price = 1200, SpecialtyId = cardiology.Id,    Specialty = cardiology    },
            new MedicalService { Id = Guid.NewGuid(), Name = "ЭхоКГ",                             DurationMinutes = 45, Price = 3500, SpecialtyId = cardiology.Id,    Specialty = cardiology    },
            new MedicalService { Id = Guid.NewGuid(), Name = "Осмотр терапевта",                  DurationMinutes = 30, Price = 1500, SpecialtyId = therapy.Id,       Specialty = therapy       },
            new MedicalService { Id = Guid.NewGuid(), Name = "Общий анализ крови",                DurationMinutes = 15, Price = 800,  SpecialtyId = therapy.Id,       Specialty = therapy       },
            new MedicalService { Id = Guid.NewGuid(), Name = "Консультация невролога",             DurationMinutes = 40, Price = 2200, SpecialtyId = neurology.Id,     Specialty = neurology     },
            new MedicalService { Id = Guid.NewGuid(), Name = "МРТ головного мозга",               DurationMinutes = 60, Price = 5000, SpecialtyId = neurology.Id,     Specialty = neurology     },
            new MedicalService { Id = Guid.NewGuid(), Name = "Хирургическая консультация",        DurationMinutes = 35, Price = 2000, SpecialtyId = surgery.Id,       Specialty = surgery       },
            new MedicalService { Id = Guid.NewGuid(), Name = "Осмотр офтальмолога",               DurationMinutes = 30, Price = 1800, SpecialtyId = ophthalmology.Id, Specialty = ophthalmology },
            new MedicalService { Id = Guid.NewGuid(), Name = "Проверка зрения",                   DurationMinutes = 20, Price = 1000, SpecialtyId = ophthalmology.Id, Specialty = ophthalmology },
            new MedicalService { Id = Guid.NewGuid(), Name = "Осмотр педиатра",                   DurationMinutes = 30, Price = 1400, SpecialtyId = pediatrics.Id,    Specialty = pediatrics    },
            new MedicalService { Id = Guid.NewGuid(), Name = "Профилактический осмотр ребёнка",   DurationMinutes = 45, Price = 2000, SpecialtyId = pediatrics.Id,    Specialty = pediatrics    }
        );

        // ── Пользователи ──────────────────────────────────────────────────────
        var admin = new AppUser
        {
            Id = Guid.NewGuid(), Email = "admin@clinic.ru",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            FullName = "Администратор системы", Role = UserRole.Admin,
            Phone = "+7 (999) 000-00-00", CreatedAt = DateTime.UtcNow
        };

        var userIvanov   = MakeDoctorUser(docIvanov,   "ivanov@clinic.ru",   "Doctor123!");
        var userPetrov   = MakeDoctorUser(docPetrov,   "petrov@clinic.ru",   "Doctor123!");
        var userSidorov  = MakeDoctorUser(docSidorov,  "sidorov@clinic.ru",  "Doctor123!");
        var userKorolev  = MakeDoctorUser(docKorolev,  "korolev@clinic.ru",  "Doctor123!");
        var userNovikova = MakeDoctorUser(docNovikova, "novikova@clinic.ru", "Doctor123!");
        var userVolkov   = MakeDoctorUser(docVolkov,   "volkov@clinic.ru",   "Doctor123!");
        var userMorozova = MakeDoctorUser(docMorozova, "morozova@clinic.ru", "Doctor123!");
        var userZaitsev  = MakeDoctorUser(docZaitsev,  "zaitsev@clinic.ru",  "Doctor123!");

        var patient1 = MakePatientUser("Смирнова Ольга Дмитриевна",   "smirnova@mail.ru",  "+7 (911) 111-11-11");
        var patient2 = MakePatientUser("Кузнецов Алексей Игоревич",   "kuznetsov@mail.ru", "+7 (922) 222-22-22");
        var patient3 = MakePatientUser("Лебедева Марина Сергеевна",   "lebedeva@mail.ru",  "+7 (933) 333-33-33");
        var patient4 = MakePatientUser("Соколов Виктор Андреевич",    "sokolov@mail.ru",   "+7 (944) 444-44-44");
        var patient5 = MakePatientUser("Попова Наталья Николаевна",   "popova@mail.ru",    "+7 (955) 555-55-55");

        db.Users.AddRange(admin,
            userIvanov, userPetrov, userSidorov, userKorolev, userNovikova, userVolkov, userMorozova, userZaitsev,
            patient1, patient2, patient3, patient4, patient5);

        // ── Слоты (прошлые + будущие) ─────────────────────────────────────────
        var allDoctors = new[] { docIvanov, docPetrov, docSidorov, docKorolev, docNovikova, docVolkov, docMorozova, docZaitsev };
        var slotHours  = new[] { 9, 10, 11, 12, 14, 15, 16, 17 };
        var slots = new List<AppointmentSlot>();

        foreach (var doc in allDoctors)
        {
            for (int dayOffset = -14; dayOffset <= 14; dayOffset++)
            {
                if (dayOffset == 0) continue;
                var date = DateTime.UtcNow.Date.AddDays(dayOffset);
                if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;

                foreach (var hour in slotHours)
                {
                    slots.Add(new AppointmentSlot
                    {
                        Id        = Guid.NewGuid(),
                        DoctorId  = doc.Id,
                        Doctor    = doc,
                        StartUtc  = date.AddHours(hour),
                        EndUtc    = date.AddHours(hour).AddMinutes(30),
                        Capacity  = 1,
                        FreeSpots = 1,
                        Status    = dayOffset < 0 ? SlotStatus.Closed : SlotStatus.Open,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }
        db.AppointmentSlots.AddRange(slots);

        // ── Записи на приём ───────────────────────────────────────────────────
        var pastSlots = slots.Where(s => s.StartUtc < DateTime.UtcNow).ToList();
        var appointments = new List<Appointment>();

        void Book(AppointmentSlot slot, AppUser patient, AppointmentStatus status, string reason, string? notes = null, string? cancelReason = null)
        {
            slot.FreeSpots = 0;
            appointments.Add(new Appointment
            {
                Id               = Guid.NewGuid(),
                SlotId           = slot.Id,
                Slot             = slot,
                PatientId        = patient.Id,
                Patient          = patient,
                Status           = status,
                ReasonForVisit   = reason,
                VisitNotes       = notes,
                CancellationReason = cancelReason,
                BookedAt         = slot.StartUtc.AddDays(-3),
                CompletedAt      = status == AppointmentStatus.Completed ? slot.StartUtc.AddMinutes(30) : null,
                CancelledAt      = status == AppointmentStatus.Cancelled ? slot.StartUtc.AddDays(-1) : null
            });
        }

        var patients = new[] { patient1, patient2, patient3, patient4, patient5 };

        // Заполняем прошлые слоты записями
        var slotsPerDoctor = pastSlots.GroupBy(s => s.DoctorId).ToList();
        foreach (var group in slotsPerDoctor)
        {
            var docSlots = group.OrderBy(s => s.StartUtc).ToList();
            int pi = 0;
            for (int i = 0; i < docSlots.Count && i < 10; i++)
            {
                var patient = patients[pi % patients.Length];
                pi++;
                var status = i % 5 == 4 ? AppointmentStatus.Cancelled
                           : i % 3 == 2 ? AppointmentStatus.Completed
                           : AppointmentStatus.Completed;

                var reasons = new[] { "Боли в груди", "Плановый осмотр", "Головная боль", "Высокая температура", "Проверка зрения", "Боли в животе", "Консультация", "Периодические боли" };
                var notesList = new[] { "Назначено лечение.", "Состояние удовлетворительное.", "Рекомендован контрольный визит.", "Выписан больничный лист.", "Анализы в норме." };

                Book(docSlots[i], patient, status,
                    reasons[i % reasons.Length],
                    status != AppointmentStatus.Cancelled ? notesList[i % notesList.Length] : null,
                    status == AppointmentStatus.Cancelled ? "Пациент отменил по личным обстоятельствам" : null);
            }
        }

        db.Appointments.AddRange(appointments);
        await db.SaveChangesAsync();
    }

    private static AppUser MakeDoctorUser(Doctor doc, string email, string password) => new()
    {
        Id           = Guid.NewGuid(),
        Email        = email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
        FullName     = doc.FullName,
        Role         = UserRole.Doctor,
        DoctorId     = doc.Id,
        Doctor       = doc,
        CreatedAt    = DateTime.UtcNow
    };

    private static AppUser MakePatientUser(string fullName, string email, string phone) => new()
    {
        Id           = Guid.NewGuid(),
        Email        = email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Patient123!"),
        FullName     = fullName,
        Phone        = phone,
        Role         = UserRole.Patient,
        CreatedAt    = DateTime.UtcNow
    };
}
