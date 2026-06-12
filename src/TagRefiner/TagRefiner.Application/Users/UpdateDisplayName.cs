using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Application.Users;

public record UpdateDisplayName(string NewDisplayName) : IRequest<Unit>;

internal sealed class UpdateDisplayNameValidator : AbstractValidator<UpdateDisplayName>
{
    public UpdateDisplayNameValidator()
    {
        RuleFor(x => x.NewDisplayName).NotEmpty().MaximumLength(256);
    }
}

internal sealed class UpdateDisplayNameHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<UpdateDisplayName, Unit>
{
    public async Task<Unit> Handle(UpdateDisplayName req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        user.UpdateDisplayName(new DisplayName(req.NewDisplayName));

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
