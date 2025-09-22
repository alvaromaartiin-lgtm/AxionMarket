using AxionMarket.Application.Interfaces;
using AxionMarket.Application.Security;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using AxionMarket.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Infrastructure.Services;

public class DatabaseInitializer : IDatabaseInitializer
{
    private readonly AxionMarketDbContext _context;

    public DatabaseInitializer(AxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task InitialiseAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.MigrateAsync(cancellationToken);

        if (!await _context.Users.AnyAsync(cancellationToken))
        {
            var admin = new User
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                DisplayName = "Administrador",
                PasswordHash = PasswordHasher.Hash("Axion2024!"),
                Role = UserRole.Administrator,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(admin);
        }

        if (!await _context.Warehouses.AnyAsync(cancellationToken))
        {
            _context.Warehouses.Add(new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = "Almacén Principal",
                Code = "PRINC",
                IsDefault = true
            });
        }

        if (!await _context.Categories.AnyAsync(cancellationToken))
        {
            _context.Categories.AddRange(
                new Category { Id = Guid.NewGuid(), Name = "General", Code = "GEN" },
                new Category { Id = Guid.NewGuid(), Name = "Bebidas", Code = "BEB" });
        }

        if (!await _context.CompanyProfiles.AnyAsync(cancellationToken))
        {
            _context.CompanyProfiles.Add(new CompanyProfile
            {
                Id = Guid.NewGuid(),
                Name = "Axion Market",
                TaxId = "00000000A",
                Address = "",
                DefaultCurrency = "EUR",
                DefaultVatRate = 21m
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
