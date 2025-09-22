using AxionMarket.Domain.Enums;
using AxionMarket.Domain.ValueObjects;

namespace AxionMarket.Application.Interfaces;

public interface IDocumentNumberService
{
    Task<DocumentNumber> GetNextNumberAsync(DocumentType documentType, CancellationToken cancellationToken = default);
}
