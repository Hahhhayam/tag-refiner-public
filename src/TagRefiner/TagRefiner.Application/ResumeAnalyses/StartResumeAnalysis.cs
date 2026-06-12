using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses;

namespace TagRefiner.Application.ResumeAnalyses;

/// <summary>
/// Transitions a queued analysis to Running and creates a NerAnalysis in Initial state.
/// The NerAnalysisInitiated domain event then triggers the dispatch job.
/// </summary>
public record StartResumeAnalysis(Guid AnalysisId) : IRequest<Unit>;

internal sealed class StartResumeAnalysisHandler(
    IResumeAnalysisRepository analyses,
    IUnitOfWork uow)
    : IRequestHandler<StartResumeAnalysis, Unit>
{
    public async Task<Unit> Handle(StartResumeAnalysis req, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(req.AnalysisId, ct)
            ?? throw new NotFoundException(nameof(ResumeAnalysis), req.AnalysisId);

        try
        {
            analysis.Start();
            analysis.InitiateNerAnalysis(analysis.ResumeSnapshot.Text);
            await analyses.UpdateAsync(analysis, ct);
            await uow.SaveChangesAsync(ct); // fires NerAnalysisInitiated → dispatch job
        }
        catch (Exception ex)
        {
            analysis.Fail(ex.Message);
            await analyses.UpdateAsync(analysis, ct);
            await uow.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}
