namespace Estoque.Application.Common;

public static class PaginationHelper
{
    private const int MaxPageSize = 100;

    public static (int PageNumber, int PageSize) doClamp(int pageNumber, int pageSize)
    {
        var clampedPageNumber = pageNumber < 1 ? 1 : pageNumber;
        var clampedPageSize = pageSize < 1 ? 1 : pageSize > MaxPageSize ? MaxPageSize : pageSize;

        return (clampedPageNumber, clampedPageSize);
    }
}
