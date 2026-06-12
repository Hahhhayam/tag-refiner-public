using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Application.Users;

public record SetAvatar(string AvatarUrl) : IRequest<Unit>;

internal sealed class SetAvatarValidator : AbstractValidator<SetAvatar>
{
    public SetAvatarValidator()
    {
        RuleFor(x => x.AvatarUrl).NotEmpty();
    }
}

internal sealed class SetAvatarHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<SetAvatar, Unit>
{
    public async Task<Unit> Handle(SetAvatar req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        user.SetAvatar(new AvatarUrl(req.AvatarUrl));

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
