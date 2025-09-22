using AxionMarket.Application.Common;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface ICustomerService
{
    Task<Result<IReadOnlyCollection<Customer>>> GetCustomersAsync(string term, CancellationToken cancellationToken = default);
    Task<Result<Customer>> CreateAsync(Customer customer, CancellationToken cancellationToken = default);
}
