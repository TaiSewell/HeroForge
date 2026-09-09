using MediatR;

namespace HeroForge.Domain.Common;

public interface IDomainEvent : INotification
{
    DateTimeOffset OccurredOn { get; }
}
