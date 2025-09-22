using AxionMarket.Application.Interfaces;
using AxionMarket.Domain.Entities;
using AxionMarket.Domain.Enums;
using AxionMarket.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket.Application.Services;

public class DocumentNumberService : IDocumentNumberService
{
    private readonly IAxionMarketDbContext _context;

    public DocumentNumberService(IAxionMarketDbContext context)
    {
        _context = context;
    }

    public async Task<DocumentNumber> GetNextNumberAsync(DocumentType documentType, CancellationToken cancellationToken = default)
    {
        var series = await _context.DocumentSeries.FirstOrDefaultAsync(s => s.DocumentType == documentType && s.IsDefault, cancellationToken);
        if (series is null)
        {
            series = new DocumentSeries
            {
                DocumentType = documentType,
                Prefix = documentType switch
                {
                    DocumentType.Invoice => "FAC",
                    DocumentType.Return => "DEV",
                    DocumentType.Purchase => "COMP",
                    DocumentType.PurchaseReturn => "RCP",
                    _ => "TKT"
                },
                NextNumber = 1,
                Padding = 6,
                IsDefault = true
            };

            _context.DocumentSeries.Add(series);
        }

        var number = series.NextNumber;
        series.NextNumber++;
        await _context.SaveChangesAsync(cancellationToken);
        var formatted = $"{series.Prefix}{number.ToString().PadLeft(series.Padding, '0')}";
        return new DocumentNumber(formatted);
    }
}
