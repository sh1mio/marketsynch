namespace Market.Domain.Abstractions.Entities;

public interface IPagedResult<TEntity>
{
    List<TEntity> Items { get; set; }
    int TotalCount { get; set; }
    int? PageNumber { get; set; }
    int? PageSize { get; set; }
}
