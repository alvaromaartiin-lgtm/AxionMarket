using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface ICashSessionService
{
    Task<Result<CashSession>> OpenSessionAsync(Guid userId, decimal openingAmount, CancellationToken cancellationToken = default);
    Task<Result<CashSession>> CloseSessionAsync(Guid sessionId, Guid userId, decimal closingAmount, CancellationToken cancellationToken = default);
    Task<Result<CashMovement>> RegisterMovementAsync(Guid sessionId, Guid userId, decimal amount, string description, Domain.Enums.CashMovementType type, CancellationToken cancellationToken = default);
    Task<Result<CashSummaryDto>> GetDailySummaryAsync(DateTime date, CancellationToken cancellationToken = default);
    Task<Result<CashSession>> GetActiveSessionAsync(Guid userId, CancellationToken cancellationToken = default);
}
