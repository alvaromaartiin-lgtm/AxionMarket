using System;

namespace AxionMarket2025.Application.DTOs;

public record ArticuloDto(
    Guid Id,
    string Codigo,
    string Nombre,
    string? Descripcion,
    decimal PrecioVenta,
    decimal PrecioCosto,
    decimal Impuesto,
    decimal Existencias,
    string? CodigoBarras,
    Guid FamiliaId,
    string FamiliaNombre,
    bool Activo);
