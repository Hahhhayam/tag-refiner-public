using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace TagRefiner.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Stamps the shadow "UpdatedAt" property with the current UTC instant whenever an
/// entity is inserted *or* modified, so the column always reflects the last write —
/// equal to CreatedAt right after insert, then advancing on every subsequent change.
/// Pairs with CreatedAtInterceptor; kept as a separate interceptor since the two
/// react to different EntityState sets and stamp different properties.
/// </summary>
public sealed class UpdatedAtInterceptor : SaveChangesInterceptor
{
    private const string PropertyName = "UpdatedAt";

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void Stamp(DbContext? context)
    {
        if (context is null) return;

        var now = DateTimeOffset.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
                continue;

            if (entry.Metadata.FindProperty(PropertyName) is null)
                continue;

            entry.Property(PropertyName).CurrentValue = now;
        }
    }
}
