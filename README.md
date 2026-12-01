# ClinicAppointments

ClinicAppointments — веб-система для онлайн-записи пациентов в клинику. Проект сочетает Razor/MVC-интерфейс и REST API и позволяет управлять врачами, специальностями, услугами, расписанием, приёмами и статистикой.

## Возможности

- регистрация, вход и выход пользователей;
- роли **Admin**, **Doctor** и **Patient**;
- JWT-аутентификация и refresh-токены;
- просмотр врачей, специальностей и услуг;
- создание и управление слотами записи;
- бронирование, отмена и выполнение приёмов;
- страницы для пациента, врача и администратора;
- отчёты и статистика по приёмам;
- автоматическое заполнение базы тестовыми данными;
- Swagger UI для REST API;
- health-check базы данных;
- Serilog-консольное и файловое логирование;
- встроенный ограничитель частоты запросов.

## Технологический стек

- C# и .NET 10;
- ASP.NET Core MVC и Web API;
- Entity Framework Core 9;
- PostgreSQL и Npgsql;
- JWT Bearer-аутентификация;
- Razor Views, Bootstrap 5 и Bootstrap Icons;
- FluentValidation;
- Serilog;
- BCrypt.Net;
- Swagger / OpenAPI;
- Clean Architecture.

## Архитектура

Решение разделено на четыре слоя:

```text
ClinicAppointments.Web
  MVC-контроллеры, REST API, Razor Views и middleware

ClinicAppointments.Infrastructure
  Entity Framework Core, PostgreSQL, репозитории, JWT,
  кэширование, миграции и фоновые задачи

ClinicAppointments.Application
  сценарии приложения, сервисы, DTO, интерфейсы и валидаторы

ClinicAppointments.Domain
  сущности, перечисления и доменные исключения
```

Зависимости направлены внутрь:

```text
Web -> Infrastructure -> Application -> Domain
```

## Структура проекта

```text
src/
├── ClinicAppointments.Domain/
├── ClinicAppointments.Application/
├── ClinicAppointments.Infrastructure/
└── ClinicAppointments.Web/
    ├── Controllers/
    ├── Views/
    ├── Middleware/
    ├── wwwroot/
    ├── appsettings.json
    └── Program.cs
```

Основные сущности:

- `AppUser`;
- `Specialty`;
- `MedicalService`;
- `Doctor`;
- `AppointmentSlot`;
- `Appointment`;
- `RefreshToken`.

## Требования

- .NET SDK 10;
- PostgreSQL 14 или новее;
- браузер для работы с MVC-интерфейсом.

## Настройка базы данных

В `src/ClinicAppointments.Web/appsettings.json` задаётся строка подключения PostgreSQL:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=clinicDb;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Перед запуском создайте базу `clinicDb` и убедитесь, что PostgreSQL доступен по указанным параметрам.

При старте приложения выполняются:

1. применение EF Core миграций;
2. заполнение базы начальными данными;
3. запуск фонового сервиса сопровождения записей;
4. запуск веб-сервера.

Рекомендуется хранить пароль и JWT-ключ вне репозитория, например в пользовательских secrets:

```powershell
dotnet user-secrets init --project src/ClinicAppointments.Web
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=clinicDb;Username=postgres;Password=YOUR_PASSWORD" --project src/ClinicAppointments.Web
dotnet user-secrets set "JwtSettings:Key" "YOUR_SECRET_KEY_AT_LEAST_32_CHARACTERS" --project src/ClinicAppointments.Web
```

## Запуск

В корне репозитория выполните:

```powershell
dotnet restore
dotnet run --project src/ClinicAppointments.Web/ClinicAppointments.Web.csproj --launch-profile http
```

Приложение будет доступно по адресу:

- MVC: `http://localhost:5186`
- Swagger: `http://localhost:5186/swagger`
- Health check: `http://localhost:5186/health`

Для запуска с HTTPS-профилем:

```powershell
dotnet run --project src/ClinicAppointments.Web/ClinicAppointments.Web.csproj --launch-profile https
```

HTTPS доступен по адресу `https://localhost:7205`.

## Тестовые аккаунты

Пароли добавляются в базу автоматически при заполнении данных:

| Роль | Email | Пароль |
|---|---|---|
| Администратор | `admin@clinic.ru` | `Admin123!` |
| Врач | `ivanov@clinic.ru` | `Doctor123!` |
| Пациент | `smirnova@mail.ru` | `Patient123!` |

Остальные пользователи-врачи используют пароль `Doctor123!`.

## Основные REST-маршруты

| Маршрут | Назначение |
|---|---|
| `api/v1/auth/*` | регистрация, вход, refresh и logout |
| `api/v1/doctors/*` | работа со врачами |
| `api/v1/specialties/*` | работа со специальностями |
| `api/v1/services/*` | работа с медицинскими услугами |
| `api/v1/slots/*` | создание, генерация и закрытие слотов |
| `api/v1/appointments/*` | бронирование и изменение приёмов |
| `api/v1/statistics/*` | получение статистики |

Полный перечень операций доступен через Swagger UI.
