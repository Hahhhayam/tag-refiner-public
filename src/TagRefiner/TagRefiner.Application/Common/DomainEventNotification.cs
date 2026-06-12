using MediatR;
using TagRefiner.Domain.Common;

namespace TagRefiner.Application.Common;

/// <summary>
/// Adapter that wraps any IDomainEvent in an MediatR INotification so that
/// the Domain layer stays free of MediatR references.
///
/// Usage — handler side:
///   class MyHandler : INotificationHandler&lt;DomainEventNotification&lt;MyEvent&gt;&gt;
///
/// Publishing side (TagRefinerDbContext):
///   publisher.Publish(new DomainEventNotification&lt;MyEvent&gt;(myEvent))
/// </summary>
public sealed record DomainEventNotification<TEvent>(TEvent Event)
    : INotification
    where TEvent : IDomainEvent;
