using System;

namespace AxionMarket2025.Application.DTOs;

public record ProveedorDto(
    Guid Id,
    string Nombre,
    string? DocumentoFiscal,
    string? Telefono,
    string? CorreoElectronico,
    string? Direccion);
