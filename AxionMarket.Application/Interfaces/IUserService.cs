using AxionMarket.Application.Common;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface IUserService
{
    Task<Result<User>> CreateAsync(string username, string displayName, string password, Domain.Enums.UserRole role, CancellationToken cancellationToken = default);
    Task<Result<User>> AuthenticateAsync(string username, string password, CancellationToken cancellationToken = default);
    Task<Result> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword, CancellationToken cancellationToken = default);
}
