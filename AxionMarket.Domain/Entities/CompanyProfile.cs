namespace AxionMarket.Domain.Entities;

public class CompanyProfile : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string DefaultCurrency { get; set; } = "EUR";
    public decimal DefaultVatRate { get; set; } = 21m;
}
