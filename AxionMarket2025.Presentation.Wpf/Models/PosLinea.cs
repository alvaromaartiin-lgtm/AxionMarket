using System;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Presentation.Wpf.Models;

public class PosLinea
{
    public PosLinea(ArticuloDto articulo, decimal cantidad)
    {
        Articulo = articulo;
        Cantidad = cantidad;
        Descuento = 0m;
    }

    public ArticuloDto Articulo { get; }
    public decimal Cantidad { get; set; }
    public decimal Descuento { get; set; }
    public decimal Subtotal => Articulo.PrecioVenta * Cantidad;
    public decimal Impuesto => Math.Round((Subtotal - Descuento) * (Articulo.Impuesto / 100m), 2, MidpointRounding.AwayFromZero);
    public decimal Total => Subtotal - Descuento + Impuesto;
}
