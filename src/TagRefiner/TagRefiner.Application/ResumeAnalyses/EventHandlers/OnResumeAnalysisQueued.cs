using MediatR;
using TagRefiner.Application.Common;
using TagRefiner.Domain.ResumeAnalyses.Events;

namespace TagRefiner.Application.ResumeAnalyses.EventHandlers;

/// <summary>
/// Bridges the ResumeAnalysisQueued domain event to the StartResumeAnalysis command.
/// </summary>
internal sealed class OnResumeAnalysisQueued(IMediator mediator)
    : INotificationHandler<DomainEventNotification<ResumeAnalysisQueued>>
{
    public Task Handle(DomainEventNotification<ResumeAnalysisQueued> notification, CancellationToken ct)
        => mediator.Send(new StartResumeAnalysis(notification.Event.AnalysisId), ct);
}
