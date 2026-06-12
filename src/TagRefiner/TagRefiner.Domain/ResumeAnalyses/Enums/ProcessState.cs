namespace TagRefiner.Domain.ResumeAnalyses.Enums;

/// <summary>
/// Lifecycle state of a sub-process (NerAnalysis or LlmAnalysis).
/// Initial  → analysis record created; waiting to be dispatched to the queue.
/// Processing → message published to the message queue; external service is working.
/// Complete  → external service responded successfully.
/// Failed    → external service returned an error or timed out.
/// </summary>
public enum ProcessState
{
    Initial,
    Processing,
    Complete,
    Failed,
}
