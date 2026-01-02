namespace AlgamoneyApi.Application.DTOs;

public class PagedResultDto<T>
{
    public IEnumerable<T> Content { get; set; } = Enumerable.Empty<T>();
    public int TotalElements { get; set; }
    public int TotalPages { get; set; }
    public int Size { get; set; }
    public int Number { get; set; }
    public bool First { get; set; }
    public bool Last { get; set; }

    public static PagedResultDto<T> Create(IEnumerable<T> items, int totalCount, int page, int size)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)size);
        return new PagedResultDto<T>
        {
            Content = items,
            TotalElements = totalCount,
            TotalPages = totalPages,
            Size = size,
            Number = page,
            First = page == 0,
            Last = page >= totalPages - 1
        };
    }
}
