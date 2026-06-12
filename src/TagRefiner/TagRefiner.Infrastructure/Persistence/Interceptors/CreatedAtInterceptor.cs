using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace TagRefiner.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Stamps the shadow "CreatedAt" property with the current UTC instant on every
/// entity that's about to be inserted. The column also carries a SYSDATETIMEOFFSET()
/// SQL default (see TagRefinerDbContext.OnModelCreating) so it's never null even for
/// writes that bypass this interceptor — this just keeps the EF-tracked value (and
/// anything read back within the same unit of work) consistent with what lands in
/// the database.
/// </summary>
public sealed class CreatedAtInterceptor : SaveChangesInterceptor
{
    private const string PropertyName = "CreatedAt";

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
            if (entry.State != EntityState.Added)
                continue;

            if (entry.Metadata.FindProperty(PropertyName) is null)
                continue;

            entry.Property(PropertyName).CurrentValue = now;
        }
    }
}
