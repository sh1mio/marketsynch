using Market.Domain.Abstractions.Entities;
using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using System.Linq.Expressions;

namespace Market.Domain.Abstractions.Storage;

public interface IRepository<TEntity> where TEntity : IEntity
{
    Task CreateAsync(TEntity item);

    Task<IPagedResult<TEntity>> ListAsync(
       IDataManipulationDTO manipulations,
       params Expression<Func<TEntity, object>>[] includes);

    Task<TEntity> ReadAsync(
        Guid? id = null,
        IDataManipulationDTO? manipulations = null,
        params Expression<Func<TEntity, object>>[] includes);
    Task<TEntity> ReadByIdAsync(
        Guid id,
        params Expression<Func<TEntity, object>>[] includes);

    Task UpdateAsync(Guid id, Dictionary<string, object?> props);

    Task DeleteAsync(Guid id);
}