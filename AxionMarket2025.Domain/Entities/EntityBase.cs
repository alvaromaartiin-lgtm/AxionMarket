using System;

namespace AxionMarket2025.Domain.Entities;

public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreadoEl { get; set; } = DateTime.UtcNow;
    public DateTime? ActualizadoEl { get; set; }
}
