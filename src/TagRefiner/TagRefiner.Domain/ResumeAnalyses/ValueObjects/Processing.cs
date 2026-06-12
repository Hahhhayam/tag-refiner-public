using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Domain.ResumeAnalyses.ValueObjects;

/// <summary>
/// Immutable value object that tracks the lifecycle state of a ResumeAnalysis (rule 22).
/// Transition methods return a new instance; fields cannot be set directly.
/// </summary>
public sealed record Processing
{
    public AnalysisState State { get; }
    public bool IsTerminal => State is AnalysisState.Completed or AnalysisState.Failed or AnalysisState.Cancelled;

    public DateTimeOffset? StartedAt { get; }
    public DateTimeOffset? CompletedAt { get; }
    public string? FailureReason { get; }

    private Processing(
        AnalysisState state,
        DateTimeOffset? startedAt,
        DateTimeOffset? completedAt,
        string? failureReason)
    {
        State = state;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        FailureReason = failureReason;
    }

    public static Processing Queued() =>
        new(AnalysisState.Queued, null, null, null);

    public Processing Start()
    {
        if (State != AnalysisState.Queued)
            throw new DomainException("Only a queued analysis can be started.");

        return new Processing(AnalysisState.Running, DateTimeOffset.UtcNow, null, null);
    }

    public Processing Complete()
    {
        if (State != AnalysisState.Running)
            throw new DomainException("Only a running analysis can be completed.");

        return new Processing(AnalysisState.Completed, StartedAt, DateTimeOffset.UtcNow, null);
    }

    public Processing Cancel() =>
        State is AnalysisState.Completed or AnalysisState.Failed or AnalysisState.Cancelled
            ? throw new DomainException("Analysis has already reached a terminal state.")
            : new(AnalysisState.Cancelled, StartedAt, DateTimeOffset.UtcNow, null);

    public Processing Fail(string reason)
    {
        if (State is AnalysisState.Completed or AnalysisState.Failed or AnalysisState.Cancelled)
            throw new DomainException("Analysis has already reached a terminal state.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Failure reason cannot be empty.");

        return new Processing(AnalysisState.Failed, StartedAt, DateTimeOffset.UtcNow, reason);
    }
}
