using System.Threading.Tasks;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Tests.TestHelpers;

public static class SqliteContextFactory
{
    public static Task<(AxionMarketDbContext Context, SqliteConnection Connection)> CreateContextAsync() =>
        CreateInternalAsync(applyMigrations: false);

    public static Task<(AxionMarketDbContext Context, SqliteConnection Connection)> CreateContextWithMigrationsAsync() =>
        CreateInternalAsync(applyMigrations: true);

    private static async Task<(AxionMarketDbContext Context, SqliteConnection Connection)> CreateInternalAsync(bool applyMigrations)
    {
        var connection = new SqliteConnection("Filename=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<AxionMarketDbContext>()
            .UseSqlite(connection)
            .EnableSensitiveDataLogging()
            .Options;
        var context = new AxionMarketDbContext(options);
        if (applyMigrations)
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        return (context, connection);
    }
}
