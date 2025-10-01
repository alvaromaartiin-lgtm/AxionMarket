using System;
using System.Collections.Generic;

namespace AxionMarket2025.Application.DTOs;

public record VentaDto(
    Guid Id,
    DateTime Fecha,
    string EmpleadoNombre,
    string? ClienteNombre,
    decimal Subtotal,
    decimal Impuestos,
    decimal Descuentos,
    decimal Total,
    string Estado,
    IReadOnlyCollection<LineaVentaDto> Lineas,
    string? NumeroTicket,
    string? NumeroFactura);
