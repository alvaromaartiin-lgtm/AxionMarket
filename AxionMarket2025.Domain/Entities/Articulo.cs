using System;
using System.Collections.Generic;

namespace AxionMarket2025.Domain.Entities;

public class Articulo : EntityBase
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PrecioCosto { get; set; }
    public decimal Impuesto { get; set; }
    public decimal Existencias { get; set; }
    public string? CodigoBarras { get; set; }
    public bool Activo { get; set; } = true;
    public Guid FamiliaId { get; set; }
    public FamiliaArticulo? Familia { get; set; }
    public ICollection<MovimientoAlmacen> Movimientos { get; set; } = new HashSet<MovimientoAlmacen>();
    public ICollection<LineaVenta> Lineas { get; set; } = new HashSet<LineaVenta>();
}
