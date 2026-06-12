using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Application.Common.Abstractions.Repositories;

public sealed record SkillLevelFilter(Guid SkillId, Level MinLevel);

public interface IUserRepository
{
    Task<User?> GetAsync(Guid id, CancellationToken ct);
    Task<User?> GetByEmailAsync(Email email, CancellationToken ct);
    Task<bool> EmailExistsAsync(Email email, CancellationToken ct);
    Task AddAsync(User user, CancellationToken ct);
    Task UpdateAsync(User user, CancellationToken ct);
    // Does NOT remove ResumeAnalysis records — those are anonymised by the caller first.
    Task DeleteAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<User>> SearchBySkillsAsync(IReadOnlyList<SkillLevelFilter> filters, CancellationToken ct);
}
