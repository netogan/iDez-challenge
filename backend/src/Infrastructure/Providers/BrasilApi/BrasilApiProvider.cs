using System.Net.Http.Json;
using iDez.Domain.DTOs;
using iDez.Domain.Interfaces;
using iDez.Infrastructure.Providers.BrasilApi.Models;
using iDez.SharedKernel.Exceptions;
using Microsoft.Extensions.Logging;

namespace iDez.Infrastructure.Providers.BrasilApi;

internal sealed class BrasilApiProvider : IMunicipalityProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<BrasilApiProvider> _logger;

    public BrasilApiProvider(HttpClient httpClient, ILogger<BrasilApiProvider> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IEnumerable<MunicipalityDto>> GetByStateAsync(string uf, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching municipalities from Brasil API for UF: {UF}", uf);

        try
        {
            var response = await _httpClient.GetAsync($"/api/ibge/municipios/v1/{uf}", cancellationToken);
            response.EnsureSuccessStatusCode();

            var municipalities = await response.Content.ReadFromJsonAsync<IEnumerable<BrasilApiMunicipalityResponse>>(cancellationToken)
                ?? Enumerable.Empty<BrasilApiMunicipalityResponse>();

            return municipalities.Select(m => new MunicipalityDto
            {
                Name = m.Nome,
                IbgeCode = m.CodigoIbge
            });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error fetching municipalities from Brasil API for UF: {UF}", uf);
            throw new ExternalProviderException($"Error fetching data from Brasil API for UF: {uf}", ex);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout fetching municipalities from Brasil API for UF: {UF}", uf);
            throw new ExternalProviderException($"Timeout fetching data from Brasil API for UF: {uf}", ex);
        }
    }
}
