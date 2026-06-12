using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagRefiner.Application.Users;

namespace TagRefiner.Api.Controllers;

[ApiController]
[Route("api/profile/tags")]
[Authorize]
public sealed class TagsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> AddTag(
        [FromBody] AddManualTag req,
        CancellationToken ct)
    {
        await mediator.Send(req, ct);
        return NoContent();
    }

    [HttpPut("{skillId:guid}")]
    public async Task<IActionResult> ChangeTagLevel(
        Guid skillId,
        [FromBody] ChangeTagLevel req,
        CancellationToken ct)
    {
        await mediator.Send(req with { SkillId = skillId }, ct);
        return NoContent();
    }

    [HttpDelete("{skillId:guid}")]
    public async Task<IActionResult> RemoveTag(Guid skillId, CancellationToken ct)
    {
        await mediator.Send(new RemoveTag(skillId), ct);
        return NoContent();
    }
}
