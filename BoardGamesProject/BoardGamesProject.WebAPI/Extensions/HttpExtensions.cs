using BoardGamesProject.WebAPI.Helpers;
using DataAccessLayer.Helpers;
using System.Text.Json;

namespace BoardGamesProject.WebAPI.Extensions;

public static class HttpExtensions
{
    public static void AddPaginationHeader<TEntity>(this HttpResponse response, PagedList<TEntity> data) where TEntity : class
    {
        var paginationHeader = new PaginationHeader(data.CurrentPage, data.PageSize,
            data.TotalCount, data.TotalPages);

        var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        response.Headers.Append("Pagination", JsonSerializer.Serialize(paginationHeader, jsonOptions));
        response.Headers.Append("Access-Control-Expose-Headers", "Pagination");
    }
}