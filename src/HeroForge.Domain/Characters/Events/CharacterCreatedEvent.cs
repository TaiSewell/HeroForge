using HeroForge.Domain.Common;

namespace HeroForge.Domain.Characters.Events;

public record CharacterCreatedEvent(
    Guid CharacterId,
    string Name,
    CharacterRace Race,
    CharacterClass Class) : IDomainEvent
{
    public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
}
