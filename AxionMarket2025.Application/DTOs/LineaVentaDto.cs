using System;

namespace AxionMarket2025.Application.DTOs;

public record LineaVentaDto(
    Guid ArticuloId,
    string ArticuloNombre,
    decimal Cantidad,
    decimal PrecioUnitario,
    decimal Descuento,
    decimal Impuesto,
    decimal TotalLinea);
