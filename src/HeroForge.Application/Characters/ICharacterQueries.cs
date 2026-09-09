namespace HeroForge.Application.Characters;

public interface ICharacterQueries
{
    Task<IReadOnlyList<CharacterReadModel>> ListAsync(ListCharactersQuery query, CancellationToken cancellationToken);
}
