using TagRefiner.Domain.ResumeAnalyses;

namespace TagRefiner.Application.Common.Abstractions.Repositories;

public interface IResumeAnalysisRepository
{
    Task<ResumeAnalysis?> GetAsync(Guid id, CancellationToken ct);
    Task<ResumeAnalysis?> GetLatestAsync(Guid userId, CancellationToken ct);
    Task<IReadOnlyCollection<ResumeAnalysis>> GetByUserAsync(Guid userId, CancellationToken ct);
    void Add(ResumeAnalysis analysis);
    Task UpdateAsync(ResumeAnalysis analysis, CancellationToken ct);
}
