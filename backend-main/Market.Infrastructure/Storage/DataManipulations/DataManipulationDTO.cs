using Market.Domain.Abstractions.Storage;

namespace Market.Infrastructure.Storage.DataManipulations;

public class DataManipulationDTO : IDataManipulationDTO
{
    public Dictionary<string, object>? Filters { get; set; } = null;
    public string? Search { get; set; }
    public int? PageNumber {get; set;} = null;
    public int? PageSize {get; set;} = null;
    public string? SortBy {get; set;} = null;
    public SortEnum SortOrder {get; set;} = SortEnum.Ascending;
}