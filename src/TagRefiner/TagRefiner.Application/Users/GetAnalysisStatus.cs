using AutoMapper;
using MediatR;
using System.Runtime.CompilerServices;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Dtos;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Application.Users;

public record GetAnalysisStatus(Guid AnalysisId) : IRequest<GetAnalysisStatus.Result?>
{
    public sealed record Result(
        Guid Id,
        AnalysisState State,
        DateTimeOffset? StartedAt,
        DateTimeOffset? CompletedAt,
        string? FailureReason,
        IReadOnlyList<TagDto> AppliedTags);
}

internal sealed class GetAnalysisStatusHandler(
    IResumeAnalysisRepository analyses,
    ISkillRepository skills,
    IMapper mapper)
    : IRequestHandler<GetAnalysisStatus, GetAnalysisStatus.Result?>
{
    public async Task<GetAnalysisStatus.Result?> Handle(GetAnalysisStatus req, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(req.AnalysisId, ct);
        if (analysis is null) return null;

        var appliedTags = await MapSuggestedTagsAsync(analysis, ct).ToListAsync(ct);

        return new GetAnalysisStatus.Result(
            analysis.Id,
            analysis.Processing.State,
            analysis.Processing.StartedAt,
            analysis.Processing.CompletedAt,
            analysis.Processing.FailureReason,
            appliedTags);
    }

    private async IAsyncEnumerable<TagDto> MapSuggestedTagsAsync(ResumeAnalysis analysis, [EnumeratorCancellation] CancellationToken ct)
    {
        var suggested = analysis.GetSuggestedTags();
        var skillNames = await skills.LookupByIdsAsync([.. suggested.Select(t => t.SkillId)], ct);
        foreach (var tag in suggested)
        {
            skillNames.TryGetValue(tag.SkillId, out var skillName);
            yield return mapper.Map<TagDto>(tag, opts => opts.Items[nameof(TagDto.SkillName)] = skillName);
        }
    }
}
