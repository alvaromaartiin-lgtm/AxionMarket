using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Domain.Entities;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Repositories;

public class ArticuloRepository : GenericRepository<Articulo>, IArticuloRepository
{
    public ArticuloRepository(AxionMarketDbContext context) : base(context)
    {
    }

    public Task<Articulo?> ObtenerPorCodigoAsync(string codigo) => DbSet.FirstOrDefaultAsync(a => a.Codigo == codigo);

    public Task<Articulo?> ObtenerPorCodigoBarrasAsync(string codigoBarras) => DbSet.FirstOrDefaultAsync(a => a.CodigoBarras == codigoBarras);
}
