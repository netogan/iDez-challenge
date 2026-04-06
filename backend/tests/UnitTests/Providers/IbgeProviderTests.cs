using System.Net;
using FluentAssertions;
using iDez.Infrastructure.Providers.Ibge;
using iDez.SharedKernel.Exceptions;
using iDez.UnitTests.Helpers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace iDez.UnitTests.Providers;

public class IbgeProviderTests
{
    private readonly ILogger<IbgeProvider> _logger = NullLogger<IbgeProvider>.Instance;

    private IbgeProvider CreateProvider(string json, HttpStatusCode statusCode = HttpStatusCode.OK)
    {
        var handler = new MockHttpMessageHandler(json, statusCode);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://servicodados.ibge.gov.br")
        };
        return new IbgeProvider(httpClient, _logger);
    }

    [Fact]
    public async Task GetByStateAsync_ValidResponse_ReturnsMappedDtos()
    {
        var json = """
        [
            {"id": 5208707, "nome": "Goiânia"},
            {"id": 5201108, "nome": "Anápolis"}
        ]
        """;

        var provider = CreateProvider(json);
        var result = (await provider.GetByStateAsync("GO")).ToList();

        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Goiânia");
        result[0].IbgeCode.Should().Be("5208707");
        result[1].Name.Should().Be("Anápolis");
        result[1].IbgeCode.Should().Be("5201108");
    }

    [Fact]
    public async Task GetByStateAsync_EmptyArray_ReturnsEmpty()
    {
        var provider = CreateProvider("[]");
        var result = await provider.GetByStateAsync("XX");
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByStateAsync_ServerError_ThrowsExternalProviderException()
    {
        var provider = CreateProvider("Internal Server Error", HttpStatusCode.InternalServerError);

        var act = () => provider.GetByStateAsync("GO");

        await act.Should().ThrowAsync<ExternalProviderException>()
            .WithMessage("*IBGE*GO*");
    }
}
