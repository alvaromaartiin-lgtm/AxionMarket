using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AxionMarket2025.Domain.Entities;

namespace AxionMarket2025.Application.Contracts.Persistence;

public interface IMovimientoCajaRepository : IGenericRepository<MovimientoCaja>
{
    Task<IReadOnlyCollection<MovimientoCaja>> ObtenerPorRangoFechasAsync(DateTime inicio, DateTime fin);
}
