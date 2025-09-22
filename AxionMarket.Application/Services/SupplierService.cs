using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly IAxionMarketDbContext _context;

    public SupplierService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IReadOnlyCollection<Supplier>>> GetSuppliersAsync(string term, CancellationToken cancellationToken = default)
    {
        term = term?.Trim() ?? string.Empty;
        var query = _context.Suppliers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(s => s.Name.Contains(term) || s.TaxId.Contains(term));
        }

        var suppliers = await query.OrderBy(s => s.Name).ToListAsync(cancellationToken);
        return Result<IReadOnlyCollection<Supplier>>.Success(suppliers);
    }

    public async Task<Result<Supplier>> CreateAsync(Supplier supplier, CancellationToken cancellationToken = default)
    {
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Supplier>.Success(supplier, "Proveedor creado");
    }
}
