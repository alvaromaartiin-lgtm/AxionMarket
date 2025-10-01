using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

    public interface IArticuloService
    {
        Task<Resultado<IReadOnlyCollection<ArticuloDto>>> ObtenerTodosAsync();
        Task<Resultado<IReadOnlyCollection<ArticuloDto>>> BuscarAsync(string texto);
        Task<Resultado<IReadOnlyCollection<FamiliaArticuloDto>>> ObtenerFamiliasAsync();
        Task<Resultado<ArticuloDto>> CrearAsync(ArticuloDto dto);
        Task<Resultado<ArticuloDto>> ActualizarAsync(ArticuloDto dto);
        Task<Resultado> EliminarAsync(Guid id);
        Task<Resultado> AjustarInventarioAsync(Guid articuloId, decimal cantidad, string referencia);
    }
