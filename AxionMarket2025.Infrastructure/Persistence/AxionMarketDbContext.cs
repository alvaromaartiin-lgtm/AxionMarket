using AxionMarket2025.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Persistence;

public class AxionMarketDbContext : DbContext
{
    public AxionMarketDbContext(DbContextOptions<AxionMarketDbContext> options) : base(options)
    {
    }

    public DbSet<Articulo> Articulos => Set<Articulo>();
    public DbSet<FamiliaArticulo> Familias => Set<FamiliaArticulo>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<LineaVenta> LineasVenta => Set<LineaVenta>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<MovimientoCaja> MovimientosCaja => Set<MovimientoCaja>();
    public DbSet<MovimientoAlmacen> MovimientosAlmacen => Set<MovimientoAlmacen>();
    public DbSet<ConteoCaja> ConteosCaja => Set<ConteoCaja>();
    public DbSet<ConfiguracionSistema> Configuraciones => Set<ConfiguracionSistema>();
    public DbSet<ConfiguracionDispositivo> Dispositivos => Set<ConfiguracionDispositivo>();
    public DbSet<RegistroAcceso> RegistrosAcceso => Set<RegistroAcceso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AxionMarketDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
