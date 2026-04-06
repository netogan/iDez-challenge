using System.Text.Json.Serialization;

namespace iDez.Infrastructure.Providers.BrasilApi.Models;

internal sealed record BrasilApiMunicipalityResponse
{
    [JsonPropertyName("nome")]
    public string Nome { get; init; } = string.Empty;

    [JsonPropertyName("codigo_ibge")]
    public string CodigoIbge { get; init; } = string.Empty;
}
