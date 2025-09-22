using AxionMarket.Application.Common;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IAxionMarketDbContext _context;

    public CustomerService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<Result<IReadOnlyCollection<Customer>>> GetCustomersAsync(string term, CancellationToken cancellationToken = default)
    {
        term = term?.Trim() ?? string.Empty;
        var query = _context.Customers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(c => c.Name.Contains(term) || c.TaxId.Contains(term));
        }

        var customers = await query.OrderBy(c => c.Name).ToListAsync(cancellationToken);
        return Result<IReadOnlyCollection<Customer>>.Success(customers);
    }

    public async Task<Result<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Customer>.Success(customer, "Cliente creado");
    }
}
