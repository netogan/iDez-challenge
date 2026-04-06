using iDez.Application.Interfaces;
using iDez.Domain.Interfaces;
using iDez.Infrastructure.Providers.BrasilApi;
using iDez.Infrastructure.Providers.Ibge;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace iDez.Infrastructure.Providers;

internal sealed class MunicipalityProviderFactory : IMunicipalityProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly string _providerName;

    public MunicipalityProviderFactory(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _providerName = configuration["Provider"]
            ?? Environment.GetEnvironmentVariable("PROVIDER")
            ?? "BRASIL_API";
    }

    public IMunicipalityProvider Create()
    {
        return _providerName.ToUpperInvariant() switch
        {
            "BRASIL_API" => _serviceProvider.GetRequiredService<BrasilApiProvider>(),
            "IBGE" => _serviceProvider.GetRequiredService<IbgeProvider>(),
            _ => throw new InvalidOperationException($"Unknown provider: '{_providerName}'. Supported values: BRASIL_API, IBGE")
        };
    }
}
