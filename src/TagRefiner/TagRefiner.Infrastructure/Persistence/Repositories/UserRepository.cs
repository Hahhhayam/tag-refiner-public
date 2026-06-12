using Microsoft.EntityFrameworkCore;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(TagRefinerDbContext db) : IUserRepository
{
    public Task<User?> GetAsync(Guid id, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(Email email, CancellationToken ct) =>
        db.Users.FirstOrDefaultAsync(u => u.Email.Value == email.Value, ct);

    public Task<bool> EmailExistsAsync(Email email, CancellationToken ct) =>
        db.Users.AnyAsync(u => u.Email.Value == email.Value, ct);

    public async Task AddAsync(User user, CancellationToken ct) =>
        await db.Users.AddAsync(user, ct);

    public Task UpdateAsync(User user, CancellationToken ct)
    {
        db.Users.Update(user);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var user = await db.Users.FindAsync([id], ct);
        if (user is not null)
            db.Users.Remove(user);
    }

    public async Task<IReadOnlyList<User>> SearchBySkillsAsync(
        IReadOnlyList<SkillLevelFilter> filters,
        CancellationToken ct)
    {
        var query = db.Users.AsQueryable();

        foreach (var filter in filters)
        {
            var skillId = filter.SkillId;

            //TODO: Change enum storing to int 
            var minLevels = Enum.GetValues<Level>()
                .Where(l => l >= filter.MinLevel)
                .ToList();

            query = query.Where(u =>
                u.Profile.Tags.Any(t =>
                    t.SkillId == skillId &&
                    minLevels.Contains(t.Level)));
        }

        return await query.ToListAsync(ct);
    }
}
