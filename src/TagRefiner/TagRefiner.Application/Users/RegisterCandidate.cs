using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Application.Users;

public record RegisterCandidate(
    string Email,
    string DisplayName,
    string Password) : IRequest<Guid>;

internal sealed class RegisterCandidateValidator : AbstractValidator<RegisterCandidate>
{
    public RegisterCandidateValidator()
    {
        RuleFor(x => x.Email).NotEmpty().MaximumLength(256);
        RuleFor(x => x.DisplayName).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
    }
}

internal sealed class RegisterCandidateHandler(
    IUserRepository users,
    IPasswordHasher hasher,
    IUnitOfWork uow)
    : IRequestHandler<RegisterCandidate, Guid>
{
    public async Task<Guid> Handle(RegisterCandidate req, CancellationToken ct)
    {
        var email = new Email(req.Email);

        if (await users.EmailExistsAsync(email, ct))
            throw new ConflictException($"Email '{req.Email}' is already registered.");

        var hash = new PasswordHash(hasher.Hash(req.Password));
        var displayName = new DisplayName(req.DisplayName);

        var user = User.Register(email, hash, displayName);

        await users.AddAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return user.Id;
    }
}
