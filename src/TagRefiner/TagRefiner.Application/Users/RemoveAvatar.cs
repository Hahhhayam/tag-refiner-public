using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record RemoveAvatar : IRequest<Unit>;

internal sealed class RemoveAvatarHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<RemoveAvatar, Unit>
{
    public async Task<Unit> Handle(RemoveAvatar req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        user.RemoveAvatar();

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
