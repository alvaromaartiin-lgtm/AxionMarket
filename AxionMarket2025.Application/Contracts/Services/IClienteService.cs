using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

public interface IClienteService
{
    Task<Resultado<IReadOnlyCollection<ClienteDto>>> ObtenerTodosAsync();
    Task<Resultado<ClienteDto>> GuardarAsync(ClienteDto dto);
    Task<Resultado> EliminarAsync(Guid id);
}
