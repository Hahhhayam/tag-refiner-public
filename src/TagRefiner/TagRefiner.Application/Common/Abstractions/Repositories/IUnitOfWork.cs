namespace TagRefiner.Application.Common.Abstractions.Repositories;

/// <summary>
/// Implemented by Infrastructure (EF Core DbContext).
/// Handlers call this once at the end of a state-changing operation.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
}
