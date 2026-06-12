using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Application.ResumeAnalyses.Commands;

/// <summary>
/// Posted by the NER Python service via the callback endpoint when it fails to process a resume.
/// Marks the NER analysis as failed; since nothing downstream can proceed without NER results,
/// the parent analysis is failed as well.
/// </summary>
public record FailNerAnalysis(Guid AnalysisId, Guid NerAnalysisId, string Reason) : IRequest<Unit>;

internal sealed class FailNerAnalysisHandler(
    IResumeAnalysisRepository analyses,
    IUnitOfWork uow)
    : IRequestHandler<FailNerAnalysis, Unit>
{
    public async Task<Unit> Handle(FailNerAnalysis req, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(req.AnalysisId, ct)
            ?? throw new NotFoundException(nameof(ResumeAnalysis), req.AnalysisId);

        // Analysis was cancelled while the NER service was processing — nothing left to fail.
        if (analysis.Processing.State == AnalysisState.Cancelled)
            return Unit.Value;

        analysis.FailNerAnalysis(req.NerAnalysisId, req.Reason);
        await analyses.UpdateAsync(analysis, ct);
        await uow.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
