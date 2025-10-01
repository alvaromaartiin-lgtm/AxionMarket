using System;

namespace AxionMarket2025.Application.DTOs;

public record TicketDto(
    Guid Id,
    string Numero,
    DateTime Fecha,
    decimal Total,
    string Estado,
    bool Pendiente);
