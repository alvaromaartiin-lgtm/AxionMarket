using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Repositories;

public class ConteoCajaRepository : GenericRepository<ConteoCaja>, IConteoCajaRepository
{
    public ConteoCajaRepository(AxionMarketDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<ConteoCaja>> ObtenerPorRangoFechasAsync(DateTime inicio, DateTime fin)
    {
        return await DbSet
            .Include(c => c.Empleado)
            .Where(c => c.Fecha >= inicio && c.Fecha < fin)
            .OrderByDescending(c => c.Fecha)
            .ToListAsync();
    }
}
