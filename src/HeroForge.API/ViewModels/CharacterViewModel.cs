using HeroForge.Domain.Characters;

namespace HeroForge.API.ViewModels;

public record CharacterViewModel(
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
    int Experience)
{
    public static CharacterViewModel FromDomain(Character character) => new(
        character.GetId(),
        character.GetName(),
        character.GetRace(),
        character.GetClass(),
        character.GetHealth(),
        character.GetMana(),
        character.GetDamage(),
        character.GetDefense(),
        character.GetSpeed(),
        character.GetLevel(),
        character.GetExperience());
}
