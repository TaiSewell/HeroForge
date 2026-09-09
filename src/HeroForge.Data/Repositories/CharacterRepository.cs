using HeroForge.Application.Characters;
using HeroForge.Data.Entities;
using HeroForge.Domain.Characters;
using Microsoft.EntityFrameworkCore;

namespace HeroForge.Data.Repositories;

public class CharacterRepository : ICharacterRepository
{
    private readonly HeroForgeDbContext _context;

    public CharacterRepository(HeroForgeDbContext context)
    {
        _context = context;
    }

    public Task AddAsync(Character character)
    {
        _context.Characters.Add(CharacterEntity.FromDomain(character));
        _context.AddDomainEvents(character.DomainEvents);
        character.ClearDomainEvents();
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken) =>
        _context.Characters.AnyAsync(e => e.Name == name, cancellationToken);
}
