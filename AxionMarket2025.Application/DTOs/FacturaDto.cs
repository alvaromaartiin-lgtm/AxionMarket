using System;

namespace AxionMarket2025.Application.DTOs;

public record FacturaDto(
    Guid Id,
    string Numero,
    DateTime Fecha,
    string? ClienteNombre,
    decimal Total,
    decimal Impuestos,
    string Estado);
