namespace Interview.Application.Common;

public class PagedRequest
{
    private const int MaxPageSize = 100;

    public int PageNumber { get; set; } = 1;
    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }

    // Optional filters
    public string? Technology { get; set; }
    public int? Difficulty { get; set; } // 1..3
    public string? Search { get; set; }

    public string? SortBy { get; set; }  // "technology" | "difficulty" | "createdUtc"
    public string? SortDir { get; set; } // "asc" | "desc"
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public long TotalCount { get; init; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / Math.Max(1, PageSize));
}
