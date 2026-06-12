using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagRefiner.Application.Users;

namespace TagRefiner.Api.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public sealed class ProfileController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetMyProfile(CancellationToken ct)
    {
        var result = await mediator.Send(new GetMyProfile(), ct);
        return Ok(result);
    }

    [HttpPut("display-name")]
    public async Task<IActionResult> UpdateDisplayName(
        [FromBody] UpdateDisplayName req,
        CancellationToken ct)
    {
        await mediator.Send(req, ct);
        return NoContent();
    }

    [HttpPut("avatar")]
    public async Task<IActionResult> SetAvatar(
        [FromBody] SetAvatar req,
        CancellationToken ct)
    {
        await mediator.Send(req, ct);
        return NoContent();
    }

    [HttpDelete("avatar")]
    public async Task<IActionResult> RemoveAvatar(CancellationToken ct)
    {
        await mediator.Send(new RemoveAvatar(), ct);
        return NoContent();
    }

    [HttpPost("contact-links")]
    public async Task<IActionResult> AddContactLink(
        [FromBody] AddContactLink req,
        CancellationToken ct)
    {
        await mediator.Send(req, ct);
        return NoContent();
    }

    [HttpDelete("contact-links")]
    public async Task<IActionResult> RemoveContactLink(
        [FromBody] RemoveContactLink req,
        CancellationToken ct)
    {
        await mediator.Send(req, ct);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAccount(CancellationToken ct)
    {
        await mediator.Send(new DeleteAccount(), ct);
        return NoContent();
    }
}
