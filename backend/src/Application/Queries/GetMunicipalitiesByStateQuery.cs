using iDez.Domain.DTOs;
using MediatR;

namespace iDez.Application.Queries;

public sealed record GetMunicipalitiesByStateQuery(string Uf) : IRequest<IEnumerable<MunicipalityDto>>;
