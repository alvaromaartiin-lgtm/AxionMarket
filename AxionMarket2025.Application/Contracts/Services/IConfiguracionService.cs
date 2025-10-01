using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Application.Common;
using AxionMarket2025.Application.DTOs;

namespace AxionMarket2025.Application.Contracts.Services;

public interface IConfiguracionService
{
    Task<Resultado<IReadOnlyCollection<ConfiguracionDto>>> ObtenerConfiguracionesAsync();
    Task<Resultado<ConfiguracionDto>> GuardarConfiguracionAsync(ConfiguracionDto dto);
    Task<Resultado<IReadOnlyCollection<DispositivoDto>>> ObtenerDispositivosAsync();
    Task<Resultado<DispositivoDto>> GuardarDispositivoAsync(DispositivoDto dto);
}
