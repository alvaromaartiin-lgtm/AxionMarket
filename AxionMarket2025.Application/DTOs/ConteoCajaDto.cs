using System;

namespace AxionMarket2025.Application.DTOs;

public record ConteoCajaDto(
    Guid Id,
    DateTime Fecha,
    string EmpleadoNombre,
    decimal EfectivoInicial,
    decimal EfectivoFinal,
    decimal Diferencia,
    string? Notas);
