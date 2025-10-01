using System.Threading.Tasks;
using AxionMarket2025.Domain.Entities;

namespace AxionMarket2025.Application.Contracts.Persistence;

public interface IArticuloRepository : IGenericRepository<Articulo>
{
    Task<Articulo?> ObtenerPorCodigoAsync(string codigo);
    Task<Articulo?> ObtenerPorCodigoBarrasAsync(string codigoBarras);
}
