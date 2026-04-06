using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using iDez.Api.Contracts;
using iDez.Application.Interfaces;
using iDez.Domain.DTOs;
using iDez.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace iDez.IntegrationTests;

public class MunicipalitiesEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly IMunicipalityProvider _mockProvider;

    public MunicipalitiesEndpointTests(WebApplicationFactory<Program> factory)
    {
        _mockProvider = Substitute.For<IMunicipalityProvider>();

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace the provider factory with one that returns our mock
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(IMunicipalityProviderFactory));
                if (descriptor != null) services.Remove(descriptor);

                var mockFactory = Substitute.For<IMunicipalityProviderFactory>();
                mockFactory.Create().Returns(_mockProvider);
                services.AddSingleton(mockFactory);
            });
        });
    }

    [Fact]
    public async Task GetByState_ValidUf_Returns200WithData()
    {
        var municipalities = new List<MunicipalityDto>
        {
            new() { Name = "Goiânia", IbgeCode = "5208707" },
            new() { Name = "Anápolis", IbgeCode = "5201108" }
        };

        _mockProvider.GetByStateAsync("GO", Arg.Any<CancellationToken>())
            .Returns(municipalities);

        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/municipalities/GO");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        json.GetProperty("totalCount").GetInt32().Should().Be(2);
        json.GetProperty("page").GetInt32().Should().Be(1);
        json.GetProperty("data").GetArrayLength().Should().Be(2);
    }

    [Fact]
    public async Task GetByState_Pagination_ReturnsCorrectPage()
    {
        var municipalities = Enumerable.Range(1, 25).Select(i =>
            new MunicipalityDto { Name = $"City {i}", IbgeCode = $"{i}" }).ToList();

        _mockProvider.GetByStateAsync("GO", Arg.Any<CancellationToken>())
            .Returns(municipalities);

        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/municipalities/GO?page=2&pageSize=10");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        json.GetProperty("page").GetInt32().Should().Be(2);
        json.GetProperty("pageSize").GetInt32().Should().Be(10);
        json.GetProperty("totalCount").GetInt32().Should().Be(25);
        json.GetProperty("totalPages").GetInt32().Should().Be(3);
        json.GetProperty("data").GetArrayLength().Should().Be(10);
    }

    [Theory]
    [InlineData("A")]
    [InlineData("ABC")]
    [InlineData("12")]
    public async Task GetByState_InvalidUf_Returns400(string uf)
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync($"/api/municipalities/{uf}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetByState_ProviderThrows_Returns502()
    {
        _mockProvider.GetByStateAsync("GO", Arg.Any<CancellationToken>())
            .Throws(new SharedKernel.Exceptions.ExternalProviderException("Provider failed"));

        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/municipalities/GO");

        response.StatusCode.Should().Be(HttpStatusCode.BadGateway);
    }

    [Fact]
    public async Task GetByState_ResponseHasJsonContentType()
    {
        _mockProvider.GetByStateAsync("SP", Arg.Any<CancellationToken>())
            .Returns(new List<MunicipalityDto>());

        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/municipalities/SP");

        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }
}
