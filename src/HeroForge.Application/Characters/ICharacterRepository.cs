using HeroForge.Domain.Characters;

namespace HeroForge.Application.Characters;

public interface ICharacterRepository
{
    Task AddAsync(Character character);

    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
}
