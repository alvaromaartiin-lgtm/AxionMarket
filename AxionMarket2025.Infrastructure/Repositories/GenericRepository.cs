using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AxionMarket2025.Application.Contracts.Persistence;
using AxionMarket2025.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AxionMarket2025.Infrastructure.Repositories;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : class
{
    protected readonly AxionMarketDbContext Context;
    protected readonly DbSet<TEntity> DbSet;

    public GenericRepository(AxionMarketDbContext context)
    {
        Context = context;
        DbSet = context.Set<TEntity>();
    }

    public async Task<TEntity> AgregarAsync(TEntity entity)
    {
        await DbSet.AddAsync(entity);
        return entity;
    }

    public async Task AgregarRangoAsync(IEnumerable<TEntity> entities) => await DbSet.AddRangeAsync(entities);

    public void Actualizar(TEntity entity) => DbSet.Update(entity);

    public async Task<IReadOnlyCollection<TEntity>> BuscarAsync(Expression<Func<TEntity, bool>> predicate)
    {
        var query = DbSet.AsQueryable().Where(predicate);
        return await query.ToListAsync();
    }

    public void Eliminar(TEntity entity) => DbSet.Remove(entity);

    public async Task<bool> ExisteAsync(Expression<Func<TEntity, bool>> predicate) => await DbSet.AnyAsync(predicate);

    public async Task<IReadOnlyCollection<TEntity>> ListarAsync() => await DbSet.ToListAsync();

    public async Task<TEntity?> ObtenerPorIdAsync(Guid id) => await DbSet.FindAsync(id);
}
