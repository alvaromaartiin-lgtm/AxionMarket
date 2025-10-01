using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AxionMarket2025.Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AxionMarketDbContext>
{
    public AxionMarketDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AxionMarketDbContext>();
        var connectionString = "Data Source=axionmarket2025.db";
        optionsBuilder.UseSqlite(connectionString);
        return new AxionMarketDbContext(optionsBuilder.Options);
    }
}
