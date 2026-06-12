using AutoMapper;
using FluentValidation;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Dtos;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record SearchCandidates(IReadOnlyList<SearchCandidates.Filter> Filters, int Page, int PageSize)
    : IRequest<PagedResult<CandidateSummaryDto>>
{
    public sealed record Filter(Guid SkillId, string MinLevel);
}

internal sealed class SearchCandidatesValidator : AbstractValidator<SearchCandidates>
{
    public SearchCandidatesValidator()
    {
        RuleForEach(x => x.Filters).ChildRules(f =>
        {
            f.RuleFor(x => x.SkillId).NotEmpty();
            f.RuleFor(x => x.MinLevel).NotEmpty()
                .Must(l => Enum.TryParse<Level>(l, true, out _))
                .WithMessage("MinLevel must be one of: Junior, Middle, Senior, Expert.");
        });

        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

internal sealed class SearchCandidatesHandler(
    IUserRepository users,
    ISkillRepository skills,
    IMapper mapper)
    : IRequestHandler<SearchCandidates, PagedResult<CandidateSummaryDto>>
{
    private const int MaxTagsPerCandidate = 5;

    public async Task<PagedResult<CandidateSummaryDto>> Handle(SearchCandidates req, CancellationToken ct)
    {
        var filters = req.Filters
            .Select(f => new SkillLevelFilter(f.SkillId, Enum.Parse<Level>(f.MinLevel, ignoreCase: true)))
            .ToList();
        var filterSkillIds = filters.Select(f => f.SkillId).ToHashSet();

        var matchingUsers = await users.SearchBySkillsAsync(filters, ct);

        var page = matchingUsers
            .Skip((req.Page - 1) * req.PageSize)
            .Take(req.PageSize)
            .ToList();

        var visibleTagsByUser = page.ToDictionary(u => u.Id, u => SelectVisibleTags(u.Profile.Tags, filterSkillIds));

        var allSkillIds = visibleTagsByUser.Values
            .SelectMany(tags => tags.Select(t => t.SkillId))
            .Distinct();
        var skillNames = await skills.LookupByIdsAsync(allSkillIds, ct);

        var items = page
            .Select(u => new CandidateSummaryDto(
                u.Id,
                u.Profile.DisplayName.Value,
                u.Profile.Avatar?.Value,
                MapTags(visibleTagsByUser[u.Id], skillNames)))
            .ToList()
            .AsReadOnly();

        return new PagedResult<CandidateSummaryDto>(items, matchingUsers.Count, req.Page, req.PageSize);
    }

    // Whichever skills the caller filtered by (if any) are sorted to the front — stably,
    // so ties keep their original relative order — and the list is capped at MaxTagsPerCandidate.
    private static IReadOnlyList<Tag> SelectVisibleTags(IReadOnlyCollection<Tag> tags, IReadOnlySet<Guid> filterSkillIds)
    {
        if (filterSkillIds.Count == 0)
            return tags.Take(MaxTagsPerCandidate).ToList();

        return tags
            .OrderByDescending(t => filterSkillIds.Contains(t.SkillId))
            .Take(MaxTagsPerCandidate)
            .ToList();
    }

    // AutoMapper resolves TagDto.SkillName from a single context item, so a whole
    // collection can't be mapped in one call (every element would share the same
    // resolved name) — each tag is mapped individually with its own lookup result.
    private IReadOnlyList<TagDto> MapTags(IReadOnlyCollection<Tag> tags, Dictionary<Guid, string> skillNames) =>
        tags
            .Select(tag =>
            {
                skillNames.TryGetValue(tag.SkillId, out var skillName);
                return mapper.Map<TagDto>(tag, opts => opts.Items[nameof(TagDto.SkillName)] = skillName);
            })
            .ToList()
            .AsReadOnly();
}
