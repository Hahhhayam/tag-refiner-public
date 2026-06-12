using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Skills;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record AddManualTag(Guid SkillId, string Level) : IRequest<Unit>;

internal sealed class AddManualTagValidator : AbstractValidator<AddManualTag>
{
    public AddManualTagValidator()
    {
        RuleFor(x => x.SkillId).NotEmpty();
        RuleFor(x => x.Level).NotEmpty()
            .Must(l => Enum.TryParse<Level>(l, true, out _))
            .WithMessage("Level must be one of: Junior, Middle, Senior, Expert.");
    }
}

internal sealed class AddManualTagHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    ISkillRepository skills,
    IUnitOfWork uow)
    : IRequestHandler<AddManualTag, Unit>
{
    public async Task<Unit> Handle(AddManualTag req, CancellationToken ct)
    {
        // Skill must already exist in the catalog (rule 12)
        var skill = await skills.GetAsync(req.SkillId, ct)
            ?? throw new NotFoundException(nameof(Skill), req.SkillId);

        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        var level = Enum.Parse<Level>(req.Level, ignoreCase: true);
        user.AddManualTag(skill.Id, level);

        await users.UpdateAsync(user, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
