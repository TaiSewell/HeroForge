using HeroForge.Domain.Characters;

namespace HeroForge.Application.Characters;

public interface ICharacterRepository
{
    Task<Character?> GetByIdAsync(Guid id);

    Task AddAsync(Character character);
}
