using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AxionMarket2025.Application.Contracts.Persistence;

public interface IGenericRepository<TEntity> where TEntity : class
{
    Task<TEntity?> ObtenerPorIdAsync(Guid id);
    Task<IReadOnlyCollection<TEntity>> ListarAsync();
    Task<IReadOnlyCollection<TEntity>> BuscarAsync(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity> AgregarAsync(TEntity entity);
    Task AgregarRangoAsync(IEnumerable<TEntity> entities);
    void Actualizar(TEntity entity);
    void Eliminar(TEntity entity);
    Task<bool> ExisteAsync(Expression<Func<TEntity, bool>> predicate);
}
