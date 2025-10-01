using System;

namespace AxionMarket2025.Application.DTOs;

public record MovimientoCajaDto(
    Guid Id,
    DateTime Fecha,
    string EmpleadoNombre,
    string Tipo,
    decimal Importe,
    string Concepto);
