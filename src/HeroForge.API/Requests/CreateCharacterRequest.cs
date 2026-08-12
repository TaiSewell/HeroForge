using HeroForge.Domain.Characters;

namespace HeroForge.API.Requests;

public record CreateCharacterRequest(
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
