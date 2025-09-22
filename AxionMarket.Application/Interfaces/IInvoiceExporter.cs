using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface IInvoiceExporter
{
    Task<byte[]> GenerateInvoicePdfAsync(Sale sale, CompanyProfile companyProfile, CancellationToken cancellationToken = default);
}
