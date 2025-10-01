using System;
using System.Linq;
using System.Threading.Tasks;
using AxionMarket2025.Application.Services.Ventas;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Repositories;
using AxionMarket2025.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AxionMarket2025.Tests.Unit;

public class VentaServiceTests
{
    [Fact]
    public async Task ProcesarVentaAsync_GeneraTicketYFactura_CuandoLosDatosSonValidos()
    {
        var (context, connection) = await SqliteContextFactory.CreateContextAsync();
        await using var _ = connection;
        await using var ctx = context;

        var familia = new FamiliaArticulo { Nombre = "Bebidas" };
        var articulo = new Articulo
        {
            Codigo = "REF-001",
            Nombre = "Refresco de cola",
            PrecioVenta = 10m,
            PrecioCosto = 5m,
            Impuesto = 21m,
            Existencias = 10m,
            Familia = familia
        };
        var cliente = new Cliente { Nombre = "Cliente Demo" };
        var empleado = new Empleado { Nombre = "Laura Pérez", Activo = true };

        ctx.Familias.Add(familia);
        ctx.Articulos.Add(articulo);
        ctx.Clientes.Add(cliente);
        ctx.Empleados.Add(empleado);
        await ctx.SaveChangesAsync();

        var unitOfWork = new UnitOfWork(
            ctx,
            new ArticuloRepository(ctx),
            new VentaRepository(ctx),
            new MovimientoCajaRepository(ctx),
            new MovimientoAlmacenRepository(ctx),
            new ConteoCajaRepository(ctx),
            new ReporteRepository(ctx));

        var service = new VentaService(unitOfWork, NullLogger<VentaService>.Instance);
        var lineas = new[] { (articulo.Id, 2m, 1m) };

        var resultado = await service.ProcesarVentaAsync(empleado.Id, cliente.Id, lineas, 30m, generarFactura: true);

        resultado.Exitoso.Should().BeTrue(resultado.Mensaje);
        resultado.Datos.Should().NotBeNull();
        resultado.Datos!.Total.Should().Be(22.99m);
        resultado.Datos.NumeroTicket.Should().NotBeNullOrWhiteSpace();
        resultado.Datos.NumeroFactura.Should().NotBeNullOrWhiteSpace();

        var articuloActualizado = await ctx.Articulos.SingleAsync(a => a.Id == articulo.Id);
        articuloActualizado.Existencias.Should().Be(8m);

        (await ctx.Tickets.CountAsync()).Should().Be(1);
        (await ctx.Facturas.CountAsync()).Should().Be(1);
        (await ctx.MovimientosCaja.CountAsync()).Should().Be(1);
        (await ctx.MovimientosAlmacen.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ProcesarVentaAsync_FallaCuandoNoHayStockSuficiente()
    {
        var (context, connection) = await SqliteContextFactory.CreateContextAsync();
        await using var _ = connection;
        await using var ctx = context;

        var familia = new FamiliaArticulo { Nombre = "Snacks" };
        var articulo = new Articulo
        {
            Codigo = "SN-01",
            Nombre = "Patatas fritas",
            PrecioVenta = 2.5m,
            PrecioCosto = 1.2m,
            Impuesto = 10m,
            Existencias = 1m,
            Familia = familia
        };
        var empleado = new Empleado { Nombre = "Carlos", Activo = true };

        ctx.Familias.Add(familia);
        ctx.Articulos.Add(articulo);
        ctx.Empleados.Add(empleado);
        await ctx.SaveChangesAsync();

        var unitOfWork = new UnitOfWork(
            ctx,
            new ArticuloRepository(ctx),
            new VentaRepository(ctx),
            new MovimientoCajaRepository(ctx),
            new MovimientoAlmacenRepository(ctx),
            new ConteoCajaRepository(ctx),
            new ReporteRepository(ctx));

        var service = new VentaService(unitOfWork, NullLogger<VentaService>.Instance);

        var resultado = await service.ProcesarVentaAsync(empleado.Id, null, new[] { (articulo.Id, 3m, 0m) }, null, false);

        resultado.Exitoso.Should().BeFalse();
        resultado.Mensaje.Should().Contain("Existencias insuficientes");
        (await ctx.Ventas.CountAsync()).Should().Be(0);
    }
}
