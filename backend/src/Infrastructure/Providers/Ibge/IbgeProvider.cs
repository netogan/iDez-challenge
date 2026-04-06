using System.Net.Http.Json;
using iDez.Domain.DTOs;
using iDez.Domain.Interfaces;
using iDez.Infrastructure.Providers.Ibge.Models;
using iDez.SharedKernel.Exceptions;
using Microsoft.Extensions.Logging;

namespace iDez.Infrastructure.Providers.Ibge;

internal sealed class IbgeProvider : IMunicipalityProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<IbgeProvider> _logger;

    public IbgeProvider(HttpClient httpClient, ILogger<IbgeProvider> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IEnumerable<MunicipalityDto>> GetByStateAsync(string uf, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching municipalities from IBGE API for UF: {UF}", uf);

        try
        {
            var response = await _httpClient.GetAsync($"/api/v1/localidades/estados/{uf}/municipios", cancellationToken);
            response.EnsureSuccessStatusCode();

            var municipalities = await response.Content.ReadFromJsonAsync<IEnumerable<IbgeMunicipalityResponse>>(cancellationToken)
                ?? Enumerable.Empty<IbgeMunicipalityResponse>();

            return municipalities.Select(m => new MunicipalityDto
            {
                Name = m.Nome,
                IbgeCode = m.Id.ToString()
            });
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error fetching municipalities from IBGE API for UF: {UF}", uf);
            throw new ExternalProviderException($"Error fetching data from IBGE API for UF: {uf}", ex);
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            _logger.LogError(ex, "Timeout fetching municipalities from IBGE API for UF: {UF}", uf);
            throw new ExternalProviderException($"Timeout fetching data from IBGE API for UF: {uf}", ex);
        }
    }
}
