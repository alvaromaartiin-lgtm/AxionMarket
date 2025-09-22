using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface ISalesService
{
    Task<Result<Sale>> CreateSaleAsync(SaleDraftDto saleDraft, CancellationToken cancellationToken = default);
    Task<Result<Sale>> VoidSaleAsync(Guid saleId, Guid userId, string reason, CancellationToken cancellationToken = default);
    Task<Result<Sale>> GetSaleAsync(Guid saleId, CancellationToken cancellationToken = default);
}
