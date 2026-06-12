using MediatR;
using Microsoft.EntityFrameworkCore;
using TagRefiner.Application.Common;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.Skills;
using TagRefiner.Domain.Users;
using TagRefiner.Infrastructure.Auth;

namespace TagRefiner.Infrastructure.Persistence;

public sealed class TagRefinerDbContext(
    DbContextOptions<TagRefinerDbContext> options,
    IPublisher publisher)
    : DbContext(options), IUnitOfWork
{
    private const string CreatedAtProperty = "CreatedAt";
    private const string UpdatedAtProperty = "UpdatedAt";

    public DbSet<User> Users => Set<User>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<ResumeAnalysis> ResumeAnalyses => Set<ResumeAnalysis>();
    public DbSet<NerAnalysis> NerAnalyses => Set<NerAnalysis>();
    public DbSet<LlmAnalysis> LlmAnalyses => Set<LlmAnalysis>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TagRefinerDbContext).Assembly);
        AddAuditTimestampShadowProperties(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        var result = await base.SaveChangesAsync(ct);
        await DispatchDomainEventsAsync(ct);
        return result;
    }

    private static void AddAuditTimestampShadowProperties(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.IsOwned())
                continue;

            var entity = modelBuilder.Entity(entityType.ClrType);

            entity.Property<DateTimeOffset>(CreatedAtProperty)
                .IsRequired()
                .HasDefaultValueSql("SYSDATETIMEOFFSET()");

            entity.Property<DateTimeOffset>(UpdatedAtProperty)
                .IsRequired()
                .HasDefaultValueSql("SYSDATETIMEOFFSET()");
        }
    }

    private async Task DispatchDomainEventsAsync(CancellationToken ct)
    {
        var aggregates = ChangeTracker
            .Entries<AggregateRoot<Guid>>()
            .Where(e => e.Entity.DomainEvents.Count > 0)
            .Select(e => e.Entity)
            .ToList();

        var events = aggregates.SelectMany(a => a.DomainEvents).ToList();

        foreach (var aggregate in aggregates)
            aggregate.ClearEvents();

        foreach (var domainEvent in events)
        {
            var notificationType = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
            var notification = Activator.CreateInstance(notificationType, domainEvent)!;
            await publisher.Publish(notification, ct);
        }
    }
}
