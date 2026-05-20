namespace ElectroPi.TaskFlow.Application.Common.Wrappers;
public sealed class PaginatedResponse<T> : ApiResponse<IEnumerable<T>>
{
    public int Page { get; init; }
    public int PageSize { get; init; }
    public long TotalCount { get; init; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
    public static PaginatedResponse<T> Ok(IEnumerable<T> data, int page, int pageSize, long totalCount) => new()
    {
        Success = true,
        Data = data,
        Page = page,
        PageSize = pageSize,
        TotalCount = totalCount,
    };
}
