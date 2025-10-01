using System;

namespace AxionMarket2025.Domain.Entities;

public class ConteoCaja : EntityBase
{
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public Guid EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
    public decimal EfectivoInicial { get; set; }
    public decimal EfectivoFinal { get; set; }
    public decimal Diferencia { get; set; }
    public string? Notas { get; set; }
}
