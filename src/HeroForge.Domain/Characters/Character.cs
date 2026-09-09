using HeroForge.Domain.Characters.Events;
using HeroForge.Domain.Common;
using HeroForge.Domain.Exceptions;

namespace HeroForge.Domain.Characters;

public class Character
{
    public Guid Id { get; }

    private CharacterInfo _info;
    private CharacterStats _stats;
    private readonly CharacterClass _class;
    private readonly List<IDomainEvent> _domainEvents = new();

    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public Character(Guid id, CharacterInfo info, CharacterClass characterClass, CharacterStats stats)
    {
        ValidateName(info.Name);
        ValidateStats(stats);

        Id = id;
        _info = info;
        _class = characterClass;
        _stats = stats;

        _domainEvents.Add(new CharacterCreatedEvent(Id, info.Name, info.Race, characterClass));
    }

    public Character(CharacterInfo info, CharacterClass characterClass, CharacterStats stats)
        : this(Guid.NewGuid(), info, characterClass, stats)
    {
    }

    public void ClearDomainEvents() => _domainEvents.Clear();

    public Guid GetId() => Id;

    public string GetName() => _info.Name;

    public void SetName(string name)
    {
        ValidateName(name);
        _info = _info with { Name = name };
    }

    public CharacterRace GetRace() => _info.Race;

    public void SetRace(CharacterRace race)
    {
        _info = _info with { Race = race };
    }

    public CharacterClass GetClass() => _class;

    public int GetHealth() => _stats.Health;

    public void SetHealth(int value)
    {
        ValidateStat(value, "Health");
        _stats = _stats with { Health = value };
    }

    public int GetMana() => _stats.Mana;

    public void SetMana(int value)
    {
        ValidateStat(value, "Mana");
        _stats = _stats with { Mana = value };
    }

    public int GetDamage() => _stats.Damage;

    public void SetDamage(int value)
    {
        ValidateStat(value, "Damage");
        _stats = _stats with { Damage = value };
    }

    public int GetDefense() => _stats.Defense;

    public void SetDefense(int value)
    {
        ValidateStat(value, "Defense");
        _stats = _stats with { Defense = value };
    }

    public int GetSpeed() => _stats.Speed;

    public void SetSpeed(int value)
    {
        ValidateStat(value, "Speed");
        _stats = _stats with { Speed = value };
    }

    public int GetLevel() => _stats.Level;

    public void SetLevel(int value)
    {
        ValidateStat(value, "Level");
        _stats = _stats with { Level = value };
    }

    public int GetExperience() => _stats.Experience;

    public void SetExperience(int value)
    {
        ValidateStat(value, "Experience");
        _stats = _stats with { Experience = value };
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name cannot be empty.");

        if (name.Length > 50)
            throw new DomainException("Name cannot exceed 50 characters.");

    }

    private static void ValidateStats(CharacterStats stats)
    {
        ValidateStat(stats.Health, "Health");
        ValidateStat(stats.Mana, "Mana");
        ValidateStat(stats.Damage, "Damage");
        ValidateStat(stats.Defense, "Defense");
        ValidateStat(stats.Speed, "Speed");
        ValidateStat(stats.Level, "Level");
        ValidateStat(stats.Experience, "Experience");
    }

    private static void ValidateStat(int value, string statName)
    {
        if (value < 0)
            throw new DomainException($"{statName} cannot be set below zero.");
    }
}
