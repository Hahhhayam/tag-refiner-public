using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TagRefiner.Application.ResumeAnalyses.Commands;
using TagRefiner.Application.Users;

namespace TagRefiner.Api.Controllers;

[ApiController]
[Route("api/profile/resume")]
[Authorize]
public sealed class ResumeController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> UploadResume(
        [FromBody] UploadResume req,
        CancellationToken ct)
    {
        var analysisId = await mediator.Send(req, ct);
        return AcceptedAtAction(nameof(GetAnalysisStatus), new { analysisId }, analysisId);
    }

    [HttpGet("analyses/{analysisId:guid}")]
    public async Task<IActionResult> GetAnalysisStatus(Guid analysisId, CancellationToken ct)
    {
        var result = await mediator.Send(new GetAnalysisStatus(analysisId), ct);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost("analyses/{analysisId:guid}/cancel")]
    public async Task<IActionResult> CancelAnalysis(Guid analysisId, CancellationToken ct)
    {
        await mediator.Send(new CancelResumeAnalysis(analysisId), ct);
        return NoContent();
    }
}

/// <summary>
/// Internal endpoints called by the Python ML services after asynchronous processing.
/// In production these should be secured (e.g. an API-key header or mutual TLS).
/// </summary>
[ApiController]
[Route("api/internal/analyses")]
[AllowAnonymous]
public sealed class AnalysisCallbackController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Called by the NER (skillRecognizer) service after it finishes processing a resume.
    /// Body: { nerAnalysisId, skills: [{skillName, firstLetterPosition}] }
    /// </summary>
    [HttpPost("{analysisId:guid}/ner/complete")]
    public async Task<IActionResult> NerComplete(
        Guid analysisId,
        [FromBody] NerCompleteRequest req,
        CancellationToken ct)
    {
        var command = new CompleteNerAnalysis(
            analysisId,
            req.NerAnalysisId,
            req.Skills.Select(s => new FoundSkillDto(s.SkillName, s.FirstLetterPosition)).ToList());

        await mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>
    /// Called by the NER (skillRecognizer) service when it fails to process a resume.
    /// Body: { nerAnalysisId, reason }
    /// </summary>
    [HttpPost("{analysisId:guid}/ner/fail")]
    public async Task<IActionResult> NerFail(
        Guid analysisId,
        [FromBody] NerFailRequest req,
        CancellationToken ct)
    {
        await mediator.Send(new FailNerAnalysis(analysisId, req.NerAnalysisId, req.Reason), ct);
        return NoContent();
    }

    /// <summary>
    /// Called by the LLM (skillLeveler) service after it classifies one skill.
    /// Body: { predictedLevel, confidence }
    /// </summary>
    [HttpPost("{analysisId:guid}/llm/{llmAnalysisId:guid}/complete")]
    public async Task<IActionResult> LlmComplete(
        Guid analysisId,
        Guid llmAnalysisId,
        [FromBody] LlmCompleteRequest req,
        CancellationToken ct)
    {
        var command = new CompleteLlmAnalysis(
            analysisId,
            llmAnalysisId,
            req.PredictedLevel,
            req.Confidence);

        await mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>
    /// Called by the LLM (skillLeveler) service when it fails to classify a skill.
    /// Body: { reason }
    /// </summary>
    [HttpPost("{analysisId:guid}/llm/{llmAnalysisId:guid}/fail")]
    public async Task<IActionResult> LlmFail(
        Guid analysisId,
        Guid llmAnalysisId,
        [FromBody] LlmFailRequest req,
        CancellationToken ct)
    {
        await mediator.Send(new FailLlmAnalysis(analysisId, llmAnalysisId, req.Reason), ct);
        return NoContent();
    }
}

// ── Request DTOs ────────────────────────────────────────────────────────────

public sealed record NerCompleteRequest(
    Guid NerAnalysisId,
    IReadOnlyList<NerSkillDto> Skills);

public sealed record NerSkillDto(string SkillName, int FirstLetterPosition);

public sealed record NerFailRequest(Guid NerAnalysisId, string Reason);

public sealed record LlmCompleteRequest(
    TagRefiner.Domain.ResumeAnalyses.Enums.Level PredictedLevel,
    float Confidence);

public sealed record LlmFailRequest(string Reason);
