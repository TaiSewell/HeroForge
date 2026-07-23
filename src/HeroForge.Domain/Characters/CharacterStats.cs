namespace HeroForge.Domain.Characters;

public record CharacterStats(
    int Health,
    int Mana,
    int Damage,
    int Defense,
    int Speed,
    int Level,
    int Experience);
