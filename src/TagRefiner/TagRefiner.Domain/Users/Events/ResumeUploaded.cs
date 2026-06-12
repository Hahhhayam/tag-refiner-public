using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.Events;

public sealed record ResumeUploaded(
    Guid UserId,
    Guid AnalysisId,
    DateTimeOffset OccurredAt) : IDomainEvent;
