using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Application.ResumeAnalyses.Commands;

public record CancelResumeAnalysis(Guid AnalysisId) : IRequest<Unit>;

internal sealed class CancelResumeAnalysisHandler(
    ICurrentUser currentUser,
    IResumeAnalysisRepository analyses,
    IUnitOfWork uow)
    : IRequestHandler<CancelResumeAnalysis, Unit>
{
    public async Task<Unit> Handle(CancelResumeAnalysis req, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(req.AnalysisId, ct)
            ?? throw new NotFoundException(nameof(ResumeAnalysis), req.AnalysisId);

        // Do not leak existence of analyses belonging to other users.
        if (analysis.UserId != currentUser.UserId)
            throw new NotFoundException(nameof(ResumeAnalysis), req.AnalysisId);

        // Idempotent — if already in a terminal state, nothing to do.
        if (analysis.Processing.State is AnalysisState.Queued or AnalysisState.Running)
        {
            analysis.Cancel();
            await analyses.UpdateAsync(analysis, ct);
            await uow.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}
