using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Repositories;

public class ReporteRepository : IReporteRepository
{
    private readonly AxionMarketDbContext _context;

    public ReporteRepository(AxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<Venta>> ObtenerVentasAsync(DateTime? inicio, DateTime? fin)
    {
        var query = _context.Ventas
            .Include(v => v.Empleado)
            .Include(v => v.Cliente)
            .Include(v => v.Lineas).ThenInclude(l => l.Articulo)
            .Include(v => v.Ticket)
            .Include(v => v.Factura)
            .AsQueryable();

        if (inicio.HasValue)
        {
            query = query.Where(v => v.Fecha >= inicio.Value);
        }

        if (fin.HasValue)
        {
            query = query.Where(v => v.Fecha < fin.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyCollection<MovimientoCaja>> ObtenerMovimientosCajaAsync(DateTime? inicio, DateTime? fin)
    {
        var query = _context.MovimientosCaja
            .Include(m => m.Empleado)
            .AsQueryable();

        if (inicio.HasValue)
        {
            query = query.Where(m => m.Fecha >= inicio.Value);
        }

        if (fin.HasValue)
        {
            query = query.Where(m => m.Fecha < fin.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyCollection<MovimientoAlmacen>> ObtenerMovimientosAlmacenAsync(DateTime? inicio, DateTime? fin)
    {
        var query = _context.MovimientosAlmacen
            .Include(m => m.Articulo)
            .Include(m => m.Empleado)
            .Include(m => m.Proveedor)
            .AsQueryable();

        if (inicio.HasValue)
        {
            query = query.Where(m => m.Fecha >= inicio.Value);
        }

        if (fin.HasValue)
        {
            query = query.Where(m => m.Fecha < fin.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyCollection<Factura>> ObtenerFacturasAsync(DateTime? inicio, DateTime? fin)
    {
        var query = _context.Facturas
            .Include(f => f.Cliente)
            .Include(f => f.Venta)
            .AsQueryable();

        if (inicio.HasValue)
        {
            query = query.Where(f => f.Fecha >= inicio.Value);
        }

        if (fin.HasValue)
        {
            query = query.Where(f => f.Fecha < fin.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyCollection<Ticket>> ObtenerTicketsAsync(DateTime? inicio, DateTime? fin, bool soloPendientes)
    {
        var query = _context.Tickets.AsQueryable();
        if (inicio.HasValue)
        {
            query = query.Where(t => t.Fecha >= inicio.Value);
        }

        if (fin.HasValue)
        {
            query = query.Where(t => t.Fecha < fin.Value);
        }

        if (soloPendientes)
        {
            query = query.Where(t => t.Pendiente);
        }

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyCollection<Articulo>> ObtenerArticulosAsync()
    {
        return await _context.Articulos.Include(a => a.Familia).ToListAsync();
    }

    public async Task<IReadOnlyCollection<Cliente>> ObtenerClientesAsync()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<IReadOnlyCollection<Proveedor>> ObtenerProveedoresAsync()
    {
        return await _context.Proveedores.ToListAsync();
    }

    public async Task<IReadOnlyCollection<ConteoCaja>> ObtenerArqueosAsync(DateTime? inicio, DateTime? fin)
    {
        var query = _context.ConteosCaja
            .Include(c => c.Empleado)
            .AsQueryable();

        if (inicio.HasValue)
        {
            query = query.Where(c => c.Fecha >= inicio.Value);
        }

        if (fin.HasValue)
        {
            query = query.Where(c => c.Fecha < fin.Value);
        }

        return await query.ToListAsync();
    }
}
