using HeroForge.Application.Characters;
using Microsoft.EntityFrameworkCore;

namespace HeroForge.Data.Queries;

public class CharacterQueries : ICharacterQueries
{
    private readonly HeroForgeDbContext _context;

    public CharacterQueries(HeroForgeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CharacterReadModel>> ListAsync(ListCharactersQuery query, CancellationToken cancellationToken)
    {
        var characters = _context.Characters.AsNoTracking().AsQueryable();

        if (query.Id is not null)
            characters = characters.Where(e => e.Id == query.Id);

        if (query.Name is not null)
            characters = characters.Where(e => e.Name == query.Name);

        if (query.Race is not null)
            characters = characters.Where(e => e.Race == query.Race);

        if (query.Class is not null)
            characters = characters.Where(e => e.Class == query.Class);

        return await characters
            .Select(e => new CharacterReadModel(
                e.Id,
                e.Name,
                e.Race,
                e.Class,
                e.Health,
                e.Mana,
                e.Damage,
                e.Defense,
                e.Speed,
                e.Level,
                e.Experience))
            .ToListAsync(cancellationToken);
    }
}
