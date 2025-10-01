using System.Collections.Generic;

namespace AxionMarket2025.Domain.Entities;

public class Empleado : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string? Cargo { get; set; }
    public string? Telefono { get; set; }
    public string? CorreoElectronico { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();
    public ICollection<MovimientoCaja> MovimientosCaja { get; set; } = new HashSet<MovimientoCaja>();
}
