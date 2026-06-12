using System.Text.Json;
using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.ResumeAnalyses.Events;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Domain.ResumeAnalyses;

public sealed class ResumeAnalysis : AggregateRoot<Guid>
{
    /// <summary>
    /// Nullable to support anonymisation on user deletion.
    /// </summary>
    public Guid? UserId { get; private set; }
    public Resume ResumeSnapshot { get; private set; } = null!;
    public Processing Processing { get; private set; } = null!;

    public NerAnalysis? NerAnalysis { get; private set; }

    private readonly List<LlmAnalysis> _llmAnalyses = [];
    public IReadOnlyCollection<LlmAnalysis> LlmAnalyses => _llmAnalyses.AsReadOnly();

    public string? FinalizedTags { get; private set; }

    private ResumeAnalysis() { } // ORM only

    public static ResumeAnalysis Queue(Guid userId, Resume resumeSnapshot)
    {
        var analysis = new ResumeAnalysis
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ResumeSnapshot = resumeSnapshot,
            Processing = Processing.Queued(),
        };

        analysis.Raise(new ResumeAnalysisQueued(analysis.Id, userId, DateTimeOffset.UtcNow));
        return analysis;
    }

    public void Start()
    {
        Processing = Processing.Start();
        Raise(new ResumeAnalysisStarted(Id, UserId!.Value, DateTimeOffset.UtcNow));
    }

    public void InitiateNerAnalysis(string resumeText)
    {
        if (Processing.State != AnalysisState.Running)
            throw new DomainException("NER analysis can only be initiated while the analysis is running.");

        if (NerAnalysis is not null)
            throw new DomainException("NER analysis has already been initiated for this analysis.");

        NerAnalysis = new NerAnalysis(Guid.NewGuid(), Id, resumeText);
        Raise(new NerAnalysisInitiated(Id, NerAnalysis.Id, DateTimeOffset.UtcNow));
    }

    public void StartNerProcessing()
    {
        if (NerAnalysis is null)
            throw new DomainException("NER analysis has not been initiated.");

        NerAnalysis.MarkProcessing();
    }

    public void CompleteNerAnalysis(string responseJson, IReadOnlyCollection<DetectedSkill> detectedSkills)
    {
        if (Processing.State != AnalysisState.Running)
            throw new DomainException("Cannot record NER results: analysis is not running.");

        if (NerAnalysis is null)
            throw new DomainException("NER analysis has not been initiated.");

        NerAnalysis.Complete(responseJson, detectedSkills);
    }

    public void FailNerAnalysis(Guid nerAnalysisId, string reason)
    {
        if (Processing.State != AnalysisState.Running)
            throw new DomainException("Cannot record NER failure: analysis is not running.");

        if (NerAnalysis is null || NerAnalysis.Id != nerAnalysisId)
            throw new DomainException($"NER analysis {nerAnalysisId} not found.");

        NerAnalysis.Fail(reason);
        Fail(reason);
    }

    public void InitiateLlmAnalyses(IReadOnlyList<(Guid SkillId, IEnumerable<string> Context)> skillAnalyses)
    {
        if (Processing.State != AnalysisState.Running)
            throw new DomainException("LLM analyses can only be initiated while the analysis is running.");

        if (skillAnalyses.Count == 0)
        {
            Complete();
            return;
        }

        var ids = new List<Guid>(skillAnalyses.Count);
        foreach (var (skillId, context) in skillAnalyses)
        {
            var llmAnalysis = new LlmAnalysis(Guid.NewGuid(), Id, skillId, context);
            _llmAnalyses.Add(llmAnalysis);
            ids.Add(llmAnalysis.Id);
        }

        Raise(new LlmAnalysesInitiated(Id, ids.AsReadOnly(), DateTimeOffset.UtcNow));
    }

    public void StartLlmProcessing(Guid llmAnalysisId)
    {
        var llmAnalysis = _llmAnalyses.FirstOrDefault(l => l.Id == llmAnalysisId)
            ?? throw new DomainException($"LLM analysis {llmAnalysisId} not found.");

        llmAnalysis.MarkProcessing();
    }

    public void RecordLlmResult(Guid llmAnalysisId, Level level, float confidence)
    {
        if (Processing.State != AnalysisState.Running)
            throw new DomainException("Cannot record LLM result: analysis is not running.");

        var llmAnalysis = _llmAnalyses.FirstOrDefault(l => l.Id == llmAnalysisId)
            ?? throw new DomainException($"LLM analysis {llmAnalysisId} not found.");

        llmAnalysis.Complete(level, new Confidence(confidence));
        Raise(new TagSuggested(this.Id, new(llmAnalysis.SkillId, level), DateTimeOffset.UtcNow));

        TryAutoFinish();
    }

    public void FailLlmAnalysis(Guid llmAnalysisId, string reason)
    {
        var llmAnalysis = _llmAnalyses.FirstOrDefault(l => l.Id == llmAnalysisId)
            ?? throw new DomainException($"LLM analysis {llmAnalysisId} not found.");

        llmAnalysis.Fail(reason);

        TryAutoFinish();
    }

    private static readonly JsonSerializerOptions TagStateJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public void Replace(IReadOnlyList<TagData> tags)
    {
        if (FinalizedTags is not null)
            throw new DomainException("Tag state has already been recorded for this analysis.");

        if (Processing.State != AnalysisState.Completed)
            throw new DomainException("Cannot record replaced tag state: this analysis hasn't completed.");

        FinalizedTags = JsonSerializer.Serialize(tags, TagStateJsonOptions);
    }

    private void TryAutoFinish()
    {
        if (!_llmAnalyses.All(l => l.State is ProcessState.Complete or ProcessState.Failed))
            return;

        if (_llmAnalyses.Any(l => l.State == ProcessState.Complete))
            Complete();
        else
            Fail("All LLM classification requests failed.");
    }

    public void Cancel()
    {
        Processing = Processing.Cancel();
        Raise(new ResumeAnalysisCancelled(Id, UserId!.Value, DateTimeOffset.UtcNow));
    }

    public void Complete()
    {
        Processing = Processing.Complete();
        Raise(new ResumeAnalysisCompleted(Id, UserId!.Value, _llmAnalyses.Count(l => l.State == ProcessState.Complete), DateTimeOffset.UtcNow));
    }

    public void Fail(string reason)
    {
        Processing = Processing.Fail(reason);
        Raise(new ResumeAnalysisFailed(Id, UserId!.Value, reason, DateTimeOffset.UtcNow));
    }

    /// <summary>
    /// Tags suggested so far by LLM analyses that have completed. Grows as classification
    /// requests come back, so it's safe to call at any point in the analysis lifecycle —
    /// callers that need the *final* set should first check Processing.State == Completed.
    /// </summary>
    public IReadOnlyCollection<SuggestedTag> GetSuggestedTags() =>
        _llmAnalyses
            .Where(l => l.State == ProcessState.Complete)
            .Select(l => new SuggestedTag(l.SkillId, l.PredictedLevel!.Value))
            .ToList()
            .AsReadOnly();

    public void Anonymise() => UserId = null;
}
