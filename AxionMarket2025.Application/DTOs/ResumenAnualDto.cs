using System;

namespace AxionMarket2025.Application.DTOs;

public record ResumenAnualDto(int Anio, decimal Ventas, decimal Compras, decimal Impuestos, decimal Beneficio);
