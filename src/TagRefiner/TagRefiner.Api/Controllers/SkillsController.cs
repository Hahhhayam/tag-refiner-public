using MediatR;
using Microsoft.AspNetCore.Mvc;
using TagRefiner.Application.Skills;

namespace TagRefiner.Api.Controllers;

[ApiController]
[Route("api/skills")]
public sealed class SkillsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllSkills(), ct);
        return Ok(result);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? query, 
        [FromQuery] int? maxCount, 
        CancellationToken ct)
    {
        var result = await mediator.Send(new SearchSkills(query, maxCount ?? 20), ct);
        return Ok(result);
    }
}
