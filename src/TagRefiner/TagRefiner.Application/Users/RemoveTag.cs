using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record RemoveTag(Guid SkillId) : IRequest<Unit>;

internal sealed class RemoveTagValidator : AbstractValidator<RemoveTag>
{
    public RemoveTagValidator()
    {
        RuleFor(x => x.SkillId).NotEmpty();
    }
}

internal sealed class RemoveTagHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<RemoveTag, Unit>
{
    public async Task<Unit> Handle(RemoveTag req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        user.RemoveTag(req.SkillId);

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
