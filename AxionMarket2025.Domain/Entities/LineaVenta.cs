using System;

namespace AxionMarket2025.Domain.Entities;

public class LineaVenta : EntityBase
{
    public Guid VentaId { get; set; }
    public Venta? Venta { get; set; }
    public Guid ArticuloId { get; set; }
    public Articulo? Articulo { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
    public decimal Impuesto { get; set; }
    public decimal TotalLinea { get; set; }
}
