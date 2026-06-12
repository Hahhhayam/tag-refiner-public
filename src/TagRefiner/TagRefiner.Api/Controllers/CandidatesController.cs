using MediatR;
using Microsoft.AspNetCore.Mvc;
using TagRefiner.Application.Users;

namespace TagRefiner.Api.Controllers;

[ApiController]
[Route("api/candidates")]
public sealed class CandidatesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] IReadOnlyList<SearchCandidates.Filter>? filters,
        [FromQuery] int? page,
        [FromQuery] int? pageSize,
        CancellationToken ct)
    {
        var result = await mediator.Send(new SearchCandidates(filters ?? [], page ?? 1, pageSize ?? 20), ct);
        return Ok(result);
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetPublicProfile(Guid userId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPublicProfile(userId), ct);
        if (result is null) return NotFound();
        return Ok(result);
    }
}
