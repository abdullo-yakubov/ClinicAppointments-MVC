using ClinicAppointments.Application.Common.Interfaces;
using ClinicAppointments.Application.DTOs.Auth;
using ClinicAppointments.Domain.Entities;
using ClinicAppointments.Domain.Enums;
using ClinicAppointments.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Application.Services;

public sealed class AuthService
{
    private readonly IClinicDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(IClinicDbContext db, IPasswordHasher passwordHasher, IJwtService jwtService)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email, ct))
            throw new DomainException("Пользователь с таким email уже зарегистрирован.");

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = dto.Email,
            FullName = dto.FullName,
            Phone = dto.Phone,
            PasswordHash = _passwordHasher.Hash(dto.Password),
            Role = UserRole.Patient,
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);

        var (rawRefresh, refreshEntity) = _jwtService.GenerateRefreshToken(user.Id);
        _db.RefreshTokens.Add(refreshEntity);

        await _db.SaveChangesAsync(ct);

        var access = _jwtService.GenerateAccessToken(user);
        return new AuthResultDto(access, rawRefresh, user.Role.ToString(), user.FullName,
            DateTime.UtcNow.AddMinutes(15));
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email, ct);
        if (user is null || !_passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new DomainException("Неверный email или пароль.");

        if (!user.IsActive)
            throw new DomainException("Аккаунт деактивирован.");

        var (rawRefresh, refreshEntity) = _jwtService.GenerateRefreshToken(user.Id);
        _db.RefreshTokens.Add(refreshEntity);
        await _db.SaveChangesAsync(ct);

        var access = _jwtService.GenerateAccessToken(user);
        return new AuthResultDto(access, rawRefresh, user.Role.ToString(), user.FullName,
            DateTime.UtcNow.AddMinutes(15));
    }

    public async Task<AuthResultDto> RefreshAsync(RefreshDto dto, CancellationToken ct = default)
    {
        var hash = _jwtService.HashToken(dto.RefreshToken);
        var stored = await _db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash, ct)
            ?? throw new ForbiddenException("Недействительный токен.");

        if (stored.RevokedAt is not null)
        {
            await RevokeChainAsync(stored, ct);
            throw new ForbiddenException("Токен скомпрометирован. Войдите заново.");
        }

        if (!stored.IsActive)
            throw new ForbiddenException("Токен истёк.");

        var (rawNew, newEntity) = _jwtService.GenerateRefreshToken(stored.UserId);
        stored.RevokedAt = DateTime.UtcNow;
        stored.ReplacedByTokenId = newEntity.Id;
        _db.RefreshTokens.Add(newEntity);
        await _db.SaveChangesAsync(ct);

        var access = _jwtService.GenerateAccessToken(stored.User);
        return new AuthResultDto(access, rawNew, stored.User.Role.ToString(), stored.User.FullName,
            DateTime.UtcNow.AddMinutes(15));
    }

    public async Task LogoutAsync(LogoutDto dto, CancellationToken ct = default)
    {
        var hash = _jwtService.HashToken(dto.RefreshToken);
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (token is null) return;
        token.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    private async Task RevokeChainAsync(RefreshToken token, CancellationToken ct)
    {
        var current = token;
        while (current.ReplacedByTokenId is { } nextId)
        {
            var next = await _db.RefreshTokens.FindAsync(new object[] { nextId }, ct);
            if (next is null) break;
            next.RevokedAt = DateTime.UtcNow;
            current = next;
        }
        await _db.SaveChangesAsync(ct);
    }
}
