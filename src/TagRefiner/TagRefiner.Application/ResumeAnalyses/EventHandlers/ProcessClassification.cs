using MediatR;
using TagRefiner.Application.Common;
using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.ResumeAnalyses.Events;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Application.ResumeAnalyses.EventHandlers;

/// <summary>
/// Job triggered by LlmAnalysesInitiated.
/// For each pending LlmAnalysis, transitions it to Processing and publishes
/// the classification request to the message queue.
/// </summary>
internal sealed class ProcessClassification(
    IResumeAnalysisRepository analyses,
    ISkillRepository skills,
    ISkillLevelClassifier classifier,
    IUnitOfWork uow)
    : INotificationHandler<DomainEventNotification<LlmAnalysesInitiated>>
{
    public async Task Handle(DomainEventNotification<LlmAnalysesInitiated> notification, CancellationToken ct)
    {
        var evt = notification.Event;
        var analysis = await analyses.GetAsync(evt.AnalysisId, ct);
        if (analysis is null) return;

        foreach (var llmAnalysisId in evt.LlmAnalysisIds)
        {
            var llmAnalysis = analysis.LlmAnalyses.FirstOrDefault(l => l.Id == llmAnalysisId);
            if (llmAnalysis is null) continue;

            var skill = await skills.GetAsync(llmAnalysis.SkillId, ct);
            if (skill is null) continue;

            analysis.StartLlmProcessing(llmAnalysisId);

            await classifier.PublishAsync(
                llmAnalysisId,
                evt.AnalysisId,
                skill.CanonicalName.Value,
                new AnalysysContext(llmAnalysis.ContextWindow),
                ct);
        }

        await analyses.UpdateAsync(analysis, ct);
        await uow.SaveChangesAsync(ct);
    }
}
