using iDez.Application.Interfaces;
using iDez.Domain.DTOs;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace iDez.Application.Queries;

internal sealed class GetMunicipalitiesByStateHandler
    : IRequestHandler<GetMunicipalitiesByStateQuery, IEnumerable<MunicipalityDto>>
{
    private readonly IMunicipalityProviderFactory _providerFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GetMunicipalitiesByStateHandler> _logger;
    private readonly int _cacheExpirationMinutes;

    public GetMunicipalitiesByStateHandler(
        IMunicipalityProviderFactory providerFactory,
        IMemoryCache cache,
        ILogger<GetMunicipalitiesByStateHandler> logger,
        IConfiguration configuration)
    {
        _providerFactory = providerFactory;
        _cache = cache;
        _logger = logger;
        _cacheExpirationMinutes = configuration.GetValue("CacheExpirationMinutes", 30);
    }

    public async Task<IEnumerable<MunicipalityDto>> Handle(
        GetMunicipalitiesByStateQuery request,
        CancellationToken cancellationToken)
    {
        var uf = request.Uf.ToUpperInvariant();
        var cacheKey = $"municipalities_{uf}";

        if (_cache.TryGetValue(cacheKey, out IEnumerable<MunicipalityDto>? cached) && cached is not null)
        {
            _logger.LogInformation("Cache hit for UF: {UF}", uf);
            return cached;
        }

        _logger.LogInformation("Cache miss for UF: {UF}. Fetching from provider.", uf);

        var provider = _providerFactory.Create();
        var result = await provider.GetByStateAsync(uf, cancellationToken);
        var municipalities = result.ToList();

        _cache.Set(cacheKey, municipalities, TimeSpan.FromMinutes(_cacheExpirationMinutes));
        _logger.LogInformation("Cached {Count} municipalities for UF: {UF} (expires in {Minutes}min)", municipalities.Count, uf, _cacheExpirationMinutes);

        return municipalities;
    }
}
