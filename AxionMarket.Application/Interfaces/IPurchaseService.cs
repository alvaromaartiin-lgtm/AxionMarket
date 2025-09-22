using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface IPurchaseService
{
    Task<Result<Purchase>> CreateAsync(PurchaseDraftDto draft, CancellationToken cancellationToken = default);
}
