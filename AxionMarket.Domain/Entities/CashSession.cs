using System.Collections.Generic;

namespace AxionMarket.Domain.Entities;

public class CashSession : BaseEntity
{
    public Guid OpenedByUserId { get; set; }
    public User? OpenedBy { get; set; }
    public Guid? ClosedByUserId { get; set; }
    public User? ClosedBy { get; set; }
    public decimal OpeningAmount { get; set; }
    public decimal ClosingAmount { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public bool IsOpen { get; set; } = true;
    public ICollection<CashMovement> Movements { get; set; } = new List<CashMovement>();
    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
