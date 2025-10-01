using System;
using AxionMarket2025.Domain.Enums;

namespace AxionMarket2025.Domain.Entities;

public class MovimientoAlmacen : EntityBase
{
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public Guid ArticuloId { get; set; }
    public Articulo? Articulo { get; set; }
    public decimal Cantidad { get; set; }
    public TipoMovimientoAlmacen Tipo { get; set; }
    public string Referencia { get; set; } = string.Empty;
    public Guid? EmpleadoId { get; set; }
    public Empleado? Empleado { get; set; }
    public Guid? ProveedorId { get; set; }
    public Proveedor? Proveedor { get; set; }
}
