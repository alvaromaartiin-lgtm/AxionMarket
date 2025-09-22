using AxionMarket.Application.Common;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface ISupplierService
{
    Task<Result<IReadOnlyCollection<Supplier>>> GetSuppliersAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<Supplier>> CreateAsync(Supplier supplier, CancellationToken cancellationToken = default);
}
