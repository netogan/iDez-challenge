using FluentAssertions;
using iDez.Application.Queries;

namespace iDez.UnitTests.Validators;

public class GetMunicipalitiesByStateQueryValidatorTests
{
    private readonly GetMunicipalitiesByStateQueryValidator _validator = new();

    [Theory]
    [InlineData("SP")]
    [InlineData("GO")]
    [InlineData("rj")]
    [InlineData("Mg")]
    public async Task Validate_ValidUf_ShouldNotHaveErrors(string uf)
    {
        var query = new GetMunicipalitiesByStateQuery(uf);
        var result = await _validator.ValidateAsync(query);
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_EmptyUf_ShouldHaveError()
    {
        var query = new GetMunicipalitiesByStateQuery("");
        var result = await _validator.ValidateAsync(query);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "UF is required.");
    }

    [Fact]
    public async Task Validate_SingleCharUf_ShouldHaveError()
    {
        var query = new GetMunicipalitiesByStateQuery("S");
        var result = await _validator.ValidateAsync(query);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "UF must be exactly 2 characters.");
    }

    [Fact]
    public async Task Validate_ThreeCharUf_ShouldHaveError()
    {
        var query = new GetMunicipalitiesByStateQuery("SPP");
        var result = await _validator.ValidateAsync(query);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "UF must be exactly 2 characters.");
    }

    [Theory]
    [InlineData("12")]
    [InlineData("S1")]
    [InlineData("1S")]
    [InlineData("@#")]
    public async Task Validate_NonLetterUf_ShouldHaveError(string uf)
    {
        var query = new GetMunicipalitiesByStateQuery(uf);
        var result = await _validator.ValidateAsync(query);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "UF must contain only letters.");
    }
}
