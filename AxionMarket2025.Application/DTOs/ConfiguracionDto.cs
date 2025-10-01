using System;

namespace AxionMarket2025.Application.DTOs;

public record ConfiguracionDto(Guid Id, string Clave, string Valor, string? Descripcion, bool Protegido);
