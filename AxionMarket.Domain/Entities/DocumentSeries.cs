using AxionMarket.Domain.Enums;

namespace AxionMarket.Domain.Entities;

public class DocumentSeries : BaseEntity
{
    public DocumentType DocumentType { get; set; }
    public string Prefix { get; set; } = string.Empty;
    public int NextNumber { get; set; } = 1;
    public int Padding { get; set; } = 6;
    public bool IsDefault { get; set; }
}
