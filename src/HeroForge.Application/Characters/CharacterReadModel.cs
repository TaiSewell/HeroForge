using HeroForge.Domain.Characters;

namespace HeroForge.Application.Characters;

public record CharacterReadModel(
    Guid Id,
    string Name,
    CharacterRace Race,
    CharacterClass Class,
    int Health,
    int Mana,
    int Damage,
    int Defense,
    int Speed,
    int Level,
    int Experience);
