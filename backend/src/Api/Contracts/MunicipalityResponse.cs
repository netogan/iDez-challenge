using System.Text.Json.Serialization;

namespace iDez.Api.Contracts;

public sealed record MunicipalityResponse
{
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("ibge_code")]
    public required string IbgeCode { get; init; }
}
