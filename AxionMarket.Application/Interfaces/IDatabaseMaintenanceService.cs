using AxionMarket.Application.Common;

namespace AxionMarket.Application.Interfaces;

public interface IDatabaseMaintenanceService
{
    Task<Result> VacuumAsync(CancellationToken cancellationToken = default);
}
