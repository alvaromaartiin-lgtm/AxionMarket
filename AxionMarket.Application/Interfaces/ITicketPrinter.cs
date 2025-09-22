using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface ITicketPrinter
{
    Task PrintSaleAsync(Sale sale, CompanyProfile companyProfile, CancellationToken cancellationToken = default);
}
