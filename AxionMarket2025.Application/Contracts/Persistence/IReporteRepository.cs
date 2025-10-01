using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Domain.Entities;

namespace AxionMarket2025.Application.Contracts.Persistence;

public interface IReporteRepository
{
    Task<IReadOnlyCollection<Venta>> ObtenerVentasAsync(DateTime? inicio, DateTime? fin);
    Task<IReadOnlyCollection<MovimientoCaja>> ObtenerMovimientosCajaAsync(DateTime? inicio, DateTime? fin);
        Task<IReadOnlyCollection<MovimientoAlmacen>> ObtenerMovimientosAlmacenAsync(DateTime? inicio, DateTime? fin);
        Task<IReadOnlyCollection<Factura>> ObtenerFacturasAsync(DateTime? inicio, DateTime? fin);
        Task<IReadOnlyCollection<Ticket>> ObtenerTicketsAsync(DateTime? inicio, DateTime? fin, bool soloPendientes);
        Task<IReadOnlyCollection<Articulo>> ObtenerArticulosAsync();
        Task<IReadOnlyCollection<Cliente>> ObtenerClientesAsync();
        Task<IReadOnlyCollection<Proveedor>> ObtenerProveedoresAsync();
    Task<IReadOnlyCollection<ConteoCaja>> ObtenerArqueosAsync(DateTime? inicio, DateTime? fin);
}
