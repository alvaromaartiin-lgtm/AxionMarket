using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Repositories;

public class VentaRepository : GenericRepository<Venta>, IVentaRepository
{
    public VentaRepository(AxionMarketDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<Venta>> ObtenerVentasDelDiaAsync(DateTime fecha)
    {
        var inicio = fecha.Date;
        var fin = inicio.AddDays(1);
        return await DbSet
            .Include(v => v.Empleado)
            .Include(v => v.Cliente)
            .Include(v => v.Lineas).ThenInclude(l => l.Articulo)
            .Include(v => v.Ticket)
            .Include(v => v.Factura)
            .Where(v => v.Fecha >= inicio && v.Fecha < fin)
            .OrderByDescending(v => v.Fecha)
            .ToListAsync();
    }

    public async Task<Venta?> ObtenerVentaCompletaAsync(Guid id)
    {
        return await DbSet
            .Include(v => v.Empleado)
            .Include(v => v.Cliente)
            .Include(v => v.Lineas).ThenInclude(l => l.Articulo)
            .Include(v => v.Ticket)
            .Include(v => v.Factura)
            .FirstOrDefaultAsync(v => v.Id == id);
    }
}
