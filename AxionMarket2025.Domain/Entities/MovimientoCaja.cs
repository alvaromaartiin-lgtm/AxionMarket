using System;
using AxionMarket2025.Domain.Enums;

namespace AxionMarket2025.Domain.Entities;

public class MovimientoCaja : EntityBase
{
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public Guid EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
    public decimal Importe { get; set; }
    public TipoMovimientoCaja Tipo { get; set; }
    public string Concepto { get; set; } = string.Empty;
}
