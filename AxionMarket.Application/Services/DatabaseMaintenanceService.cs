using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class DatabaseMaintenanceService : IDatabaseMaintenanceService
{
    private readonly IAxionMarketDbContext _context;

    public DatabaseMaintenanceService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<Result> VacuumAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.ExecuteSqlRawAsync("VACUUM;", cancellationToken);
        return Result.Success("Base de datos optimizada");
    }
}
