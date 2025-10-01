using System;

namespace AxionMarket2025.Application.DTOs;

public record MovimientoAlmacenDto(
    Guid Id,
    DateTime Fecha,
    string ArticuloNombre,
    string Tipo,
    decimal Cantidad,
    string Referencia,
    string? EmpleadoNombre,
    string? ProveedorNombre);
