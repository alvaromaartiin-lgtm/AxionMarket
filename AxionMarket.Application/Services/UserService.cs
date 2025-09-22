using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using AxionMarket.Application.Security;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class UserService : IUserService
{
    private readonly IAxionMarketDbContext _context;
    private readonly IAuditService _auditService;

    public UserService(IAxionMarketDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<Result<User>> CreateAsync(string username, string displayName, string password, UserRole role, CancellationToken cancellationToken = default)
    {
        if (await _context.Users.AnyAsync(u => u.Username == username, cancellationToken))
        {
            return Result<User>.Failure("El usuario ya existe");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            DisplayName = displayName,
            PasswordHash = PasswordHasher.Hash(password),
            Role = role,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);
        await _auditService.RecordAsync(user.Id, "USER_CREATE", nameof(User), user.Id.ToString(), username, cancellationToken);
        return Result<User>.Success(user, "Usuario creado");
    }

    public async Task<Result<User>> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username && u.IsActive, cancellationToken);
        if (user is null)
        {
            return Result<User>.Failure("Credenciales inválidas");
        }

        if (!PasswordHasher.Verify(password, user.PasswordHash))
        {
            return Result<User>.Failure("Credenciales inválidas");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        return Result<User>.Success(user);
    }

    public async Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user is null)
        {
            return Result.Failure("Usuario no encontrado");
        }

        if (!PasswordHasher.Verify(currentPassword, user.PasswordHash))
        {
            return Result.Failure("La contraseña actual no es correcta");
        }

        user.PasswordHash = PasswordHasher.Hash(newPassword);
        await _context.SaveChangesAsync(cancellationToken);
        await _auditService.RecordAsync(userId, "USER_PASSWORD_CHANGE", nameof(User), user.Id.ToString(), "Cambio de contraseña", cancellationToken);
        return Result.Success("Contraseña actualizada");
    }
}
