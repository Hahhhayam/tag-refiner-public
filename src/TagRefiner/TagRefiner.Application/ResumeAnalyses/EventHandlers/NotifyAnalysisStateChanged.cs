using AutoMapper;
using MediatR;
using TagRefiner.Application.Common;
using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.ResumeAnalyses.Events;

namespace TagRefiner.Application.ResumeAnalyses.EventHandlers;

/// <summary>
/// Pushes analysis state changes to connected WebSocket clients via SignalR.
/// Handles all terminal/progress events so the frontend can react in real time.
/// </summary>
internal sealed class NotifyAnalysisStateChanged(
    IResumeAnalysisRepository analyses,
    IAnalysisNotifier notifier,
    IMapper mapper)
    : INotificationHandler<DomainEventNotification<ResumeAnalysisStarted>>,
      INotificationHandler<DomainEventNotification<ResumeAnalysisCompleted>>,
      INotificationHandler<DomainEventNotification<ResumeAnalysisFailed>>,
      INotificationHandler<DomainEventNotification<ResumeAnalysisCancelled>>
{
    public Task Handle(DomainEventNotification<ResumeAnalysisStarted> n, CancellationToken ct)
        => NotifyAsync(n.Event.AnalysisId, ct);

    public Task Handle(DomainEventNotification<ResumeAnalysisCompleted> n, CancellationToken ct)
        => NotifyAsync(n.Event.AnalysisId, ct);

    public Task Handle(DomainEventNotification<ResumeAnalysisFailed> n, CancellationToken ct)
        => NotifyAsync(n.Event.AnalysisId, ct);

    public Task Handle(DomainEventNotification<ResumeAnalysisCancelled> n, CancellationToken ct)
        => NotifyAsync(n.Event.AnalysisId, ct);

    private async Task NotifyAsync(Guid analysisId, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(analysisId, ct);
        if (analysis is null) return;

        await notifier.NotifyStateChangedAsync(mapper.Map<AnalysisStateChangedDto>(analysis), ct);
    }
}
