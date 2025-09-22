namespace AxionMarket.Domain.Entities;

public class Stock
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public Product? Product { get; set; }
    public Warehouse? Warehouse { get; set; }
}
