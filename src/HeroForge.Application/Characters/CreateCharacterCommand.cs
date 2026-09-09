using HeroForge.Application.Common;
using HeroForge.Domain.Characters;

namespace HeroForge.Application.Characters;

public record CreateCharacterCommand(
    string Name,
    CharacterRace Race,
    CharacterClass Class,
    int Health,
    int Mana,
    int Damage,
    int Defense,
    int Speed,
    int Level,
    int Experience) : ICommand<Character>;
