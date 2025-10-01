using System;

namespace AxionMarket2025.Application.DTOs;

public record EmpleadoDto(
    Guid Id,
    string Nombre,
    string? Cargo,
    string? Telefono,
    string? CorreoElectronico,
    bool Activo);
