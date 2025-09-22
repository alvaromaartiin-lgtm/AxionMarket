using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace AxionMarket.Infrastructure.Persistence;

public class AxionMarketDbContextFactory : IDesignTimeDbContextFactory<AxionMarketDbContext>
{
    public AxionMarketDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .Build();

        var connectionString = configuration.GetConnectionString("Sqlite") ?? "Data Source=AxionMarket.db";
        var optionsBuilder = new DbContextOptionsBuilder<AxionMarketDbContext>();
        optionsBuilder.UseSqlite(connectionString);
        return new AxionMarketDbContext(optionsBuilder.Options);
    }
}
