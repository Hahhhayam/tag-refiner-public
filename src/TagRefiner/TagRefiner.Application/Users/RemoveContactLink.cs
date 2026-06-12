using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.Enums;

namespace TagRefiner.Application.Users;

public record RemoveContactLink(string Kind, string Value) : IRequest<Unit>;

internal sealed class RemoveContactLinkValidator : AbstractValidator<RemoveContactLink>
{
    public RemoveContactLinkValidator()
    {
        RuleFor(x => x.Kind).NotEmpty();
        RuleFor(x => x.Value).NotEmpty();
    }
}

internal sealed class RemoveContactLinkHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<RemoveContactLink, Unit>
{
    public async Task<Unit> Handle(RemoveContactLink req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        var kind = Enum.Parse<ContactLinkKind>(req.Kind, ignoreCase: true);
        user.RemoveContactLink(kind, req.Value);

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
