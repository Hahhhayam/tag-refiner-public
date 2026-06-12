using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.Enums;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Application.Users;

public record AddContactLink(string Kind, string Value) : IRequest<Unit>;

internal sealed class AddContactLinkValidator : AbstractValidator<AddContactLink>
{
    public AddContactLinkValidator()
    {
        RuleFor(x => x.Kind).NotEmpty()
            .Must(k => Enum.TryParse<ContactLinkKind>(k, true, out _))
            .WithMessage("Kind must be one of: Email, LinkedIn, GitHub, Telegram, Website, Other.");
        RuleFor(x => x.Value).NotEmpty();
    }
}

internal sealed class AddContactLinkHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<AddContactLink, Unit>
{
    public async Task<Unit> Handle(AddContactLink req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        var kind = Enum.Parse<ContactLinkKind>(req.Kind, ignoreCase: true);
        user.AddContactLink(new ContactLink(kind, req.Value));

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
