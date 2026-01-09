namespace Market.Domain.Abstractions.Storage;

public interface IDataManipulationDTO
{
    Dictionary<string, object>? Filters { get; set; }
    string? Search { get; set; }
    int? PageNumber { get; set; }
    int? PageSize { get; set; }
    string? SortBy { get; set; }
    SortEnum SortOrder { get; set; }
}
