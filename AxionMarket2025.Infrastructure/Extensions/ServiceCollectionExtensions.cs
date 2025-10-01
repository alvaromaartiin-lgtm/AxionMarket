using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Application.Contracts.Services;
using AxionMarket2025.Application.Services.Almacen;
using AxionMarket2025.Application.Services.Articulos;
using AxionMarket2025.Application.Services.Caja;
using AxionMarket2025.Application.Services.Clientes;
using AxionMarket2025.Application.Services.Configuracion;
using AxionMarket2025.Application.Services.Empleados;
using AxionMarket2025.Application.Services.Proveedores;
using AxionMarket2025.Application.Services.Reportes;
using AxionMarket2025.Application.Services.Ventas;
using AxionMarket2025.Infrastructure.Persistence;
using AxionMarket2025.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AxionMarket2025.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AxionMarket") ?? "Data Source=axionmarket2025.db";

        services.AddDbContext<AxionMarketDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        services.AddScoped<IArticuloRepository, ArticuloRepository>();
        services.AddScoped<IVentaRepository, VentaRepository>();
        services.AddScoped<IMovimientoCajaRepository, MovimientoCajaRepository>();
        services.AddScoped<IMovimientoAlmacenRepository, MovimientoAlmacenRepository>();
        services.AddScoped<IConteoCajaRepository, ConteoCajaRepository>();
        services.AddScoped<IReporteRepository, ReporteRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IArticuloService, ArticuloService>();
        services.AddScoped<IClienteService, ClienteService>();
        services.AddScoped<IProveedorService, ProveedorService>();
        services.AddScoped<IEmpleadoService, EmpleadoService>();
        services.AddScoped<IVentaService, VentaService>();
        services.AddScoped<IAlmacenService, AlmacenService>();
        services.AddScoped<ICajaService, CajaService>();
        services.AddScoped<IReporteService, ReporteService>();
        services.AddScoped<IConfiguracionService, ConfiguracionService>();

        return services;
    }
}
