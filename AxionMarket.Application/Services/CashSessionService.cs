using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class CashSessionService : ICashSessionService
{
    private readonly IAxionMarketDbContext _context;
    private readonly IAuditService _auditService;

    public CashSessionService(IAxionMarketDbContext context, IAuditService auditService)
    {
        _context = context;
        _auditService = auditService;
    }

    public async Task<Result<CashSession>> OpenSessionAsync(Guid userId, decimal openingAmount, CancellationToken cancellationToken = default)
    {
        var activeSession = await _context.CashSessions.FirstOrDefaultAsync(cs => cs.IsOpen, cancellationToken);
        if (activeSession is not null)
        {
            return Result<CashSession>.Failure("Ya existe una caja abierta");
        }

        var session = new CashSession
        {
            Id = Guid.NewGuid(),
            OpenedByUserId = userId,
            OpeningAmount = openingAmount,
            ClosingAmount = 0,
            OpenedAt = DateTime.UtcNow,
            IsOpen = true
        };

        _context.CashSessions.Add(session);
        _context.CashMovements.Add(new CashMovement
        {
            Id = Guid.NewGuid(),
            CashSessionId = session.Id,
            Amount = openingAmount,
            Description = "Apertura de caja",
            MovementType = CashMovementType.Opening,
            OccurredAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);
        await _auditService.RecordAsync(userId, "CASH_OPEN", nameof(CashSession), session.Id.ToString(), $"Apertura con {openingAmount:0.00}", cancellationToken);
        return Result<CashSession>.Success(session, "Caja abierta");
    }

    public async Task<Result<CashSession>> CloseSessionAsync(Guid sessionId, Guid userId, decimal closingAmount, CancellationToken cancellationToken = default)
    {
        var session = await _context.CashSessions.Include(cs => cs.Movements).FirstOrDefaultAsync(cs => cs.Id == sessionId && cs.IsOpen, cancellationToken);
        if (session is null)
        {
            return Result<CashSession>.Failure("No hay caja abierta");
        }

        session.IsOpen = false;
        session.ClosedAt = DateTime.UtcNow;
        session.ClosedByUserId = userId;
        session.ClosingAmount = closingAmount;

        _context.CashMovements.Add(new CashMovement
        {
            Id = Guid.NewGuid(),
            CashSessionId = session.Id,
            Amount = -closingAmount,
            Description = "Cierre de caja",
            MovementType = CashMovementType.Closing,
            OccurredAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);
        await _auditService.RecordAsync(userId, "CASH_CLOSE", nameof(CashSession), session.Id.ToString(), $"Cierre con {closingAmount:0.00}", cancellationToken);
        return Result<CashSession>.Success(session, "Caja cerrada");
    }

    public async Task<Result<CashMovement>> RegisterMovementAsync(Guid sessionId, Guid userId, decimal amount, string description, CashMovementType type, CancellationToken cancellationToken = default)
    {
        var session = await _context.CashSessions.FirstOrDefaultAsync(cs => cs.Id == sessionId && cs.IsOpen, cancellationToken);
        if (session is null)
        {
            return Result<CashMovement>.Failure("Debe abrir la caja");
        }

        var movement = new CashMovement
        {
            Id = Guid.NewGuid(),
            CashSessionId = session.Id,
            Amount = amount,
            Description = description,
            MovementType = type,
            OccurredAt = DateTime.UtcNow
        };

        _context.CashMovements.Add(movement);
        await _context.SaveChangesAsync(cancellationToken);
        await _auditService.RecordAsync(userId, "CASH_MOVEMENT", nameof(CashMovement), movement.Id.ToString(), description, cancellationToken);
        return Result<CashMovement>.Success(movement, "Movimiento registrado");
    }

    public async Task<Result<CashSummaryDto>> GetDailySummaryAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        var start = date.Date;
        var end = start.AddDays(1);

        var session = await _context.CashSessions
            .Include(cs => cs.Movements)
            .Include(cs => cs.Sales)
            .ThenInclude(s => s.Payments)
            .FirstOrDefaultAsync(cs => cs.OpenedAt >= start && cs.OpenedAt < end, cancellationToken);

        if (session is null)
        {
            return Result<CashSummaryDto>.Failure("No hay sesión para la fecha indicada");
        }

        var salesTotal = session.Sales.Where(s => !s.IsVoided).Sum(s => s.Total);
        var cashIn = session.Movements.Where(m => m.Amount > 0 && m.MovementType == CashMovementType.CashIn).Sum(m => m.Amount);
        var cashOut = session.Movements.Where(m => m.Amount < 0 && m.MovementType == CashMovementType.CashOut).Sum(m => m.Amount);
        var difference = session.OpeningAmount + session.Movements.Sum(m => m.Amount) - session.ClosingAmount;

        var summary = new CashSummaryDto(session.Id, session.OpenedAt, session.ClosedAt, session.OpeningAmount, session.ClosingAmount, salesTotal, cashIn, Math.Abs(cashOut), difference);
        return Result<CashSummaryDto>.Success(summary);
    }

    public async Task<Result<CashSession>> GetActiveSessionAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var session = await _context.CashSessions.FirstOrDefaultAsync(cs => cs.IsOpen, cancellationToken);
        return session is null
            ? Result<CashSession>.Failure("No hay caja abierta")
            : Result<CashSession>.Success(session);
    }
}
