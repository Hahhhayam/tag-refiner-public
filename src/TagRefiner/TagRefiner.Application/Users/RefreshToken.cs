using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;

namespace TagRefiner.Application.Users;

public record RefreshToken(string Token) : IRequest<RefreshToken.Result>
{
    public sealed record Result(string AccessToken, DateTimeOffset ExpiresAt);
}

internal sealed class RefreshTokenValidator : AbstractValidator<RefreshToken>
{
    public RefreshTokenValidator()
    {
        RuleFor(x => x.Token).NotEmpty();
    }
}

internal sealed class RefreshTokenHandler(ITokenService tokens)
    : IRequestHandler<RefreshToken, RefreshToken.Result>
{
    public async Task<RefreshToken.Result> Handle(RefreshToken req, CancellationToken ct)
    {
        var issued = await tokens.RefreshAsync(req.Token, ct)
            ?? throw new NotFoundException("RefreshToken", req.Token);

        return new RefreshToken.Result(issued.AccessToken, issued.ExpiresAt);
    }
}
