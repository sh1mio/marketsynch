using Market.Domain.Abstractions.Entities;

namespace Market.Domain.Entities;

public class PagedResult<TEntity> : IPagedResult<TEntity>
{
    public List<TEntity> Items { get; set; }
    public int TotalCount { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}
