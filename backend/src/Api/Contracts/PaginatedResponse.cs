using System.Text.Json.Serialization;

namespace iDez.Api.Contracts;

public sealed record PaginatedResponse<T>
{
    [JsonPropertyName("data")]
    public required IEnumerable<T> Data { get; init; }

    [JsonPropertyName("page")]
    public int Page { get; init; }

    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; }

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; init; }

    [JsonPropertyName("totalPages")]
    public int TotalPages { get; init; }
}
