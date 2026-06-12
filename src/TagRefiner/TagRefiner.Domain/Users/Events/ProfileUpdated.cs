using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.Events;

public sealed record ProfileUpdated(
    Guid UserId,
    IReadOnlyCollection<string> ChangedFields,
    DateTimeOffset OccurredAt) : IDomainEvent;
