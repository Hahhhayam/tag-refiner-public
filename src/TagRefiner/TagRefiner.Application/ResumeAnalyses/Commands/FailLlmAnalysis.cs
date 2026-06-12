using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Application.ResumeAnalyses.Commands;

/// <summary>
/// Posted by the LLM Python service via the callback endpoint when it fails to classify a skill.
/// Marks that LLM analysis as failed; once every LLM analysis has reached a terminal state the
/// parent analysis auto-finishes (completes if any succeeded, otherwise fails).
/// </summary>
public record FailLlmAnalysis(Guid AnalysisId, Guid LlmAnalysisId, string Reason) : IRequest<Unit>;

internal sealed class FailLlmAnalysisHandler(
    IResumeAnalysisRepository analyses,
    IUnitOfWork uow)
    : IRequestHandler<FailLlmAnalysis, Unit>
{
    public async Task<Unit> Handle(FailLlmAnalysis req, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(req.AnalysisId, ct)
            ?? throw new NotFoundException(nameof(ResumeAnalysis), req.AnalysisId);

        // Analysis was cancelled while the LLM service was processing — nothing left to fail.
        if (analysis.Processing.State == AnalysisState.Cancelled)
            return Unit.Value;

        analysis.FailLlmAnalysis(req.LlmAnalysisId, req.Reason);
        await analyses.UpdateAsync(analysis, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
