using System.IO;
using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Domain.Entities;

namespace AxionMarket.Application.Interfaces;

public interface IProductService
{
    Task<Result<Product>> CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task<Result<Product>> UpdateAsync(Product product, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyCollection<ProductDto>>> SearchAsync(string term, CancellationToken cancellationToken = default);
    Task<Result> ImportCsvAsync(Stream csvStream, CancellationToken cancellationToken = default);
    Task<Result<byte[]>> ExportCsvAsync(CancellationToken cancellationToken = default);
}
