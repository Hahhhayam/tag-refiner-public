using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.Events;

public sealed record UserRegistered(
    Guid UserId,
    string Email,
    DateTimeOffset OccurredAt) : IDomainEvent;
