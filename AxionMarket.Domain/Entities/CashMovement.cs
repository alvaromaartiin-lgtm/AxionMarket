using AxionMarket.Domain.Enums;

namespace AxionMarket.Domain.Entities;

public class CashMovement : BaseEntity
{
    public Guid CashSessionId { get; set; }
    public CashSession? CashSession { get; set; }
    public CashMovementType MovementType { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
