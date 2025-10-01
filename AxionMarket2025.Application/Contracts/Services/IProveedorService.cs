using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

public interface IProveedorService
{
    Task<Resultado<IReadOnlyCollection<ProveedorDto>>> ObtenerTodosAsync();
    Task<Resultado<ProveedorDto>> GuardarAsync(ProveedorDto dto);
    Task<Resultado> EliminarAsync(Guid id);
}
