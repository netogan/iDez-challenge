using FluentAssertions;
using iDez.Infrastructure.Providers;
using iDez.Infrastructure.Providers.BrasilApi;
using iDez.Infrastructure.Providers.Ibge;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace iDez.UnitTests.Providers;

public class MunicipalityProviderFactoryTests
{
    private static IServiceProvider BuildServiceProvider()
    {
        var services = new ServiceCollection();

        services.AddHttpClient<BrasilApiProvider>(c =>
        {
            c.BaseAddress = new Uri("https://brasilapi.com.br");
        });
        services.AddHttpClient<IbgeProvider>(c =>
        {
            c.BaseAddress = new Uri("https://servicodados.ibge.gov.br");
        });

        services.AddSingleton<ILogger<BrasilApiProvider>>(NullLogger<BrasilApiProvider>.Instance);
        services.AddSingleton<ILogger<IbgeProvider>>(NullLogger<IbgeProvider>.Instance);

        return services.BuildServiceProvider();
    }

    private static IConfiguration BuildConfig(string? provider)
    {
        var data = new Dictionary<string, string?>();
        if (provider != null) data["Provider"] = provider;
        return new ConfigurationBuilder().AddInMemoryCollection(data).Build();
    }

    [Fact]
    public void Create_DefaultProvider_ReturnsBrasilApi()
    {
        Environment.SetEnvironmentVariable("PROVIDER", null);
        var sp = BuildServiceProvider();
        var factory = new MunicipalityProviderFactory(sp, BuildConfig(null));

        var provider = factory.Create();

        provider.Should().BeOfType<BrasilApiProvider>();
    }

    [Fact]
    public void Create_BrasilApiProvider_ReturnsBrasilApi()
    {
        Environment.SetEnvironmentVariable("PROVIDER", null);
        var sp = BuildServiceProvider();
        var factory = new MunicipalityProviderFactory(sp, BuildConfig("BRASIL_API"));

        var provider = factory.Create();

        provider.Should().BeOfType<BrasilApiProvider>();
    }

    [Fact]
    public void Create_IbgeProvider_ReturnsIbge()
    {
        Environment.SetEnvironmentVariable("PROVIDER", null);
        var sp = BuildServiceProvider();
        var factory = new MunicipalityProviderFactory(sp, BuildConfig("IBGE"));

        var provider = factory.Create();

        provider.Should().BeOfType<IbgeProvider>();
    }

    [Fact]
    public void Create_CaseInsensitive_ReturnsCorrectProvider()
    {
        Environment.SetEnvironmentVariable("PROVIDER", null);
        var sp = BuildServiceProvider();
        var factory = new MunicipalityProviderFactory(sp, BuildConfig("ibge"));

        var provider = factory.Create();

        provider.Should().BeOfType<IbgeProvider>();
    }

    [Fact]
    public void Create_UnknownProvider_ThrowsInvalidOperationException()
    {
        Environment.SetEnvironmentVariable("PROVIDER", null);
        var sp = BuildServiceProvider();
        var factory = new MunicipalityProviderFactory(sp, BuildConfig("UNKNOWN"));

        var act = () => factory.Create();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Unknown provider*UNKNOWN*");
    }

    [Fact]
    public void Create_EnvVarFallback_WhenConfigIsNull()
    {
        Environment.SetEnvironmentVariable("PROVIDER", "IBGE");
        var sp = BuildServiceProvider();
        var factory = new MunicipalityProviderFactory(sp, BuildConfig(null));

        var provider = factory.Create();

        provider.Should().BeOfType<IbgeProvider>();
        Environment.SetEnvironmentVariable("PROVIDER", null);
    }
}
