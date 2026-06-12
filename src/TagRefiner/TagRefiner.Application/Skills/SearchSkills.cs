using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.Skills;

namespace TagRefiner.Application.Skills;

public sealed record SearchSkills(string? Query, int MaxCount) : IRequest<IReadOnlyList<SearchSkills.Result>>
{
    public sealed record Result(Guid Id, string CanonicalName);
}

internal sealed class SearchSkillsValidator : AbstractValidator<SearchSkills>
{
    public SearchSkillsValidator()
    {
        RuleFor(x => x.MaxCount).InclusiveBetween(1, 100);
    }
}

internal sealed class SearchSkillsHandler(ISkillRepository skills)
    : IRequestHandler<SearchSkills, IReadOnlyList<SearchSkills.Result>>
{
    public async Task<IReadOnlyList<SearchSkills.Result>> Handle(SearchSkills req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Query))
        {
            var all = await skills.GetAllAsync(ct);
            return all.Take(req.MaxCount).Select(ToResult).ToList().AsReadOnly();
        }

        // The DB does the heavy lifting (filters down to candidate matches via LIKE);
        // ranking by occurrence count is a string-analysis concern that stays in memory,
        // applied only to the already-narrowed candidate set.
        var matches = await skills.SearchByNameAsync(req.Query, ct);

        return matches
            .Select(s => (Skill: s, Occurrences: CountOccurrences(s.CanonicalName.Value, req.Query)))
            .OrderByDescending(x => x.Occurrences)
            .ThenBy(x => x.Skill.CanonicalName.Value)
            .Take(req.MaxCount)
            .Select(x => ToResult(x.Skill))
            .ToList()
            .AsReadOnly();
    }

    private static SearchSkills.Result ToResult(Skill s) => new(s.Id, s.CanonicalName.Value);

    private static int CountOccurrences(string text, string query)
    {
        var count = 0;
        for (var i = text.IndexOf(query, StringComparison.OrdinalIgnoreCase);
             i != -1;
             i = text.IndexOf(query, i + query.Length, StringComparison.OrdinalIgnoreCase))
        {
            count++;
        }

        return count;
    }
}
