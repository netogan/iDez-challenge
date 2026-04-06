using iDez.Api.Contracts;
using iDez.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace iDez.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class MunicipalitiesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MunicipalitiesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{uf}")]
    [ProducesResponseType(typeof(PaginatedResponse<MunicipalityResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetByState(
        string uf,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = new GetMunicipalitiesByStateQuery(uf);
        var result = await _mediator.Send(query, cancellationToken);

        var items = result.Select(m => new MunicipalityResponse
        {
            Name = m.Name,
            IbgeCode = m.IbgeCode
        }).ToList();

        var totalCount = items.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        var pagedItems = items.Skip((page - 1) * pageSize).Take(pageSize);

        var response = new PaginatedResponse<MunicipalityResponse>
        {
            Data = pagedItems,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };

        return Ok(response);
    }
}
