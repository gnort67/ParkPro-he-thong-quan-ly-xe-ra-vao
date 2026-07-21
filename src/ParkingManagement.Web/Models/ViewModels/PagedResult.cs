namespace ParkingManagement.Web.Models.ViewModels;

public class PageInfo
{
    public int PageNumber { get; set; }
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public int PageSize { get; set; }
    public bool HasPrevious { get; set; }
    public bool HasNext { get; set; }

    public static PageInfo From<T>(PagedResult<T> result) => new()
    {
        PageNumber = result.PageNumber,
        TotalPages = result.TotalPages,
        TotalItems = result.TotalItems,
        PageSize = result.PageSize,
        HasPrevious = result.HasPrevious,
        HasNext = result.HasNext
    };
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }
    public int TotalPages => TotalItems == 0 ? 1 : (int)Math.Ceiling(TotalItems / (double)PageSize);
    public bool HasPrevious => PageNumber > 1;
    public bool HasNext => PageNumber < TotalPages;
}

public class ListQuery
{
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public string SortDir { get; set; } = "asc";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
