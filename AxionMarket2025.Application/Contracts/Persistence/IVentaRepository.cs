using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Domain.Entities;

namespace AxionMarket2025.Application.Contracts.Persistence;

public interface IVentaRepository : IGenericRepository<Venta>
{
    Task<Venta?> ObtenerVentaCompletaAsync(Guid id);
    Task<IReadOnlyCollection<Venta>> ObtenerVentasDelDiaAsync(DateTime fecha);
}
