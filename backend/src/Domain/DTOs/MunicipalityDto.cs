namespace iDez.Domain.DTOs;

public sealed record MunicipalityDto
{
    public required string Name { get; init; }
    public required string IbgeCode { get; init; }
}
