using System.Threading.Tasks;
using AxionMarket2025.Domain.Entities;

namespace AxionMarket2025.Application.Contracts.Persistence;

public interface IUnitOfWork
{
    IArticuloRepository Articulos { get; }
    IGenericRepository<FamiliaArticulo> Familias { get; }
    IGenericRepository<Cliente> Clientes { get; }
    IGenericRepository<Proveedor> Proveedores { get; }
    IGenericRepository<Empleado> Empleados { get; }
    IVentaRepository Ventas { get; }
    IGenericRepository<LineaVenta> LineasVenta { get; }
    IGenericRepository<Factura> Facturas { get; }
    IGenericRepository<Ticket> Tickets { get; }
    IMovimientoCajaRepository MovimientosCaja { get; }
    IMovimientoAlmacenRepository MovimientosAlmacen { get; }
    IConteoCajaRepository ConteosCaja { get; }
    IGenericRepository<ConfiguracionSistema> Configuraciones { get; }
    IGenericRepository<ConfiguracionDispositivo> Dispositivos { get; }
    IGenericRepository<RegistroAcceso> RegistrosAcceso { get; }
    IReporteRepository Reportes { get; }
    Task<int> GuardarCambiosAsync();
}
