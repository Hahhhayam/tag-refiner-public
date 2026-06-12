using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;

namespace TagRefiner.Application.Skills;

public sealed record GetAllSkills : IRequest<IReadOnlyList<GetAllSkills.Result>>
{
    public sealed record Result(Guid Id, string CanonicalName);
}

internal sealed class GetAllSkillsHandler(ISkillRepository skills)
    : IRequestHandler<GetAllSkills, IReadOnlyList<GetAllSkills.Result>>
{
    public async Task<IReadOnlyList<GetAllSkills.Result>> Handle(GetAllSkills req, CancellationToken ct)
    {
        var all = await skills.GetAllAsync(ct);
        return all.Select(s => new GetAllSkills.Result(s.Id, s.CanonicalName.Value)).ToList().AsReadOnly();
    }
}
