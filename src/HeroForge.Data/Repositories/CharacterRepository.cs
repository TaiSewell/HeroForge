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

    public async Task<Character?> GetByIdAsync(Guid id)
    {
        var entity = await _context.Characters.FindAsync(id);
        return entity?.ToDomain();
    }

    public async Task AddAsync(Character character)
    {
        _context.Characters.Add(CharacterEntity.FromDomain(character));
        await _context.SaveChangesAsync();
    }
}
