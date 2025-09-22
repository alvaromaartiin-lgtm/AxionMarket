using AxionMarket.Domain.Enums;

namespace AxionMarket.Domain.Entities;

public class StockMovement : BaseEntity
{
    public Guid ProductId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal Quantity { get; set; }
    public StockMovementType MovementType { get; set; }
    public string Reference { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Product? Product { get; set; }
    public Warehouse? Warehouse { get; set; }
}
