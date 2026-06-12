using MediatR;
using TagRefiner.Application.Common;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;
using TagRefiner.Domain.Users.Enums;
using TagRefiner.Domain.Users.Events;

namespace TagRefiner.Application.Users.EventHandlers;

/// <summary>
/// Records the candidate's tag state — as it stood at the moment of re-upload — onto
/// the analysis being superseded. "Satisfies" each raw ReplacedTag projection into a
/// full TagData (skill name via lookup, confidence resolved per provenance) before
/// calling ResumeAnalysis.Replace, since the User aggregate can't perform those
/// cross-aggregate lookups itself.
/// </summary>
internal sealed class OnAnalysisReplaced(
    IResumeAnalysisRepository analyses,
    ISkillRepository skills,
    IUnitOfWork uow)
    : INotificationHandler<DomainEventNotification<AnalysisReplaced>>
{
    public async Task Handle(DomainEventNotification<AnalysisReplaced> notification, CancellationToken ct)
    {
        var evt = notification.Event;

        var analysis = await analyses.GetAsync(evt.PreviousAnalysisId, ct);
        if (analysis is not { Processing.State: AnalysisState.Completed, FinalizedTags: null }) return;

        var skillNames = await skills.LookupByIdsAsync(evt.Tags.Select(t => t.SkillId), ct);

        var confidenceBySkill = analysis.LlmAnalyses
            .Where(l => l.State == ProcessState.Complete)
            .GroupBy(l => l.SkillId)
            .ToDictionary(
                keySelector: l => l.Key, 
                elementSelector: l => l
                    .Select(x => new { pred = x.PredictionConfidence!.Value, level = x.PredictedLevel })
                    .MaxBy(x => x.level)!
                        .pred
            );

        var tags = evt.Tags
            .Select(tag => new TagData(
                tag.SkillId,
                skillNames.GetValueOrDefault(tag.SkillId, string.Empty),
                tag.Level,
                tag.Provenance == Provenance.Manual
                    ? 1.0
                    : confidenceBySkill.GetValueOrDefault(tag.SkillId)))
            .ToList();

        analysis.Replace(tags);
        await analyses.UpdateAsync(analysis, ct);

        await uow.SaveChangesAsync(ct);
    }
}
