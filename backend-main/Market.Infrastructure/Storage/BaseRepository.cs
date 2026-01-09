using Market.Domain.Abstractions.Entities;
using Market.Domain.Abstractions.Entities.BusinessEntitiesInterfaces;
using Market.Domain.Abstractions.Storage;
using Market.Domain.Entities;
using Market.Infrastructure.Storage.DataManipulations;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Market.Infrastructure.Storage;

public class BaseRepository<TEntity>(SqLiteDbContext context) : IRepository<TEntity>
    where TEntity : class, IEntity
{
    protected readonly SqLiteDbContext _db = context;
    protected readonly DbSet<TEntity> _set = context.Set<TEntity>();

    public async Task CreateAsync(TEntity item)
    {
        await _set.AddAsync(item);
        await _db.SaveChangesAsync();
    }
    
    public async Task<IPagedResult<TEntity>> ListAsync(IDataManipulationDTO manipulations,params Expression<Func<TEntity, object>>[] includes)
    {
        // Создаем базовый запрос
        IQueryable<TEntity> query = _set
            .Including(includes)// Применяем включения (includes)
            .Searcher(manipulations.Search)
            .Filter(manipulations.Filters) // Применяем фильтры 
            .Sorting(manipulations.SortBy, manipulations.SortOrder) // Применяем сортировку
            .Pagination(manipulations.PageNumber, manipulations.PageSize);// Применяем пагинацию;

        return new PagedResult<TEntity>
        {
            TotalCount = await query.CountAsync(),
            PageNumber = manipulations.PageNumber,
            PageSize = manipulations.PageSize,
            Items = await query.ToListAsync()
        };
    }

    public async Task<TEntity> ReadByIdAsync(Guid id, params Expression<Func<TEntity, object>>[] includes)
    {
        return await _set.Including(includes)
            .FirstOrDefaultAsync(e => e.Id == id)
            ?? throw new Exception("Not Found");
    }

    public async Task<TEntity?> ReadAsync(Guid? id = null,IDataManipulationDTO? manipulations = null,params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _set.Including(includes);

        if (manipulations != null)
            query = query
                .Searcher(manipulations.Search)
                .Filter(manipulations.Filters) // Применяем фильтры 
                .Sorting(manipulations.SortBy, manipulations.SortOrder) // Применяем сортировку
                .Pagination(manipulations.PageNumber, manipulations.PageSize);// Применяем пагинацию

        return id.HasValue
            ? await query.FirstOrDefaultAsync(e => e.Id == id)
            : await query.FirstOrDefaultAsync();
    }
    
    public async Task UpdateAsync(Guid id, Dictionary<string, object?> props)
    {
        var item = await _set.FindAsync(id)
           ?? throw new Exception("Not Found");

        _db.Entry(item).CurrentValues.SetValues(props);
        await _db.SaveChangesAsync();
    }  
    
    public async Task DeleteAsync(Guid id)
    {
        var item = await _set.FindAsync(id)
            ?? throw new Exception("Not Found");

        _set.Remove(item);
        await _db.SaveChangesAsync();
    }
}
