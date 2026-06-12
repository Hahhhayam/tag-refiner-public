using Microsoft.EntityFrameworkCore;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.ResumeAnalyses;

namespace TagRefiner.Infrastructure.Persistence.Repositories;

internal sealed class ResumeAnalysisRepository(TagRefinerDbContext db) : IResumeAnalysisRepository
{
    public Task<ResumeAnalysis?> GetAsync(Guid id, CancellationToken ct) =>
        db.ResumeAnalyses
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public Task<ResumeAnalysis?> GetLatestAsync(Guid userId, CancellationToken ct) =>
        db.ResumeAnalyses
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Processing.StartedAt)
            .FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyCollection<ResumeAnalysis>> GetByUserAsync(Guid userId, CancellationToken ct)
    {
        var result = await db.ResumeAnalyses
            .Where(r => r.UserId == userId)
            .ToListAsync(ct);

        return result.AsReadOnly();
    }

    public void Add(ResumeAnalysis analysis) =>
        db.ResumeAnalyses.Add(analysis);

    public Task UpdateAsync(ResumeAnalysis analysis, CancellationToken ct)
    {
        db.ResumeAnalyses.Update(analysis);
        return Task.CompletedTask;
    }
}
