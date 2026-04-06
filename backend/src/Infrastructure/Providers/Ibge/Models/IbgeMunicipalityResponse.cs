using System.Text.Json.Serialization;

namespace iDez.Infrastructure.Providers.Ibge.Models;

internal sealed record IbgeMunicipalityResponse
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("nome")]
    public string Nome { get; init; } = string.Empty;
}
