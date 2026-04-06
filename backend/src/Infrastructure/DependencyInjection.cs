using iDez.Application.Interfaces;
using iDez.Infrastructure.Providers;
using iDez.Infrastructure.Providers.BrasilApi;
using iDez.Infrastructure.Providers.Ibge;
using Microsoft.Extensions.DependencyInjection;

namespace iDez.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddHttpClient<BrasilApiProvider>(client =>
        {
            client.BaseAddress = new Uri("https://brasilapi.com.br");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddHttpClient<IbgeProvider>(client =>
        {
            client.BaseAddress = new Uri("https://servicodados.ibge.gov.br");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddSingleton<IMunicipalityProviderFactory, MunicipalityProviderFactory>();

        return services;
    }
}
