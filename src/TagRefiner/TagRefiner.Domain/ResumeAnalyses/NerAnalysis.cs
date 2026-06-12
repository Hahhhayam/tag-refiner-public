using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Domain.ResumeAnalyses;

/// <summary>
/// Tracks the full lifecycle of a single NER (skill-recognition) request:
/// Initial → Processing (message on queue) → Complete / Failed.
/// Persisted permanently as training data.
/// </summary>
public sealed class NerAnalysis : Entity<Guid>
{
    public Guid AnalysisId { get; private set; }
    public ProcessState State { get; private set; }

    /// <summary>The resume text submitted to the NER service.</summary>
    public string ResumeText { get; private set; } = null!;

    /// <summary>Raw JSON response from the NER service, archived for training purposes.</summary>
    public string? ResponseJson { get; private set; }

    public string? FailureReason { get; private set; }

    private readonly List<DetectedSkill> _detectedSkills = [];
    public IReadOnlyCollection<DetectedSkill> DetectedSkills => _detectedSkills.AsReadOnly();


    private NerAnalysis() { } // ORM only

    internal NerAnalysis(Guid id, Guid analysisId, string resumeText)
    {
        Id = id;
        AnalysisId = analysisId;
        ResumeText = resumeText;
        State = ProcessState.Initial;
    }

    /// <summary>Called when the NER request is published to the message queue.</summary>
    public void MarkProcessing()
    {
        if (State != ProcessState.Initial)
            throw new DomainException("NER analysis can only start from Initial state.");

        State = ProcessState.Processing;
    }

    /// <summary>Called when the NER service posts results back via the callback endpoint.</summary>
    public void Complete(string responseJson, IReadOnlyCollection<DetectedSkill> detectedSkills)
    {
        if (State != ProcessState.Processing)
            throw new DomainException("NER analysis can only complete from Processing state.");

        ResponseJson = responseJson;
        _detectedSkills.AddRange(detectedSkills);
        State = ProcessState.Complete;
    }

    public void Fail(string reason)
    {
        if (State is ProcessState.Complete or ProcessState.Failed)
            throw new DomainException("NER analysis has already reached a terminal state.");

        FailureReason = reason;
        State = ProcessState.Failed;
    }
}
