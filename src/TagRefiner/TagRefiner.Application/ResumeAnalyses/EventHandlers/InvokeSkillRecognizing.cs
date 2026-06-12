using MediatR;
using TagRefiner.Application.Common;
using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.ResumeAnalyses.Events;

namespace TagRefiner.Application.ResumeAnalyses.EventHandlers;

/// <summary>
/// Job triggered by NerAnalysisInitiated.
/// Transitions the NerAnalysis to Processing and publishes the request to the message queue.
/// </summary>
internal sealed class InvokeSkillRecognizing(
    IResumeAnalysisRepository analyses,
    ISkillRecognizerService recognizer,
    IUnitOfWork uow)
    : INotificationHandler<DomainEventNotification<NerAnalysisInitiated>>
{
    public async Task Handle(DomainEventNotification<NerAnalysisInitiated> notification, CancellationToken ct)
    {
        var evt = notification.Event;
        var analysis = await analyses.GetAsync(evt.AnalysisId, ct);
        if (analysis is null) return;

        analysis.StartNerProcessing();

        await recognizer.PublishAsync(
            evt.NerAnalysisId,
            evt.AnalysisId,
            analysis.NerAnalysis!.ResumeText,
            ct);

        await analyses.UpdateAsync(analysis, ct);
        await uow.SaveChangesAsync(ct);
    }
}
