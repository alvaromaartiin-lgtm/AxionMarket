using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

public interface IEmpleadoService
{
    Task<Resultado<IReadOnlyCollection<EmpleadoDto>>> ObtenerTodosAsync();
    Task<Resultado<EmpleadoDto>> GuardarAsync(EmpleadoDto dto);
    Task<Resultado> ActivarAsync(Guid id, bool activo);
}
