using System.Threading.Tasks;
using AxionMarket2025.Infrastructure.Persistence.Seed;
using AxionMarket2025.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace AxionMarket2025.Tests.Integration;

public class DatabaseSeedingTests
{
    [Fact]
    public async Task SeedAsync_CreaDatosIniciales()
    {
        var (context, connection) = await SqliteContextFactory.CreateContextWithMigrationsAsync();
        await using var _ = connection;
        await using var ctx = context;

        await AxionMarketSeeder.SeedAsync(ctx, NullLoggerFactory.Instance.CreateLogger("SeederTest"));

        (await ctx.Articulos.CountAsync()).Should().BeGreaterThan(0);
        (await ctx.Clientes.CountAsync()).Should().BeGreaterThan(0);
        (await ctx.Empleados.CountAsync()).Should().BeGreaterThan(0);
        (await ctx.Proveedores.CountAsync()).Should().BeGreaterThan(0);
        (await ctx.Configuraciones.CountAsync()).Should().BeGreaterThan(0);
        (await ctx.Dispositivos.CountAsync()).Should().BeGreaterThan(0);
    }
}
