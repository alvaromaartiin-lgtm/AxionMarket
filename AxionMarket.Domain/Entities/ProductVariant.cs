namespace AxionMarket.Domain.Entities;

public class ProductVariant : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product? Product { get; set; }
    public string Attribute { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
