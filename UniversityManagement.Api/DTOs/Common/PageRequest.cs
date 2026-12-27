namespace UniversityManagement.Api.DTOs.Common;

/// <summary>Query of any list. A list with its own filters inherits from this.</summary>
public class PageRequest
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    /// <summary>Starts from 1.</summary>
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = DefaultPageSize;
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public bool Descending { get; set; }
}
