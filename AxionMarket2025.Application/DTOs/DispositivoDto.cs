using System;

namespace AxionMarket2025.Application.DTOs;

public record DispositivoDto(Guid Id, string Tipo, string Nombre, string? Puerto, bool Habilitado, string? ConfiguracionExtra);
