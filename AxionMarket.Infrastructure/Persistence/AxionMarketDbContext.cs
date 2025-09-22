using System.Linq;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Infrastructure.Persistence;

public class AxionMarketDbContext : DbContext, IAxionMarketDbContext
{
    public AxionMarketDbContext(DbContextOptions<AxionMarketDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleLine> SaleLines => Set<SaleLine>();
    public DbSet<SalePayment> SalePayments => Set<SalePayment>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseLine> PurchaseLines => Set<PurchaseLine>();
    public DbSet<CashSession> CashSessions => Set<CashSession>();
    public DbSet<CashMovement> CashMovements => Set<CashMovement>();
    public DbSet<DocumentSeries> DocumentSeries => Set<DocumentSeries>();
    public DbSet<CompanyProfile> CompanyProfiles => Set<CompanyProfile>();
    public DbSet<Setting> Settings => Set<Setting>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    Microsoft.EntityFrameworkCore.Infrastructure.DatabaseFacade IAxionMarketDbContext.Database => Database;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Stock>().HasKey(s => new { s.ProductId, s.WarehouseId });
        modelBuilder.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
        modelBuilder.Entity<Product>().HasIndex(p => p.Barcode);
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

        foreach (var property in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal)))
        {
            property.SetPrecision(18);
            property.SetScale(2);
        }

        modelBuilder.Entity<Product>().Property(p => p.CostPrice).HasPrecision(18, 4);
        modelBuilder.Entity<Product>().Property(p => p.Price1).HasPrecision(18, 2);
        modelBuilder.Entity<Product>().Property(p => p.Price2).HasPrecision(18, 2);
        modelBuilder.Entity<Product>().Property(p => p.Price3).HasPrecision(18, 2);
        modelBuilder.Entity<SaleLine>().Property(p => p.Quantity).HasPrecision(18, 3);
        modelBuilder.Entity<PurchaseLine>().Property(p => p.Quantity).HasPrecision(18, 3);
        modelBuilder.Entity<Stock>().Property(p => p.Quantity).HasPrecision(18, 3);

        modelBuilder.Entity<DocumentSeries>().HasData(
            new DocumentSeries
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                DocumentType = Domain.Enums.DocumentType.Ticket,
                Prefix = "TKT",
                NextNumber = 1,
                Padding = 6,
                IsDefault = true
            },
            new DocumentSeries
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                DocumentType = Domain.Enums.DocumentType.Invoice,
                Prefix = "FAC",
                NextNumber = 1,
                Padding = 6,
                IsDefault = true
            });
    }
}
