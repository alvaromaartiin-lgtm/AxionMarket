namespace AxionMarket.Application.Interfaces;

public interface IAuditService
{
    Task RecordAsync(Guid userId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default);
}
