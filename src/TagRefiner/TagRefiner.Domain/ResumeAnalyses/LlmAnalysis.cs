using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Domain.ResumeAnalyses;

/// <summary>
/// Tracks the full lifecycle of a single LLM skill-level classification request:
/// Initial → Processing (message on queue) → Complete / Failed.
/// Persisted permanently as training data.
/// </summary>
public sealed class LlmAnalysis : Entity<Guid>
{
    public Guid AnalysisId { get; private set; }
    public Guid SkillId { get; private set; }
    public IEnumerable<string> ContextWindow { get; private set; } = null!;
    public ProcessState State { get; private set; }

    /// <summary>Populated only when State == Complete.</summary>
    public Level? PredictedLevel { get; private set; }

    /// <summary>Populated only when State == Complete.</summary>
    public Confidence? PredictionConfidence { get; private set; }

    public string? FailureReason { get; private set; }


    private LlmAnalysis() { } // ORM only

    internal LlmAnalysis(
        Guid id,
        Guid analysisId,
        Guid skillId,
        IEnumerable<string> contextWindow)
    {
        Id = id;
        AnalysisId = analysisId;
        SkillId = skillId;
        ContextWindow = contextWindow;
        State = ProcessState.Initial;
    }

    /// <summary>Called when the classification request is published to the message queue.</summary>
    public void MarkProcessing()
    {
        if (State != ProcessState.Initial)
            throw new DomainException("LLM analysis can only start from Initial state.");

        State = ProcessState.Processing;
    }

    /// <summary>Called when the LLM service posts results back via the callback endpoint.</summary>
    public void Complete(Level level, Confidence confidence)
    {
        if (State != ProcessState.Processing)
            throw new DomainException("LLM analysis can only complete from Processing state.");

        PredictedLevel = level;
        PredictionConfidence = confidence;
        State = ProcessState.Complete;
    }

    public void Fail(string reason)
    {
        if (State is ProcessState.Complete or ProcessState.Failed)
            throw new DomainException("LLM analysis has already reached a terminal state.");

        FailureReason = reason;
        State = ProcessState.Failed;
    }
}
