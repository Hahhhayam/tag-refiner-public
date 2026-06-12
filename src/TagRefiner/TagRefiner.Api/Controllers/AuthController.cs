using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagRefiner.Application.Users;

namespace TagRefiner.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterCandidate req,
        CancellationToken ct)
    {
        var id = await mediator.Send(req, ct);
        return CreatedAtAction(nameof(Register), new { id }, id);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] Login req,
        CancellationToken ct)
    {
        var result = await mediator.Send(req, ct);
        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshToken req,
        CancellationToken ct)
    {
        var result = await mediator.Send(req, ct);
        if (result is null) return Unauthorized();
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromBody] Logout req,
        CancellationToken ct)
    {
        await mediator.Send(req, ct);
        return NoContent();
    }
}
