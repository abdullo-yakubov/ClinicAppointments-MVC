# 🏥 Техническое задание — Платформа онлайн-записи в клинику (ClinicAppointments)

> **Стек:** ASP.NET Core MVC · Clean Architecture · PostgreSQL · EF Core · JWT · Serilog
> **Версия:** 1.0
> **Дата:** 2026

---

## 📋 1. Общее описание

**ClinicAppointments** — веб-система записи пациентов на приём к врачам. Пациенты ищут врачей по специальностям, выбирают свободные слоты времени, записываются на приём и управляют своими записями. Врачи видят своё расписание, отмечают приём состоявшимся или неявку, ведут заметки по визиту. Администраторы (регистратура) управляют врачами, специальностями, услугами и расписанием, видят все записи и статистику.

Проект построен на принципах **Clean Architecture** с разделением на слои, использует **MVC** для веб-части и REST API для взаимодействия фронта с бэкендом.

> 🔎 **Откуда это ТЗ.** в домен медицинской записи. Базовая идея сохранена: одна роль управляет ресурсами, другая записывается на ограниченные места. Гонка «последнее свободное место на курсе» превратилась в **гонку двойного бронирования слота** — для клиники это центральный сценарий. Дополнительно закрыты дыры исходного ТЗ: проверка **владения ресурсом** (пациент трогает только свои записи), **ротация и отзыв refresh-токенов с детекцией повторного использования**, транзакционная отмена с возвратом места, явные стратегии каскадов, стабильная пагинация, идемпотентность операций, политика окна отмены и разграничение ошибок 400/403/404. Каждое значимое решение помечено блоком **💡 Почему так**.

---

## 🧱 2. Технологический стек

| Категория | Технология |
|---|---|
| Язык | C# 12 / .NET 10 (LTS) |
| Веб-фреймворк | ASP.NET Core MVC + Web API |
| Архитектура | Clean Architecture (4 слоя) |
| ORM | Entity Framework Core 8 |
| База данных | PostgreSQL (Npgsql) |
| Логирование | Serilog |
| Аутентификация | JWT Bearer + Refresh-токены (с ротацией) |
| Валидация | FluentValidation |
| Кэширование | IMemoryCache |
| Фоновые задачи | BackgroundService (IHostedService) |
| Маппинг | Extension-методы (ручной маппинг) |
| Формат ошибок | ProblemDetails (RFC 7807) |
| Rate limiting | Встроенный `RateLimiter` middleware (.NET 8) |
| CORS | Cross-Origin Resource Sharing policy |
| DI | Встроенный контейнер ASP.NET Core |
| Миграции | EF Core Migrations |
| ченерик респонс| 
логирование 
| филтратсия пагинатсия 
| Фронтенд | Razor Views + современный CSS/JS (либо отдельный SPA) |
делай так фронтент должет чтобы было красиво в еём должен быт счастия 

## 🏛️ 3. Архитектура (Clean Architecture)

Проект делится на 4 слоя. Зависимости направлены **внутрь**.

```text
┌──────────────────────────────────────────────┐
│         ClinicAppointments.Web                 │  ← Presentation (MVC, Controllers, Views)
│   Controllers · Views · Middleware · Filters   │
├──────────────────────────────────────────────┤
│     ClinicAppointments.Infrastructure          │  ← Доступ к данным, внешние сервисы
│   DbContext · Repositories · JWT · Caching     │
│   Migrations · BackgroundServices · Serilog    │
├──────────────────────────────────────────────┤
│      ClinicAppointments.Application            │  ← Бизнес-логика, use-cases
│   Services · DTOs · Interfaces · Validators    │
│   Mapping · Business Rules                      │
├──────────────────────────────────────────────┤
│        ClinicAppointments.Domain               │  ← Ядро: сущности, enum-ы
│   Entities · Enums · Domain Exceptions          │
└──────────────────────────────────────────────┘
```

**Правила зависимостей:**
- `Domain` — ни от кого не зависит.
- `Application` — зависит только от `Domain`.
- `Infrastructure` — зависит от `Application` и `Domain`.
- `Web` — зависит от всех (точка сборки + DI).

---

## 📁 4. Структура проекта (решение)

```text
ClinicAppointments.sln
│
├── src/
│   ├── ClinicAppointments.Domain/
│   │   ├── Entities/
│   │   │   ├── AppUser.cs
│   │   │   ├── Specialty.cs
│   │   │   ├── MedicalService.cs
│   │   │   ├── Doctor.cs
│   │   │   ├── AppointmentSlot.cs
│   │   │   ├── Appointment.cs
│   │   │   └── RefreshToken.cs
│   │   ├── Enums/
│   │   │   ├── UserRole.cs
│   │   │   ├── SlotStatus.cs
│   │   │   └── AppointmentStatus.cs
│   │   └── Exceptions/
│   │       ├── DomainException.cs
│   │       ├── NotFoundException.cs
│   │       └── ForbiddenException.cs
│   │
│   ├── ClinicAppointments.Application/
│   │   ├── Common/
│   │   │   ├── Interfaces/         (IRepository, IUnitOfWork, IJwtService, ICacheService, ICurrentUser...)
│   │   │   ├── Models/             (Result<T>, PagedList<T>)
│   │   │   └── Mapping/            (MappingExtensions.cs)
│   │   ├── DTOs/
│   │   │   ├── Auth/
│   │   │   ├── Doctor/
│   │   │   ├── Slot/
│   │   │   ├── Appointment/
│   │   │   ├── Specialty/
│   │   │   └── Service/
│   │   ├── Services/
│   │   │   ├── DoctorService.cs
│   │   │   ├── SlotService.cs
│   │   │   ├── AppointmentService.cs
│   │   │   ├── SpecialtyService.cs
│   │   │   ├── MedicalServiceService.cs
│   │   │   ├── AuthService.cs
│   │   │   └── StatisticsService.cs
│   │   └── Validators/
│   │
│   ├── ClinicAppointments.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── Configurations/    (IEntityTypeConfiguration)
│   │   │   ├── Repositories/
│   │   │   ├── DbSeeder.cs
│   │   │   └── Migrations/
│   │   ├── Auth/
│   │   │   ├── JwtService.cs
│   │   │   └── CurrentUser.cs     (читает Id/роль из HttpContext)
│   │   ├── Caching/
│   │   │   └── CacheService.cs
│   │   ├── BackgroundServices/
│   │   │   └── AppointmentMaintenanceService.cs
│   │   └── DependencyInjection.cs
│   │
│   └── ClinicAppointments.Web/
│       ├── Controllers/
│       │   ├── Api/               (REST API контроллеры)
│       │   └── Mvc/               (MVC контроллеры для Razor)
│       ├── Views/
│       ├── wwwroot/               (css, js, изображения)
│       ├── Middleware/
│       │   └── ExceptionHandlingMiddleware.cs
│       ├── appsettings.json
│       └── Program.cs
│
└── tests/
    └── ClinicAppointments.Tests/
```

---

## 🗃️ 5. Доменные сущности (Entities)

### `AppUser`
```csharp
public class AppUser
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string? Phone { get; set; }
    public UserRole Role { get; set; }          // Admin | Doctor | Patient
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }     // UTC

    // Если Role == Doctor — связка с профилем врача.
    public Guid? DoctorId { get; set; }
    public Doctor? Doctor { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>(); // как пациент
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
```

> 💡 **Почему три роли.** В курсовой версии были `Admin` и `User`. В клинике врач — не пассивная карточка, а действующее лицо: ему нужно видеть свой день и закрывать приёмы. Роль `Doctor` делает проверку **владения ресурсом** (раздел 9, правило 8) предметной: врач закрывает только свои приёмы, пациент отменяет только свои записи. `DoctorId` связывает учётную запись с профилем врача.

### `Specialty`
```csharp
public class Specialty
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;       // "Кардиология", "Терапия"...
    public string? Description { get; set; }

    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    public ICollection<MedicalService> Services { get; set; } = new List<MedicalService>();
}
```

### `MedicalService`
```csharp
public class MedicalService
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;       // "Первичная консультация", "ЭКГ"...
    public int DurationMinutes { get; set; }        // типовая длительность
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;

    public Guid SpecialtyId { get; set; }
    public Specialty Specialty { get; set; } = null!;
}
```

> 💡 **Почему услуги.** Это смысловой аналог «уроков» из курсовой версии: они наполняют статистику («самые востребованные услуги»), задают длительность приёма и цену. Без них «запись» — пустой факт без содержания.

### `Doctor`
```csharp
public class Doctor
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }           // URL на внешнем хранилище (см. раздел 13)
    public string? RoomNumber { get; set; }
    public bool IsActive { get; set; } = true;      // мягкое отключение (раздел 9, правило 9)

    public Guid SpecialtyId { get; set; }
    public Specialty Specialty { get; set; } = null!;

    public ICollection<AppointmentSlot> Slots { get; set; } = new List<AppointmentSlot>();
}
```

### `AppointmentSlot` — бронируемый ресурс
```csharp
public class AppointmentSlot
{
    public Guid Id { get; set; }

    public DateTime StartUtc { get; set; }          // UTC
    public DateTime EndUtc { get; set; }            // UTC

    public int Capacity { get; set; }               // всего мест (обычно 1; >1 для процедур/групп)
    public int FreeSpots { get; set; }              // свободных мест (денормализованный счётчик)
    public SlotStatus Status { get; set; }          // Open | FullyBooked | Closed

    public uint RowVersion { get; set; }            // токен оптимистичной блокировки (xmin)

    public DateTime CreatedAt { get; set; }         // UTC

    public Guid DoctorId { get; set; }
    public Doctor Doctor { get; set; } = null!;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
```

> 💡 **Почему `FreeSpots` + `RowVersion`, а не только статус.** Для одиночного приёма (`Capacity = 1`) хватило бы флага «занят/свободен». Но клиники проводят и групповые слоты (вакцинация, забор анализов, групповая терапия) с несколькими местами. Денормализованный счётчик + `RowVersion` (маппится на системный столбец PostgreSQL `xmin`) сохраняет машинерию атомарного декремента из исходного ТЗ и работает и для `Capacity = 1`, и для `Capacity = N`. При `Capacity = 1` атомарный декремент вырождается в «занять, если свободно». Альтернатива — считать занятость как `COUNT` активных записей (счётчик не рассинхронизируется, но запрос дороже); здесь выбран счётчик + атомарное условное обновление.

### `Appointment` — запись на приём
```csharp
public class Appointment
{
    public Guid Id { get; set; }
    public AppointmentStatus Status { get; set; }   // Booked по умолчанию
    public DateTime BookedAt { get; set; }          // UTC
    public DateTime? CompletedAt { get; set; }       // UTC
    public DateTime? CancelledAt { get; set; }       // UTC

    public string? ReasonForVisit { get; set; }      // жалоба/повод от пациента
    public string? VisitNotes { get; set; }          // заметки врача после приёма
    public string? CancellationReason { get; set; }

    public Guid SlotId { get; set; }
    public AppointmentSlot Slot { get; set; } = null!;

    public Guid PatientId { get; set; }              // = AppUser.Id
    public AppUser Patient { get; set; } = null!;

    public Guid? ServiceId { get; set; }             // на какую услугу запись
    public MedicalService? Service { get; set; }
}
```

### `RefreshToken`
```csharp
public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;

    public string TokenHash { get; set; } = null!;   // ХЭШ токена, не сам токен
    public DateTime ExpiresAt { get; set; }           // UTC
    public DateTime CreatedAt { get; set; }           // UTC
    public DateTime? RevokedAt { get; set; }          // UTC
    public Guid? ReplacedByTokenId { get; set; }      // ротация: на какой токен заменён

    public bool IsActive => RevokedAt is null && ExpiresAt > DateTime.UtcNow;
}
```

> 💡 **Почему храним ХЭШ, а не сам токен.** Refresh-токен — это секрет, эквивалент пароля. Утечка БД с токенами в открытом виде = захват всех сессий. Храним только хэш; при предъявлении токена хэшируем и сравниваем. `ReplacedByTokenId` нужен для **ротации и детекции повторного использования** (раздел 11).

### Enums
```csharp
public enum UserRole          { Admin, Doctor, Patient }
public enum SlotStatus        { Open, FullyBooked, Closed }
public enum AppointmentStatus { Booked, Completed, Cancelled, NoShow }
```

---

## 📦 6. DTO (Data Transfer Objects)

DTO используются для передачи данных между фронтом и API. **Сущности наружу не отдаются.**

### Auth
```csharp
public record RegisterDto(string Email, string Password, string FullName, string? Phone);
public record LoginDto(string Email, string Password);
public record RefreshDto(string RefreshToken);
public record LogoutDto(string RefreshToken);
public record AuthResultDto(string Token, string RefreshToken, string Role,
                            string FullName, DateTime ExpiresAt);
```

### Doctor / Specialty / Service
```csharp
public record DoctorDto(Guid Id, string FullName, string? Bio, string? PhotoUrl,
                        string? RoomNumber, string SpecialtyName, bool IsActive);
public record CreateDoctorDto(string FullName, string? Bio, string? PhotoUrl,
                              string? RoomNumber, Guid SpecialtyId);

public record SpecialtyDto(Guid Id, string Name, string? Description, int DoctorsCount);
public record CreateSpecialtyDto(string Name, string? Description);

public record ServiceDto(Guid Id, string Name, int DurationMinutes, decimal Price,
                         string SpecialtyName, bool IsActive);
public record CreateServiceDto(string Name, int DurationMinutes, decimal Price, Guid SpecialtyId);
```

### Slot
```csharp
public record SlotDto(Guid Id, Guid DoctorId, string DoctorName, string SpecialtyName,
                      DateTime StartUtc, DateTime EndUtc,
                      int Capacity, int FreeSpots, string Status);

public record CreateSlotDto(Guid DoctorId, DateTime StartUtc, DateTime EndUtc, int Capacity);

// Пакетная генерация слотов из рабочих часов врача
public record GenerateSlotsDto(Guid DoctorId, DateOnly Date,
                               TimeOnly WorkStart, TimeOnly WorkEnd,
                               int SlotMinutes, int Capacity);
```

### Appointment
```csharp
public record BookAppointmentDto(Guid SlotId, Guid? ServiceId, string? ReasonForVisit);

public record AppointmentDto(Guid Id, Guid SlotId, DateTime StartUtc, DateTime EndUtc,
                             string DoctorName, string SpecialtyName, string? ServiceName,
                             string Status, string? ReasonForVisit,
                             DateTime BookedAt, DateTime? CompletedAt);

public record MyAppointmentDto(Guid Id, DateTime StartUtc, string DoctorName,
                               string SpecialtyName, string? ServiceName, string Status);

public record CompleteAppointmentDto(string? VisitNotes);
public record CancelAppointmentDto(string? Reason);
```

### Statistics
```csharp
public record StatisticsDto(
    int TotalAppointments,
    int TotalPatients,
    int ActiveDoctors,
    List<StatusCountDto> ByStatus,
    List<BusyDoctorDto> BusiestDoctors,
    List<SpecialtyStatDto> BySpecialty);

public record StatusCountDto(string Status, int Count);
public record BusyDoctorDto(Guid DoctorId, string DoctorName, int AppointmentsCount);
public record SpecialtyStatDto(string SpecialtyName, int PatientsCount);
```

### Пагинация
```csharp
public record PagedList<T>(IReadOnlyList<T> Items, int Page, int PageSize,
                           int TotalCount, int TotalPages);
```
JSON-форма ответа списков:
```json
{ "items": [ ... ], "page": 1, "pageSize": 20, "totalCount": 137, "totalPages": 7 }
```

> 💡 **Почему форма пагинации зафиксирована.** Явный контракт `PagedList<T>` избавляет фронт от догадок и делает поиск/фильтр предсказуемыми. **Важно (исправление):** любой постраничный запрос обязан иметь детерминированную сортировку (см. раздел 14) — иначе PostgreSQL не гарантирует порядок строк между страницами и одна запись может оказаться на двух страницах.

---

## 🔄 7. Маппинг (простой)

Extension-методы, без AutoMapper-overhead.

```csharp
public static class SlotMappingExtensions
{
    public static SlotDto ToDto(this AppointmentSlot s) => new(
        s.Id, s.DoctorId, s.Doctor.FullName, s.Doctor.Specialty.Name,
        s.StartUtc, s.EndUtc, s.Capacity, s.FreeSpots, s.Status.ToString());

    public static AppointmentSlot ToEntity(this CreateSlotDto dto) => new()
    {
        Id = Guid.NewGuid(),
        DoctorId = dto.DoctorId,
        StartUtc = DateTime.SpecifyKind(dto.StartUtc, DateTimeKind.Utc),
        EndUtc = DateTime.SpecifyKind(dto.EndUtc, DateTimeKind.Utc),
        Capacity = dto.Capacity,
        FreeSpots = dto.Capacity,           // изначально все места свободны
        Status = SlotStatus.Open,
        CreatedAt = DateTime.UtcNow
    };
}
```

---

## 👮 8. Функциональные требования

### Администратор / регистратура (роль `Admin`)
| # | Функция | Endpoint |
|---|---|---|
| 1 | Создавать врачей | `POST /api/v1/doctors` |
| 2 | Редактировать врачей | `PUT /api/v1/doctors/{id}` |
| 3 | Отключать врача (soft) | `DELETE /api/v1/doctors/{id}` |
| 4 | Создавать/редактировать специальности | `POST/PUT /api/v1/specialties` |
| 5 | Создавать/редактировать услуги | `POST/PUT /api/v1/services` |
| 6 | Создавать слоты приёма | `POST /api/v1/slots` |
| 7 | Генерировать слоты на день | `POST /api/v1/slots/generate` |
| 8 | Закрывать слот | `PATCH /api/v1/slots/{id}/close` |
| 9 | Видеть все записи | `GET /api/v1/appointments/all` |
| 10 | Видеть записи на враче | `GET /api/v1/doctors/{id}/appointments` |
| 11 | Видеть статистику | `GET /api/v1/statistics` |

### Врач (роль `Doctor`)
| # | Функция | Endpoint |
|---|---|---|
| 1 | Видеть своё расписание/слоты | `GET /api/v1/slots/mine` |
| 2 | Видеть своих пациентов на день | `GET /api/v1/appointments/mine` |
| 3 | Закрыть приём (состоялся) + заметки | `PATCH /api/v1/appointments/{id}/complete` |
| 4 | Отметить неявку | `PATCH /api/v1/appointments/{id}/no-show` |

### Пациент (роль `Patient`)
| # | Функция | Endpoint |
|---|---|---|
| 1 | Смотреть список врачей | `GET /api/v1/doctors` |
| 2 | Искать / фильтровать по специальности | `GET /api/v1/doctors?search=...&specialtyId=...` |
| 3 | Смотреть свободные слоты врача | `GET /api/v1/doctors/{id}/slots?date=...` |
| 4 | Записаться на приём | `POST /api/v1/appointments` |
| 5 | Отменить свою запись | `PATCH /api/v1/appointments/{id}/cancel` |
| 6 | Видеть свои записи | `GET /api/v1/appointments/my` |

> 💡 **Почему отмена и окно отмены добавлены сразу.** В исходном ТЗ возврат места при отмене был описан, но самой функции отмены в списке не было — функциональная дыра. Здесь отмена есть у пациента, плюс введена политика окна отмены (раздел 9, правило 7), типичная для клиник.

---

## ⚙️ 9. Бизнес-логика (правила)

Реализуется в `AppointmentService` / `SlotService` (слой Application).

### 1. Записаться можно только на открытый слот в будущем
```csharp
if (slot.Status != SlotStatus.Open)
    throw new DomainException("Слот недоступен для записи.");

if (slot.StartUtc <= DateTime.UtcNow.AddMinutes(BookingLeadMinutes))   // напр., за 30 мин
    throw new DomainException("Нельзя записаться на слот, который уже начался или вот-вот начнётся.");
```

### 2. Нельзя записаться, если мест нет (защита от гонки) — ключевой момент
Наивная схема «прочитать `FreeSpots` → проверить → уменьшить» в параллельных запросах позволяет двум пациентам занять один последний слот (двойное бронирование). Используем **атомарное условное обновление** на стороне БД:

```csharp
// Уменьшаем место одним атомарным UPDATE; БД сама гарантирует FreeSpots >= 0.
int affected = await _db.Slots
    .Where(s => s.Id == dto.SlotId && s.FreeSpots > 0 && s.Status == SlotStatus.Open)
    .ExecuteUpdateAsync(s => s.SetProperty(x => x.FreeSpots, x => x.FreeSpots - 1), ct);

if (affected == 0)
    throw new DomainException("Свободных мест в этом слоте нет.");
```
Дополнительно — **проверочное ограничение** в БД, чтобы счётчик физически не мог уйти в минус:
```csharp
builder.ToTable(t => t.HasCheckConstraint("CK_Slot_FreeSpots", "\"FreeSpots\" >= 0"));
```

> 💡 **Почему атомарный UPDATE.** Проверка `if (slot.FreeSpots > 0)` в C# и последующий `SaveChanges` — это «check-then-act» с окном гонки. `ExecuteUpdateAsync` выполняет проверку и декремент одной SQL-командой, поэтому два параллельных запроса на последнее место корректно дадут одному успех, другому — `affected == 0`.

### 3. Нельзя записаться на один и тот же слот дважды
Проверка в коде + **частичный уникальный индекс** как источник истины:
```csharp
// Конфигурация Appointment: одна активная запись на пару (Slot, Patient)
builder.HasIndex(a => new { a.SlotId, a.PatientId })
       .IsUnique()
       .HasFilter("\"Status\" = 0");   // 0 = Booked
```
В сервисе перехватываем `DbUpdateException` (нарушение уникальности) и превращаем в дружелюбный `DomainException("Вы уже записаны на этот слот.")`.

> 💡 **Почему индекс, а не только `if`.** `ExistsAsync(...)` перед `Add(...)` снова уязвим к гонке: два запроса от одного пациента пройдут проверку одновременно. Частичный уникальный индекс по `Booked`-записям гарантирует отсутствие дублей даже при гонке и допускает повторную запись после отмены.

### 4. Транзакционность записи
Декремент места и создание `Appointment` должны быть в **одной транзакции** — иначе при сбое место «протечёт».

```csharp
public async Task<AppointmentDto> BookAsync(Guid patientId, BookAppointmentDto dto, CancellationToken ct)
{
    var slot = await _db.Slots.Include(s => s.Doctor)
                   .FirstOrDefaultAsync(s => s.Id == dto.SlotId, ct)
               ?? throw new NotFoundException("Слот не найден.");

    if (slot.Status != SlotStatus.Open ||
        slot.StartUtc <= DateTime.UtcNow.AddMinutes(BookingLeadMinutes))
        throw new DomainException("Слот недоступен для записи.");

    await using var tx = await _db.Database.BeginTransactionAsync(ct);
    try
    {
        // 1) атомарный декремент (правило 2) — выполняется немедленно, НО внутри открытой транзакции
        int affected = await _db.Slots
            .Where(s => s.Id == dto.SlotId && s.FreeSpots > 0 && s.Status == SlotStatus.Open)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.FreeSpots, x => x.FreeSpots - 1), ct);

        if (affected == 0)
            throw new DomainException("Свободных мест в этом слоте нет.");

        // 2) создаём запись в той же транзакции
        var appt = new Appointment
        {
            Id = Guid.NewGuid(),
            SlotId = dto.SlotId,
            PatientId = patientId,
            ServiceId = dto.ServiceId,
            ReasonForVisit = dto.ReasonForVisit,
            Status = AppointmentStatus.Booked,
            BookedAt = DateTime.UtcNow
        };
        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync(ct);   // здесь сработает уникальный индекс при дубле (правило 3)

        await tx.CommitAsync(ct);
        return appt.ToDto();
    }
    catch (DbUpdateException ex) when (IsUniqueViolation(ex))
    {
        await tx.RollbackAsync(ct);       // откат вернёт и FreeSpots: декремент был в этой же транзакции
        throw new DomainException("Вы уже записаны на этот слот.");
    }
    catch
    {
        await tx.RollbackAsync(ct);
        throw;
    }
}
```

> 💡 **Почему это нужно проговорить отдельно (исправление).** `ExecuteUpdateAsync` — это прямой SQL мимо change-tracker'а, он выполняется **немедленно**, а не на `SaveChanges`. Легко решить, что «декремент и вставка и так атомарны» — это не так. Они становятся атомарными только потому, что оба идут внутри одного `BeginTransaction`. При откате (например, нарушение уникального индекса при дубле) `Rollback` отменяет и декремент `FreeSpots`, и место не теряется. Без явной транзакции дубль «съедал» бы место навсегда.

### 5. Отмена записи возвращает место — в транзакции
```csharp
public async Task CancelAsync(Guid patientId, Guid appointmentId, string? reason, CancellationToken ct)
{
    var appt = await _db.Appointments.Include(a => a.Slot)
                   .FirstOrDefaultAsync(a => a.Id == appointmentId, ct)
               ?? throw new NotFoundException("Запись не найдена.");

    // ВЛАДЕНИЕ РЕСУРСОМ (правило 8): пациент отменяет только свою запись
    if (appt.PatientId != patientId)
        throw new ForbiddenException("Это не ваша запись.");

    EnsureTransition(appt.Status, AppointmentStatus.Cancelled);   // машина состояний (правило 6)

    // Окно отмены (правило 7)
    if (appt.Slot.StartUtc - DateTime.UtcNow < TimeSpan.FromHours(CancellationWindowHours))
        throw new DomainException($"Отмена возможна не позднее чем за {CancellationWindowHours} ч до приёма.");

    await using var tx = await _db.Database.BeginTransactionAsync(ct);
    try
    {
        appt.Status = AppointmentStatus.Cancelled;
        appt.CancelledAt = DateTime.UtcNow;
        appt.CancellationReason = reason;

        await _db.Slots
            .Where(s => s.Id == appt.SlotId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.FreeSpots, x => x.FreeSpots + 1)
                .SetProperty(x => x.Status, SlotStatus.Open), ct);

        await _db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
    catch
    {
        await tx.RollbackAsync(ct);
        throw;
    }
}
```

> 💡 **Почему отмена тоже в транзакции (исправление).** В исходном ТЗ возврат места при отмене не был обёрнут в транзакцию. Если статус записи сменился, а инкремент `FreeSpots` упал — место «теряется». Здесь смена статуса и возврат места атомарны. Возврат места не может превысить `Capacity`, потому что отменять можно только активную (`Booked`) запись, а машина состояний (правило 6) запрещает отменить дважды.

### 6. Машина состояний записи
| Текущий статус | Допустимые переходы |
|---|---|
| `Booked` | `Completed`, `Cancelled`, `NoShow` |
| `Completed` | — (терминальный) |
| `Cancelled` | — (терминальный) |
| `NoShow` | — (терминальный) |

```csharp
private static readonly Dictionary<AppointmentStatus, AppointmentStatus[]> Allowed = new()
{
    [AppointmentStatus.Booked]    = [AppointmentStatus.Completed,
                                     AppointmentStatus.Cancelled,
                                     AppointmentStatus.NoShow],
    [AppointmentStatus.Completed] = [],
    [AppointmentStatus.Cancelled] = [],
    [AppointmentStatus.NoShow]    = []
};

private static void EnsureTransition(AppointmentStatus current, AppointmentStatus next)
{
    if (!Allowed[current].Contains(next))
        throw new DomainException($"Недопустимый переход статуса: {current} → {next}.");
}
```

> 💡 **Почему машина состояний.** Без неё запись можно из `Cancelled` «воскресить» в обход возврата места или из `Completed` вернуть в `Booked`. Явная таблица переходов это закрывает.

### 7. Окно отмены
Пациент не может отменить запись позже чем за `CancellationWindowHours` (например, 2 часа) до начала приёма. Иначе слот «сгорает» в последний момент, и врач теряет время. Параметр выносится в конфигурацию.

### 8. Владение ресурсом (защита от IDOR) — критично
Роль ≠ владение. Проверка `[Authorize(Roles="Patient")]` пропускает любого пациента; нужно дополнительно проверять, что объект принадлежит **именно ему**.

```csharp
// Пациент — только свои записи:
if (appt.PatientId != currentUserId) throw new ForbiddenException("Это не ваша запись.");

// Врач — только приёмы в своих слотах:
if (appt.Slot.DoctorId != currentDoctorId) throw new ForbiddenException("Это не ваш приём.");
```

> 💡 **Почему это самое важное исправление.** Самая частая уязвимость таких систем (IDOR): эндпоинт `PATCH /appointments/{id}/cancel` проверяет роль, но не владельца — и любой пациент отменяет чужую запись, подставив чужой `id`. Каждый эндпоинт, работающий с конкретным объектом по `id`, обязан проверять владение. `Id` текущего пользователя берём **только из токена** (`ICurrentUser`), никогда из тела запроса.

### 9. Уменьшение `Capacity` не ниже занятых мест
При редактировании слота нельзя поставить `Capacity` меньше числа активных записей:
```csharp
int booked = slot.Capacity - slot.FreeSpots;
if (dto.Capacity < booked)
    throw new DomainException($"Нельзя уменьшить вместимость ниже числа записанных ({booked}).");
slot.FreeSpots = dto.Capacity - booked;
```

### 10. Soft-delete / закрытие слотов и врачей при наличии истории
`DELETE` врача не удаляет его физически, если есть записи:
```csharp
bool hasAppointments = await _db.Appointments
    .AnyAsync(a => a.Slot.DoctorId == id, ct);

if (hasAppointments)
    doctor.IsActive = false;          // мягкое отключение — пропадает из каталога, история цела
else
    _db.Doctors.Remove(doctor);       // безопасно удалить врача без истории
```
Аналогично слот с активными записями нельзя удалить — только `Closed` (без приёма новых, существующие действуют).

> 💡 **Почему soft-delete.** Жёсткий `DELETE` врача/слота с записями либо упадёт по внешнему ключу, либо каскадом снесёт медицинскую историю — что недопустимо. Отключение сохраняет данные и убирает объект из каталога.

### 11. Идемпотентность завершения приёма
Закрытие приёма врачом меняет статус `Booked → Completed` под защитой машины состояний: повторный вызов на уже завершённой записи даст контролируемую ошибку перехода, а не задвоит данные. Заметки врача (`VisitNotes`) перезаписываются осознанно (последняя запись побеждает).

---

## 📊 10. Статистика (для Admin)

`StatisticsService` возвращает `StatisticsDto`:

```csharp
public async Task<StatisticsDto> GetAsync(CancellationToken ct)
{
    var totalAppointments = await _db.Appointments
        .CountAsync(a => a.Status != AppointmentStatus.Cancelled, ct);

    var totalPatients = await _db.Appointments
        .Where(a => a.Status != AppointmentStatus.Cancelled)
        .Select(a => a.PatientId).Distinct().CountAsync(ct);

    var activeDoctors = await _db.Doctors.CountAsync(d => d.IsActive, ct);

    var byStatus = await _db.Appointments
        .GroupBy(a => a.Status)
        .Select(g => new StatusCountDto(g.Key.ToString(), g.Count()))
        .ToListAsync(ct);

    var busiest = await _db.Appointments
        .Where(a => a.Status != AppointmentStatus.Cancelled)
        .GroupBy(a => new { a.Slot.DoctorId, a.Slot.Doctor.FullName })
        .Select(g => new BusyDoctorDto(g.Key.DoctorId, g.Key.FullName, g.Count()))
        .OrderByDescending(d => d.AppointmentsCount)
        .Take(5)
        .ToListAsync(ct);

    var bySpecialty = await _db.Appointments
        .Where(a => a.Status != AppointmentStatus.Cancelled)
        .GroupBy(a => a.Slot.Doctor.Specialty.Name)
        .Select(g => new SpecialtyStatDto(g.Key, g.Select(x => x.PatientId).Distinct().Count()))
        .ToListAsync(ct);

    return new StatisticsDto(totalAppointments, totalPatients, activeDoctors,
                             byStatus, busiest, bySpecialty);
}
```

Результат **кэшируется** на 5 минут (см. раздел Caching).

---

## 🔐 11. Аутентификация и авторизация (JWT)

### Регистрация / вход
- `POST /api/v1/auth/register` — создаёт `AppUser` (роль **всегда `Patient`**), хэш пароля через `BCrypt`.
- `POST /api/v1/auth/login` — проверяет пароль, выдаёт пару access + refresh токенов.
- `POST /api/v1/auth/refresh` — обменивает действующий refresh-токен на новую пару (с ротацией).
- `POST /api/v1/auth/logout` — отзывает предъявленный refresh-токен.

> 💡 **Почему роль при регистрации жёстко `Patient`.** Иначе любой зарегистрируется администратором или врачом, добавив `Role` в тело запроса. Повышение до `Admin`/`Doctor` — только через защищённый админ-эндпоинт или вручную в БД. Это требование, а не деталь реализации.

### JWT-сервис (access-токен)
```csharp
public string GenerateToken(AppUser user)
{
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Email, user.Email),
        new(ClaimTypes.Role, user.Role.ToString())
    };
    if (user.DoctorId is { } docId)
        claims.Add(new Claim("doctorId", docId.ToString()));   // для проверки владения у врача

    var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _settings.Issuer,
        audience: _settings.Audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(_settings.AccessMinutes),  // короткий, ~15 мин
        signingCredentials: creds);

    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

> 💡 **Почему `doctorId` в claim, и о смене роли (исправление).** Врач проверяет владение приёмом по `doctorId` из токена. Важный нюанс: access-токен иммутабелен до истечения. Если админ повысил пациента до врача/админа, старый токен сохранит старую роль ещё ~15 минут — это норма при коротком TTL. Если нужно мгновенное вступление в силу, отзывают refresh-токены пользователя и форсируют перелогин.

### Refresh-токены: ротация, хэширование, детекция повторного использования
```csharp
public async Task<AuthResultDto> RefreshAsync(string presentedToken, CancellationToken ct)
{
    var hash = Hash(presentedToken);
    var stored = await _db.RefreshTokens
        .FirstOrDefaultAsync(t => t.TokenHash == hash, ct)
        ?? throw new ForbiddenException("Недействительный токен.");

    // Детекция повторного использования: токен уже был отозван/использован → компрометация цепочки
    if (stored.RevokedAt is not null)
    {
        await RevokeDescendantChainAsync(stored, ct);   // отзываем всю цепочку потомков
        throw new ForbiddenException("Токен скомпрометирован. Войдите заново.");
    }

    if (!stored.IsActive)
        throw new ForbiddenException("Токен истёк.");

    // Ротация: текущий отзываем, выдаём новый и связываем через ReplacedByTokenId
    var newRefresh = IssueRefreshToken(stored.UserId);
    stored.RevokedAt = DateTime.UtcNow;
    stored.ReplacedByTokenId = newRefresh.Id;
    _db.RefreshTokens.Add(newRefresh);
    await _db.SaveChangesAsync(ct);

    var user = await _db.Users.FirstAsync(u => u.Id == stored.UserId, ct);
    return new AuthResultDto(GenerateToken(user), RawValueOf(newRefresh), user.Role.ToString(),
                             user.FullName, DateTime.UtcNow.AddMinutes(_settings.AccessMinutes));
}
```

> 💡 **Почему ротация + детекция (исправление).** В исходном ТЗ refresh-токены «просто хранились». Без ротации украденный токен живёт до истечения. С ротацией каждый обмен выдаёт новый токен и гасит старый; если кто-то предъявит уже использованный (отозванный) токен — это признак кражи, и мы гасим всю цепочку, разлогинивая злоумышленника и легитимного пользователя (который перелогинится). Токены хранятся как хэши (раздел 5).

### Защита эндпоинтов
```csharp
[Authorize(Roles = "Admin")]              // только админ
[Authorize(Roles = "Doctor")]             // только врач
[Authorize(Roles = "Patient")]            // только пациент
[Authorize(Roles = "Admin,Doctor")]       // несколько ролей
[Authorize]                                // любой авторизованный
```
**Плюс** проверка владения ресурсом в сервисе (раздел 9, правило 8) — роль не заменяет проверку владельца.

### Rate limiting на auth
```csharp
builder.Services.AddRateLimiter(o => o.AddFixedWindowLimiter("auth", opt =>
{
    opt.Window = TimeSpan.FromMinutes(1);
    opt.PermitLimit = 10;       // не более 10 попыток входа/регистрации в минуту с ключа
}));
// контроллер auth: [EnableRateLimiting("auth")]
```

---

## 🛡️ 12. Валидация (FluentValidation)

```csharp
public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).MinimumLength(8)
            .Matches("[A-Z]").Matches("[0-9]")
            .WithMessage("Пароль ≥ 8 символов, минимум одна заглавная буква и цифра.");
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Phone).Matches(@"^\+?[0-9\s\-()]{7,20}$").When(x => x.Phone is not null);
    }
}

public class CreateSlotDtoValidator : AbstractValidator<CreateSlotDto>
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

public class BookAppointmentDtoValidator : AbstractValidator<BookAppointmentDto>
{
    public BookAppointmentDtoValidator()
    {
        RuleFor(x => x.SlotId).NotEmpty();
        RuleFor(x => x.ReasonForVisit).MaximumLength(1000);
    }
}
```

---

## 🛠️ 13. Инфраструктурные компоненты

### 🪵 Serilog (логирование)
```csharp
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day));
```

> ⚠️ **Медицинские данные в логах.** Не логируйте персональные/медицинские данные (жалобы, заметки врача, телефон) в открытом виде. Логируйте идентификаторы, а не содержимое.

### 🧩 Middleware (обработка ошибок → ProblemDetails)
```csharp
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    public ExceptionHandlingMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (NotFoundException ex)
        {
            await Write(ctx, StatusCodes.Status404NotFound, "Не найдено", ex.Message);
        }
        catch (ForbiddenException ex)
        {
            await Write(ctx, StatusCodes.Status403Forbidden, "Доступ запрещён", ex.Message);
        }
        catch (DomainException ex)
        {
            await Write(ctx, StatusCodes.Status400BadRequest, "Нарушение бизнес-правила", ex.Message);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Unhandled");
            await Write(ctx, StatusCodes.Status500InternalServerError,
                        "Внутренняя ошибка сервера", "Повторите попытку позже.");
        }
    }

    private static async Task Write(HttpContext ctx, int status, string title, string detail)
    {
        ctx.Response.StatusCode = status;
        await ctx.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status, Title = title, Detail = detail,
            Instance = ctx.Request.Path
        });
    }
}
```

> 💡 **Почему три типа исключений (исправление).** В исходном ТЗ всё сводилось к `DomainException → 400`. Но «не ваша запись» — это 403, «записи нет» — 404, а «нарушение правила» — 400. Раздельные типы дают корректные HTTP-коды, и фронт по-разному реагирует (редирект на логин, «не найдено», показ ошибки правила).

### 💾 Caching
```csharp
public async Task<StatisticsDto> GetStatsCachedAsync(CancellationToken ct)
{
    return await _cache.GetOrCreateAsync("statistics", async entry =>
    {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        return await _statisticsService.GetAsync(ct);
    });
}
```
Кэшируются: список специальностей, список услуг, статистика. **Списки слотов и врачей с занятостью не кэшируются целиком** (меняются при каждой записи) — либо короткий TTL с инвалидацией при записи/отмене.

### ⏰ BackgroundService (фоновая задача)
Сопровождение записей: напоминания о приёме, авто-неявка по просроченным слотам, чистка refresh-токенов. **С защитой от падения цикла.**
```csharp
public class AppointmentMaintenanceService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AppointmentMaintenanceService> _logger;

    protected override async Task ExecuteAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // 1) чистка просроченных/давно отозванных refresh-токенов
                await db.RefreshTokens
                    .Where(t => t.ExpiresAt < DateTime.UtcNow)
                    .ExecuteDeleteAsync(token);

                // 2) пример: закрыть прошедшие открытые слоты
                await db.Slots
                    .Where(s => s.EndUtc < DateTime.UtcNow && s.Status == SlotStatus.Open)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, SlotStatus.Closed), token);

                // 3) напоминания о приёмах на ближайшие сутки (здесь — точка интеграции с e-mail/SMS)
            }
            catch (OperationCanceledException) { break; }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Сбой в фоновой задаче обслуживания записей");
            }

            await Task.Delay(TimeSpan.FromMinutes(15), token);
        }
    }
}
```

> 💡 **Почему `try/catch` внутри цикла.** Без него одно исключение из БД завершает `while` навсегда — сервис «умирает молча» до перезапуска приложения. Перехват внутри цикла превращает разовый сбой в залогированную ошибку.

### 🖼️ Загрузка изображений (фото врача)
`PhotoUrl` — это **URL**, а не файл. Загрузку фото врача выполняет фронт на внешнее хранилище (S3-совместимое / облако), а в API приходит готовая ссылка. Если нужен серверный upload — добавляется отдельный эндпоинт `POST /api/v1/uploads` с ограничением размера и типа файла.

> 💡 **Почему это проговорено (исправление).** В исходном ТЗ поля-URL были, но не сказано, кто и куда грузит файлы. Без явного решения это всплывает на этапе фронта.

### 🌐 CORS
```csharp
builder.Services.AddCors(o => o.AddPolicy("AllowFront", p => p
    .WithOrigins("http://localhost:5173", "http://localhost:3000")
    .AllowAnyHeader()
    .AllowAnyMethod()));
// ...
app.UseCors("AllowFront");
```

### 🩺 Health checks + Swagger с JWT
```csharp
builder.Services.AddHealthChecks().AddNpgSql(connectionString);
// app.MapHealthChecks("/health");

builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header, Name = "Authorization",
        Type = SecuritySchemeType.ApiKey, Scheme = "Bearer"
    });
    // + SecurityRequirement
});
```

### 🧰 Dependency Injection
```csharp
// Infrastructure/DependencyInjection.cs
public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
{
    services.AddDbContext<AppDbContext>(opt =>
        opt.UseNpgsql(config.GetConnectionString("Default")));

    services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
    services.AddScoped<IJwtService, JwtService>();
    services.AddScoped<ICacheService, CacheService>();
    services.AddScoped<ICurrentUser, CurrentUser>();          // Id/роль из HttpContext
    services.AddHttpContextAccessor();
    services.AddHostedService<AppointmentMaintenanceService>();
    services.AddMemoryCache();
    return services;
}

// Application/DependencyInjection.cs
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    services.AddScoped<DoctorService>();
    services.AddScoped<SlotService>();
    services.AddScoped<AppointmentService>();
    services.AddScoped<SpecialtyService>();
    services.AddScoped<MedicalServiceService>();
    services.AddScoped<AuthService>();
    services.AddScoped<StatisticsService>();
    services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();
    return services;
}
```

---

## 🗄️ 14. База данных, индексы, каскады и миграции

### Строка подключения (`appsettings.json`)
```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=clinicDb;Username=postgres;Password=__SET_IN_SECRETS__"
  },
  "JwtSettings": {
    "Key": "__SET_IN_SECRETS__",
    "Issuer": "ClinicAppointments",
    "Audience": "ClinicUsers",
    "AccessMinutes": 15,
    "RefreshDays": 7
  },
  "BookingPolicy": {
    "BookingLeadMinutes": 30,
    "CancellationWindowHours": 2
  }
}
```

> ⚠️ **Безопасность.** Пароль БД и JWT-ключ (≥ 32 символа для HMAC-SHA256) хранятся в **User Secrets** (dev) или **переменных окружения** (prod), а не в `appsettings.json`. В файле — только плейсхолдеры.

### Обработка времени (Npgsql + UTC) — обязательно
Npgsql маппит `DateTime` на `timestamp with time zone` и **требует `Kind == Utc`** при записи, иначе исключение в рантайме. Дата из JSON приходит с `Kind == Unspecified`.

```csharp
var utc = DateTime.SpecifyKind(input, DateTimeKind.Utc);   // если время уже в UTC
// либо input.ToUniversalTime() — если клиент прислал локальное.
```

> 💡 **Почему это критично в клинике.** Слоты и приёмы — это время. Ошибка в часовых поясах = пациент пришёл не в тот час. Храните всё в UTC, конвертируйте в локальное только на фронте. Не используйте `EnableLegacyTimestampBehavior` — он маскирует проблему.

### Индексы (под основные запросы)
```csharp
// Appointment
builder.HasIndex(a => a.PatientId);                              // "мои записи"
builder.HasIndex(a => new { a.SlotId, a.PatientId })             // запрет дублей (Booked)
       .IsUnique().HasFilter("\"Status\" = 0");
builder.HasIndex(a => a.SlotId);                                 // записи на слот

// Slot
builder.HasIndex(s => s.DoctorId);                              // расписание врача
builder.HasIndex(s => new { s.DoctorId, s.StartUtc });          // слоты врача на дату
builder.HasIndex(s => s.Status);                               // каталог только Open
builder.Property(s => s.RowVersion).IsRowVersion();            // оптимистичная блокировка (xmin)

// RefreshToken
builder.HasIndex(t => t.TokenHash).IsUnique();                 // поиск по хэшу
builder.HasIndex(t => t.UserId);
```

### Стратегии каскадов (`OnDelete`) — обязательно задать явно
```csharp
// Appointment → Slot: запрет удаления слота с записями
builder.HasOne(a => a.Slot).WithMany(s => s.Appointments)
       .HasForeignKey(a => a.SlotId).OnDelete(DeleteBehavior.Restrict);

// Appointment → Patient: запрет каскадного удаления (история сохраняется)
builder.HasOne(a => a.Patient).WithMany(u => u.Appointments)
       .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);

// Slot → Doctor: запрет удаления врача со слотами (используем soft-delete)
builder.HasOne(s => s.Doctor).WithMany(d => d.Slots)
       .HasForeignKey(s => s.DoctorId).OnDelete(DeleteBehavior.Restrict);

// RefreshToken → User: при удалении пользователя токены чистятся
builder.HasOne(t => t.User).WithMany(u => u.RefreshTokens)
       .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
```

> 💡 **Почему явные каскады (исправление).** В исходном ТЗ стратегии удаления не описаны, EF подставит дефолт, который может молча снести данные каскадом или упасть на FK при первой же миграции. Для медицинской истории по умолчанию выбираем `Restrict` и удаляем мягко через статусы/`IsActive`.

### Стабильная сортировка пагинации — обязательно
```csharp
var query = _db.Doctors.Where(...).OrderBy(d => d.FullName).ThenBy(d => d.Id);  // детерминированный ключ
var page = await query.Skip((p - 1) * size).Take(size).ToListAsync(ct);
```

> 💡 **Почему важна (исправление).** Без явного `OrderBy` PostgreSQL не гарантирует стабильный порядок строк между запросами — одна запись может оказаться сразу на двух страницах, а другая «пропасть». Добавляем уникальный хвост (`Id`) как tie-breaker.

### Расширенно (опционально): запрет пересекающихся приёмов у пациента
Чтобы пациент не записался на два пересекающихся по времени слота, в PostgreSQL можно повесить `EXCLUDE`-ограничение с `btree_gist` по диапазону `[StartUtc, EndUtc)` и `PatientId` среди активных записей. Это более продвинутый уровень и реализуется raw-SQL в миграции.

### Команды миграций (EF Core)
```bash
dotnet ef migrations add InitialCreate \
  --project src/ClinicAppointments.Infrastructure \
  --startup-project src/ClinicAppointments.Web

dotnet ef database update \
  --project src/ClinicAppointments.Infrastructure \
  --startup-project src/ClinicAppointments.Web
```

### Авто-применение при старте + сидинг
```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);   // админ + специальности + пара врачей + услуги
}
```

---

## 🌐 15. REST API — полный список эндпоинтов

| Метод | URL | Роль | Описание |
|---|---|---|---|
| POST | `/api/v1/auth/register` | — | Регистрация (роль Patient) |
| POST | `/api/v1/auth/login` | — | Вход, выдача access + refresh |
| POST | `/api/v1/auth/refresh` | — | Обновление токенов (ротация) |
| POST | `/api/v1/auth/logout` | Любой | Отзыв refresh-токена |
| GET | `/api/v1/specialties` | Любой | Список специальностей |
| POST | `/api/v1/specialties` | Admin | Добавить специальность |
| PUT | `/api/v1/specialties/{id}` | Admin | Редактировать |
| GET | `/api/v1/services` | Любой | Список услуг |
| POST | `/api/v1/services` | Admin | Добавить услугу |
| PUT | `/api/v1/services/{id}` | Admin | Редактировать |
| GET | `/api/v1/doctors` | Любой | Каталог (search, specialtyId, page, pageSize) |
| GET | `/api/v1/doctors/{id}` | Любой | Карточка врача |
| GET | `/api/v1/doctors/{id}/slots` | Любой | Свободные слоты врача (date) |
| POST | `/api/v1/doctors` | Admin | Создать врача |
| PUT | `/api/v1/doctors/{id}` | Admin | Редактировать |
| DELETE | `/api/v1/doctors/{id}` | Admin | Отключить (soft при наличии истории) |
| GET | `/api/v1/doctors/{id}/appointments` | Admin | Записи на враче |
| POST | `/api/v1/slots` | Admin | Создать слот |
| POST | `/api/v1/slots/generate` | Admin | Сгенерировать слоты на день |
| PATCH | `/api/v1/slots/{id}/close` | Admin | Закрыть слот |
| GET | `/api/v1/slots/mine` | Doctor | Слоты текущего врача |
| POST | `/api/v1/appointments` | Patient | Записаться на приём |
| GET | `/api/v1/appointments/my` | Patient | Мои записи |
| PATCH | `/api/v1/appointments/{id}/cancel` | Patient | Отменить свою запись |
| GET | `/api/v1/appointments/mine` | Doctor | Мои пациенты (приёмы врача) |
| PATCH | `/api/v1/appointments/{id}/complete` | Doctor | Закрыть приём + заметки |
| PATCH | `/api/v1/appointments/{id}/no-show` | Doctor | Отметить неявку |
| GET | `/api/v1/appointments/all` | Admin | Все записи |
| GET | `/api/v1/statistics` | Admin | Статистика (кэш 5 мин) |

> 💡 **Почему `/api/v1/` (исправление).** Версионирование URL дёшево заложить сразу и дорого вводить потом, когда контракт уже используется фронтом.

---

## 🎨 16. Фронтенд — требования

Современный, спокойный, доступный интерфейс медицинского сервиса.

### Дизайн
- **Клинический стиль:** спокойные сине-зелёные/бирюзовые акценты (`#0EA5E9`, `#14B8A6`), много воздуха, скруглённые карточки, мягкие тени; чистый, не «кричащий».
- **Шрифты:** Inter / Manrope.
- **Тёмная и светлая темы.**
- **Адаптивность:** mobile-first, CSS Grid / Flexbox.
- **Доступность:** аудитория включает пожилых пациентов — крупные кликабельные зоны, высокий контраст, понятные подписи, поддержка клавиатуры.

### Экраны
1. **Каталог врачей** — карточки (фото, ФИО, специальность, кабинет, ближайший свободный слот), поиск, фильтр-чипы по специальностям.
2. **Карточка врача** — биография, специальность, **календарь/сетка свободных слотов** по датам; кнопка «Записаться» (заблокирована для прошедших/занятых слотов).
3. **Запись на приём** — выбор слота + услуги + поле жалобы; подтверждение.
4. **Мои записи** (Patient) — вкладки «предстоящие/прошедшие», бейдж статуса, кнопка «Отменить» (скрыта/заблокирована вне окна отмены).
5. **День врача** (Doctor) — список приёмов на дату, действия «Приём состоялся» (+заметки) / «Неявка».
6. **Админ-панель:**
   - управление врачами, специальностями, услугами (CRUD, модалки);
   - **генератор слотов** на день (рабочие часы → сетка слотов);
   - просмотр всех записей и записей по врачу;
   - **дашборд:** карточки-счётчики (всего записей, пациентов, активных врачей) + **графики** (загруженность врачей — bar chart; записи по специальностям — donut; распределение по статусам — например Chart.js / Recharts).

### Статусы записи — цветовые бейджи
| Статус | Цвет |
|---|---|
| Booked | 🔵 синий |
| Completed | 🟢 зелёный |
| Cancelled | 🔴 красный |
| NoShow | 🟠 оранжевый |

### Варианты реализации
- **Вариант A (монолит MVC):** Razor Views + современный CSS + Alpine.js / vanilla JS.
- **Вариант B (SPA):** отдельный фронт React/Vue, бэкенд как чистый Web API (CORS настроен).

---

## ✅ 17. Чеклист реализации

- [ ] Создать solution из 4 проектов (Domain, Application, Infrastructure, Web)
- [ ] Описать сущности и enum-ы в Domain (вкл. AppointmentSlot, RefreshToken, RowVersion)
- [ ] Настроить `AppDbContext` + конфигурации + индексы + check-constraint + **явные `OnDelete`**
- [ ] Подключить Npgsql, строку подключения (`clinicDb`), нормализацию UTC
- [ ] Реализовать репозитории + UnitOfWork + `ICurrentUser`
- [ ] Реализовать DTO + extension-маппинг + `PagedList<T>` со **стабильной сортировкой**
- [ ] Написать сервисы Application с бизнес-логикой
- [ ] **Запись на приём через атомарный `ExecuteUpdateAsync` в явной транзакции**
- [ ] **Запрет дублей через частичный уникальный индекс (Booked)**
- [ ] **Проверка владения ресурсом (IDOR) во всех операциях по `id`**
- [ ] Машина состояний записи (Booked → Completed | Cancelled | NoShow)
- [ ] Отмена записи с возвратом места **в транзакции** + окно отмены
- [ ] Завершение приёма врачом + заметки; отметка неявки
- [ ] Soft-delete/закрытие врача и слота при наличии истории
- [ ] Настроить JWT (access) + **refresh с ротацией, хэшированием и детекцией повторного использования** + logout
- [ ] Роли Admin/Doctor/Patient + `doctorId` в claim
- [ ] FluentValidation (вкл. правила пароля и времени слотов)
- [ ] Rate limiting на auth-эндпоинты
- [ ] Подключить Serilog (без логирования мед. данных)
- [ ] ExceptionHandlingMiddleware → ProblemDetails (**400/403/404/500**)
- [ ] Кэширование статистики/специальностей/услуг
- [ ] BackgroundService с try/catch внутри цикла (чистка токенов, закрытие слотов, напоминания)
- [ ] Настроить CORS, Health checks, Swagger с Authorize, **версионирование `/api/v1`**
- [ ] Зарегистрировать всё в DI
- [ ] Создать и применить миграции
- [ ] Сидинг: админ + специальности + врачи + услуги
- [ ] API-контроллеры с `[Authorize(Roles=...)]` + проверка владельца
- [ ] Фронтенд: каталог врачей, карточка/слоты, запись, мои записи, день врача, админ-дашборд с графиками
- [ ] **Тесты:** интеграционный тест гонки на последний слот + тесты владения ресурсом + ротации токенов

> 💡 **Почему тесты в чеклисте (исправление).** В исходном ТЗ была папка `tests/`, но ни одного требования к покрытию. Минимум: гонка двойного бронирования (главная фишка системы), проверка владения ресурсом и ротация refresh-токенов — самые дорогие в случае бага места.

---

## 🚀 18. Порядок запуска

```bash
# 1. поднять PostgreSQL (пример через docker)
docker run --name pg -e POSTGRES_PASSWORD=ВАШ_ПАРОЛЬ -e POSTGRES_DB=clinicDb -p 5432:5432 -d postgres

# 2. задать секреты (dev)
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=clinicDb;Username=postgres;Password=ВАШ_ПАРОЛЬ" --project src/ClinicAppointments.Web
dotnet user-secrets set "JwtSettings:Key" "ДЛИННЫЙ_СЛУЧАЙНЫЙ_КЛЮЧ_МИН_32_СИМВОЛА" --project src/ClinicAppointments.Web

# 3. применить миграции
dotnet ef database update --project src/ClinicAppointments.Infrastructure --startup-project src/ClinicAppointments.Web

# 4. запустить
dotnet run --project src/ClinicAppointments.Web

# Swagger: /swagger   ·   Health: /health
```

---

## 📌 19. Кратко: что улучшено относительно курсовой версии

| Решение | Какую проблему закрывает |
|---|---|
| Атомарный декремент мест + транзакция + check-constraint | **Двойное бронирование слота** при параллельных запросах |
| Частичный уникальный индекс `(SlotId, PatientId)` для Booked | Двойная запись на слот при гонке, повтор после отмены разрешён |
| **Проверка владения ресурсом (IDOR)** | Отмена/изменение чужих записей по подставленному `id` |
| **Refresh: ротация + хэш + детекция повторного использования + logout** | Невозможность отозвать украденный токен, токены в открытом виде |
| Транзакция при **отмене** (статус + возврат места) | Потеря места, если инкремент `FreeSpots` упал после смены статуса |
| Машина состояний `AppointmentStatus` (вкл. NoShow) | Нелегальные переходы, «воскрешение» отменённой записи |
| Окно отмены + запрет записи на прошедший слот | «Сгорающие» в последний момент слоты, запись в прошлое |
| Роли Admin/Doctor/Patient + `doctorId` в claim | Врач как действующее лицо, предметная проверка владения |
| Явные `OnDelete` (`Restrict`) + soft-delete врача/слота | Каскадная потеря медицинской истории, падение на FK |
| **Стабильная сортировка пагинации** | Дубли/пропуски записей между страницами |
| Раздельные исключения → 400/403/404/500 | Все ошибки сводились к 400, фронт не различал случаи |
| Версионирование `/api/v1` | Изменение контракта после релиза без поломки фронта |
| UTC-нормализация для Npgsql | Падение `SaveChanges`; ошибки часовых поясов в расписании |
| Индексы под запросы расписания/каталога/статистики | Деградация на объёме |
| Эндпоинты CRUD специальностей/услуг + удаление | Функциональные дыры исходного списка |
| Явные требования к тестам (гонка, владение, токены) | Отсутствие критериев покрытия |
| try/catch в BackgroundService | «Тихая смерть» фоновой задачи при одной ошибке БД |

> **Готово.** ТЗ покрывает: Clean Architecture, MVC, EF Core + PostgreSQL, JWT с ротацией refresh-токенов и проверкой владения, валидацию, Serilog, middleware с ProblemDetails и корректными кодами, кэширование, BackgroundService, простой маппинг, CORS, индексы, явные каскады, миграции, DTO, DI и современный доступный фронтенд с графиками — с особым вниманием к корректному конкурентному бронированию слотов и защите персональных данных пациентов.
