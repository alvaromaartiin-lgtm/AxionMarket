using System;

namespace AxionMarket2025.Domain.Entities;

public class RegistroAcceso : EntityBase
{
    public string Usuario { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public string? Detalles { get; set; }
}
