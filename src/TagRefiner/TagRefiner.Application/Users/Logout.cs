using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Services;

namespace TagRefiner.Application.Users;

public record Logout(string RefreshToken) : IRequest<Unit>;

internal sealed class LogoutValidator : AbstractValidator<Logout>
{
    public LogoutValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty();
    }
}

internal sealed class LogoutHandler(ITokenService tokens)
    : IRequestHandler<Logout, Unit>
{
    public async Task<Unit> Handle(Logout req, CancellationToken ct)
    {
        await tokens.RevokeAsync(req.RefreshToken, ct);
        return Unit.Value;
    }
}
