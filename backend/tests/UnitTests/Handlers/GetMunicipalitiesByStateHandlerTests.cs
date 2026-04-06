using FluentAssertions;
using iDez.Application.Interfaces;
using iDez.Application.Queries;
using iDez.Domain.DTOs;
using iDez.Domain.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace iDez.UnitTests.Handlers;

public class GetMunicipalitiesByStateHandlerTests
{
    private readonly IMunicipalityProviderFactory _providerFactory;
    private readonly IMunicipalityProvider _provider;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GetMunicipalitiesByStateHandler> _logger;
    private readonly IConfiguration _configuration;
    private readonly GetMunicipalitiesByStateHandler _handler;

    public GetMunicipalitiesByStateHandlerTests()
    {
        _providerFactory = Substitute.For<IMunicipalityProviderFactory>();
        _provider = Substitute.For<IMunicipalityProvider>();
        _providerFactory.Create().Returns(_provider);

        _cache = new MemoryCache(new MemoryCacheOptions());
        _logger = NullLogger<GetMunicipalitiesByStateHandler>.Instance;

        var configData = new Dictionary<string, string?>
        {
            { "CacheExpirationMinutes", "30" }
        };
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        _handler = new GetMunicipalitiesByStateHandler(
            _providerFactory, _cache, _logger, _configuration);
    }

    [Fact]
    public async Task Handle_ValidUf_ReturnsProviderData()
    {
        var expected = new List<MunicipalityDto>
        {
            new() { Name = "Goiânia", IbgeCode = "5208707" },
            new() { Name = "Anápolis", IbgeCode = "5201108" }
        };

        _provider.GetByStateAsync("GO", Arg.Any<CancellationToken>())
            .Returns(expected);

        var query = new GetMunicipalitiesByStateQuery("GO");
        var result = await _handler.Handle(query, CancellationToken.None);

        result.Should().BeEquivalentTo(expected);
        await _provider.Received(1).GetByStateAsync("GO", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NormalizesUfToUpperCase()
    {
        _provider.GetByStateAsync("SP", Arg.Any<CancellationToken>())
            .Returns(new List<MunicipalityDto>());

        var query = new GetMunicipalitiesByStateQuery("sp");
        await _handler.Handle(query, CancellationToken.None);

        await _provider.Received(1).GetByStateAsync("SP", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_SecondCall_ReturnsCachedData()
    {
        var expected = new List<MunicipalityDto>
        {
            new() { Name = "Goiânia", IbgeCode = "5208707" }
        };

        _provider.GetByStateAsync("GO", Arg.Any<CancellationToken>())
            .Returns(expected);

        var query = new GetMunicipalitiesByStateQuery("GO");

        var first = await _handler.Handle(query, CancellationToken.None);
        var second = await _handler.Handle(query, CancellationToken.None);

        second.Should().BeEquivalentTo(first);
        await _provider.Received(1).GetByStateAsync("GO", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DifferentUfs_FetchesSeparately()
    {
        _provider.GetByStateAsync("GO", Arg.Any<CancellationToken>())
            .Returns(new List<MunicipalityDto> { new() { Name = "Goiânia", IbgeCode = "5208707" } });

        _provider.GetByStateAsync("SP", Arg.Any<CancellationToken>())
            .Returns(new List<MunicipalityDto> { new() { Name = "São Paulo", IbgeCode = "3550308" } });

        await _handler.Handle(new GetMunicipalitiesByStateQuery("GO"), CancellationToken.None);
        await _handler.Handle(new GetMunicipalitiesByStateQuery("SP"), CancellationToken.None);

        await _provider.Received(1).GetByStateAsync("GO", Arg.Any<CancellationToken>());
        await _provider.Received(1).GetByStateAsync("SP", Arg.Any<CancellationToken>());
    }
}
