using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Application.ResumeAnalyses.Commands;

/// <summary>
/// Posted by the LLM Python service via the callback endpoint when skill-level classification completes.
/// Records the result on the aggregate; if all LLM analyses are done the aggregate auto-completes
/// and results are applied to the user's profile.
/// </summary>
public record CompleteLlmAnalysis(
    Guid AnalysisId,
    Guid LlmAnalysisId,
    Level PredictedLevel,
    float Confidence) : IRequest<Unit>;

internal sealed class CompleteLlmAnalysisHandler(
    IResumeAnalysisRepository analyses,
    IUserRepository users,
    IUnitOfWork uow)
    : IRequestHandler<CompleteLlmAnalysis, Unit>
{
    public async Task<Unit> Handle(CompleteLlmAnalysis req, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(req.AnalysisId, ct)
            ?? throw new NotFoundException(nameof(ResumeAnalysis), req.AnalysisId);

        // Analysis was cancelled while the LLM service was processing — discard results.
        if (analysis.Processing.State == AnalysisState.Cancelled)
            return Unit.Value;

        try
        {
            analysis.RecordLlmResult(req.LlmAnalysisId, req.PredictedLevel, req.Confidence);

            if (analysis.Processing.State == AnalysisState.Completed)
                await ApplyResultsToUserAsync(analysis, ct);

            await analyses.UpdateAsync(analysis, ct);
            await uow.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            analysis.Fail(ex.Message);
            await analyses.UpdateAsync(analysis, ct);
            await uow.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }

    private async Task ApplyResultsToUserAsync(ResumeAnalysis analysis, CancellationToken ct)
    {
        if (!analysis.UserId.HasValue) return;

        var user = await users.GetAsync(analysis.UserId.Value, ct);
        if (user is null) return;

        var suggested = analysis.GetSuggestedTags();
        user.ApplyAnalysisResults(analysis.Id, suggested);
        await users.UpdateAsync(user, ct);
    }
}
