using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Repositories;

public class MovimientoAlmacenRepository : GenericRepository<MovimientoAlmacen>, IMovimientoAlmacenRepository
{
    public MovimientoAlmacenRepository(AxionMarketDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<MovimientoAlmacen>> ObtenerPorArticuloAsync(Guid articuloId)
    {
        return await DbSet
            .Include(m => m.Articulo)
            .Where(m => m.ArticuloId == articuloId)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();
    }
}
