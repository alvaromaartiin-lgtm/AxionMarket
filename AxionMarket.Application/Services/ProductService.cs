using System.Globalization;
using System.IO;
using System.Text;
using AxionMarket.Application.Common;
using AxionMarket.Application.DTOs;
using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class ProductService : IProductService
{
    private readonly IAxionMarketDbContext _context;

    public ProductService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Product>> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        if (await _context.Products.AnyAsync(p => p.Sku == product.Sku, cancellationToken))
        {
            return Result<Product>.Failure($"El SKU {product.Sku} ya existe");
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Product>.Success(product, "Producto creado correctamente");
    }

    public async Task<Result<Product>> UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Products.FirstOrDefaultAsync(p => p.Id == product.Id, cancellationToken);
        if (existing is null)
        {
            return Result<Product>.Failure("Producto no encontrado");
        }

        existing.Description = product.Description;
        existing.Barcode = product.Barcode;
        existing.Price1 = product.Price1;
        existing.Price2 = product.Price2;
        existing.Price3 = product.Price3;
        existing.CostPrice = product.CostPrice;
        existing.VatRate = product.VatRate;
        existing.IsVatExempt = product.IsVatExempt;
        existing.Unit = product.Unit;
        existing.MinimumStock = product.MinimumStock;
        existing.CategoryId = product.CategoryId;
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Product>.Success(existing, "Producto actualizado");
    }

    public async Task<Result> DeleteAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var existing = await _context.Products.FirstOrDefaultAsync(p => p.Id == productId, cancellationToken);
        if (existing is null)
        {
            return Result.Failure("Producto no encontrado");
        }

        _context.Products.Remove(existing);
        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Producto eliminado");
    }

    public async Task<Result<ProductDto>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (product is null)
        {
            return Result<ProductDto>.Failure("Producto no encontrado");
        }

        var stock = await _context.Stocks.Where(s => s.ProductId == id).SumAsync(s => s.Quantity, cancellationToken);
        var dto = new ProductDto(product.Id, product.Sku, product.Barcode, product.Description, product.Price1, product.Price2, product.Price3, product.VatRate, product.IsVatExempt, stock);
        return Result<ProductDto>.Success(dto);
    }

    public async Task<Result<IReadOnlyCollection<ProductDto>>> SearchAsync(string term, CancellationToken cancellationToken = default)
    {
        term = term?.Trim() ?? string.Empty;
        var query = _context.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(p => p.Description.Contains(term) || p.Sku.Contains(term) || p.Barcode.Contains(term));
        }

        var products = await query.OrderBy(p => p.Description).ToListAsync(cancellationToken);
        var items = new List<ProductDto>(products.Count);
        foreach (var product in products)
        {
            var stock = await _context.Stocks.Where(s => s.ProductId == product.Id).SumAsync(s => s.Quantity, cancellationToken);
            items.Add(new ProductDto(product.Id, product.Sku, product.Barcode, product.Description, product.Price1, product.Price2, product.Price3, product.VatRate, product.IsVatExempt, stock));
        }

        return Result<IReadOnlyCollection<ProductDto>>.Success(items);
    }

    public async Task<Result> ImportCsvAsync(Stream csvStream, CancellationToken cancellationToken = default)
    {
        using var reader = new StreamReader(csvStream, Encoding.UTF8, leaveOpen: true);
        var header = await reader.ReadLineAsync();
        if (header is null)
        {
            return Result.Failure("Archivo vacío");
        }

        var lineNumber = 1;
        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            lineNumber++;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');
            if (parts.Length < 6)
            {
                return Result.Failure($"Línea {lineNumber} inválida");
            }

            var sku = parts[0];
            var description = parts[1];
            var price1 = decimal.Parse(parts[2], CultureInfo.InvariantCulture);
            var price2 = decimal.Parse(parts[3], CultureInfo.InvariantCulture);
            var price3 = decimal.Parse(parts[4], CultureInfo.InvariantCulture);
            var vatRate = decimal.Parse(parts[5], CultureInfo.InvariantCulture);
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Sku == sku, cancellationToken);
            if (product is null)
            {
                product = new Product
                {
                    Sku = sku,
                    Description = description,
                    Price1 = price1,
                    Price2 = price2,
                    Price3 = price3,
                    VatRate = vatRate,
                    Barcode = sku,
                    Unit = "UND"
                };
                _context.Products.Add(product);
            }
            else
            {
                product.Description = description;
                product.Price1 = price1;
                product.Price2 = price2;
                product.Price3 = price3;
                product.VatRate = vatRate;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result.Success("Importación completada");
    }

    public async Task<Result<byte[]>> ExportCsvAsync(CancellationToken cancellationToken = default)
    {
        var products = await _context.Products.OrderBy(p => p.Sku).ToListAsync(cancellationToken);
        var builder = new StringBuilder();
        builder.AppendLine("Sku;Descripcion;Precio1;Precio2;Precio3;IVA");
        foreach (var product in products)
        {
            builder.AppendLine(string.Join(';', new[]
            {
                product.Sku,
                product.Description,
                product.Price1.ToString(CultureInfo.InvariantCulture),
                product.Price2.ToString(CultureInfo.InvariantCulture),
                product.Price3.ToString(CultureInfo.InvariantCulture),
                product.VatRate.ToString(CultureInfo.InvariantCulture)
            }));
        }

        return Result<byte[]>.Success(Encoding.UTF8.GetBytes(builder.ToString()));
    }
}
