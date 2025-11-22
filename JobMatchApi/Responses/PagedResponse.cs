using System.Text.Json.Serialization;

namespace JobMatchApi.Responses;

/// <summary>
/// Resposta paginada com suporte a HATEOAS.
/// </summary>
public class PagedResponse<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalItems { get; set; }

    public int TotalPages { get; set; }

    public List<LinkDto> Links { get; set; } = new();

    [JsonIgnore]
    public bool HasPreviousPage => PageNumber > 1;

    [JsonIgnore]
    public bool HasNextPage => PageNumber < TotalPages;
}
