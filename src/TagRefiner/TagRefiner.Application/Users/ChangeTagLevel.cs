using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record ChangeTagLevel(Guid SkillId, string NewLevel) : IRequest<Unit>;

internal sealed class ChangeTagLevelValidator : AbstractValidator<ChangeTagLevel>
{
    public ChangeTagLevelValidator()
    {
        RuleFor(x => x.SkillId).NotEmpty();
        RuleFor(x => x.NewLevel).NotEmpty()
            .Must(l => Enum.TryParse<Level>(l, true, out _))
            .WithMessage("Level must be one of: Junior, Middle, Senior, Expert.");
    }
}

internal sealed class ChangeTagLevelHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<ChangeTagLevel, Unit>
{
    public async Task<Unit> Handle(ChangeTagLevel req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        var level = Enum.Parse<Level>(req.NewLevel, ignoreCase: true);
        user.ChangeTagLevel(req.SkillId, level);

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
