using HeroForge.Domain.Characters;

namespace HeroForge.Data.Entities;

public class CharacterEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public CharacterRace Race { get; set; }
    public CharacterClass Class { get; set; }
    public int Health { get; set; }
    public int Mana { get; set; }
    public int Damage { get; set; }
    public int Defense { get; set; }
    public int Speed { get; set; }
    public int Level { get; set; }
    public int Experience { get; set; }

    public static CharacterEntity FromDomain(Character character) => new()
    {
        Id = character.GetId(),
        Name = character.GetName(),
        Race = character.GetRace(),
        Class = character.GetClass(),
        Health = character.GetHealth(),
        Mana = character.GetMana(),
        Damage = character.GetDamage(),
        Defense = character.GetDefense(),
        Speed = character.GetSpeed(),
        Level = character.GetLevel(),
        Experience = character.GetExperience()
    };

    public Character ToDomain() => new(
        Id,
        new CharacterInfo(Name, Race),
        Class,
        new CharacterStats(Health, Mana, Damage, Defense, Speed, Level, Experience));
}
