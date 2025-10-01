using System;
using System.Threading.Tasks;
using AxionMarket2025.Application.Services.Almacen;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Repositories;
using AxionMarket2025.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AxionMarket2025.Tests.Unit;

public class AlmacenServiceTests
{
    [Fact]
    public async Task RegistrarEntradaAsync_AumentaExistenciasYRegistraMovimiento()
    {
        var (context, connection) = await SqliteContextFactory.CreateContextAsync();
        await using var _ = connection;
        await using var ctx = context;

        var familia = new FamiliaArticulo { Nombre = "Lácteos" };
        var articulo = new Articulo
        {
            Codigo = "LA-01",
            Nombre = "Leche entera",
            PrecioVenta = 1.2m,
            PrecioCosto = 0.6m,
            Impuesto = 4m,
            Existencias = 20m,
            Familia = familia
        };
        var proveedor = new Proveedor { Nombre = "Granja Azul" };

        ctx.Familias.Add(familia);
        ctx.Articulos.Add(articulo);
        ctx.Proveedores.Add(proveedor);
        await ctx.SaveChangesAsync();

        var unitOfWork = new UnitOfWork(
            ctx,
            new ArticuloRepository(ctx),
            new VentaRepository(ctx),
            new MovimientoCajaRepository(ctx),
            new MovimientoAlmacenRepository(ctx),
            new ConteoCajaRepository(ctx),
            new ReporteRepository(ctx));

        var service = new AlmacenService(unitOfWork, NullLogger<AlmacenService>.Instance);
        var resultado = await service.RegistrarEntradaAsync(proveedor.Id, new[] { (articulo.Id, 5m, 0.7m) }, "Compra lote 42");

        resultado.Exitoso.Should().BeTrue(resultado.Mensaje);
        var articuloActualizado = await ctx.Articulos.SingleAsync(a => a.Id == articulo.Id);
        articuloActualizado.Existencias.Should().Be(25m);
        articuloActualizado.PrecioCosto.Should().Be(0.7m);
        (await ctx.MovimientosAlmacen.CountAsync()).Should().Be(1);
    }
}
