using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Services;

public class AuditService : IAuditService
{
    private readonly IAxionMarketDbContext _context;

    public AuditService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task RecordAsync(Guid userId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default)
    {
        var entry = new AuditLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Action = action,
            EntityName = entityName,
            EntityId = entityId,
            Details = details,
            OccurredAt = DateTime.UtcNow
        };

        _context.AuditLogs.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
