using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Repositories;

public class MovimientoCajaRepository : GenericRepository<MovimientoCaja>, IMovimientoCajaRepository
{
    public MovimientoCajaRepository(AxionMarketDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<MovimientoCaja>> ObtenerPorRangoFechasAsync(DateTime inicio, DateTime fin)
    {
        return await DbSet
            .Include(m => m.Empleado)
            .Where(m => m.Fecha >= inicio && m.Fecha < fin)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }
}
