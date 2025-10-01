using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Persistence;

namespace AxionMarket2025.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AxionMarketDbContext _context;

    public UnitOfWork(
        AxionMarketDbContext context,
        IArticuloRepository articulos,
        IVentaRepository ventas,
        IMovimientoCajaRepository movimientosCaja,
        IMovimientoAlmacenRepository movimientosAlmacen,
        IConteoCajaRepository conteosCaja,
        IReporteRepository reportes)
    {
        _context = context;
        Articulos = articulos;
        Ventas = ventas;
        MovimientosCaja = movimientosCaja;
        MovimientosAlmacen = movimientosAlmacen;
        ConteosCaja = conteosCaja;
        Reportes = reportes;
        Familias = new GenericRepository<FamiliaArticulo>(_context);
        Clientes = new GenericRepository<Cliente>(_context);
        Proveedores = new GenericRepository<Proveedor>(_context);
        Empleados = new GenericRepository<Empleado>(_context);
        LineasVenta = new GenericRepository<LineaVenta>(_context);
        Facturas = new GenericRepository<Factura>(_context);
        Tickets = new GenericRepository<Ticket>(_context);
        Configuraciones = new GenericRepository<ConfiguracionSistema>(_context);
        Dispositivos = new GenericRepository<ConfiguracionDispositivo>(_context);
        RegistrosAcceso = new GenericRepository<RegistroAcceso>(_context);
    }

    public IArticuloRepository Articulos { get; }
    public IGenericRepository<FamiliaArticulo> Familias { get; }
    public IGenericRepository<Cliente> Clientes { get; }
    public IGenericRepository<Proveedor> Proveedores { get; }
    public IGenericRepository<Empleado> Empleados { get; }
    public IVentaRepository Ventas { get; }
    public IGenericRepository<LineaVenta> LineasVenta { get; }
    public IGenericRepository<Factura> Facturas { get; }
    public IGenericRepository<Ticket> Tickets { get; }
    public IMovimientoCajaRepository MovimientosCaja { get; }
    public IMovimientoAlmacenRepository MovimientosAlmacen { get; }
    public IConteoCajaRepository ConteosCaja { get; }
    public IGenericRepository<ConfiguracionSistema> Configuraciones { get; }
    public IGenericRepository<ConfiguracionDispositivo> Dispositivos { get; }
    public IGenericRepository<RegistroAcceso> RegistrosAcceso { get; }
    public IReporteRepository Reportes { get; }

    public async Task<int> GuardarCambiosAsync() => await _context.SaveChangesAsync();
}
