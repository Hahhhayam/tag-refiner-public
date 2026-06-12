using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Application.Users;

public record Login(string Email, string Password) : IRequest<Login.Result>
{
    public sealed record Result(
        string AccessToken,
        string RefreshToken,
        DateTimeOffset AccessTokenExpiresAt);
}

internal sealed class LoginValidator : AbstractValidator<Login>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}

internal sealed class LoginHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    ITokenService tokens)
    : IRequestHandler<Login, Login.Result>
{
    public async Task<Login.Result> Handle(Login req, CancellationToken ct)
    {
        var email = new Email(req.Email);
        var user = await users.GetByEmailAsync(email, ct)
            ?? throw new NotFoundException(nameof(User), req.Email);

        if (!hasher.Verify(req.Password, user.PasswordHash.Value))
            throw new NotFoundException(nameof(User), req.Email); // intentionally vague (rule 3)

        var pair = await tokens.IssueAsync(user.Id, ct);

        return new Login.Result(pair.AccessToken, pair.RefreshToken, pair.AccessTokenExpiresAt);
    }
}
