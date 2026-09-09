using MediatR;

namespace HeroForge.Application.Characters;

public class ListCharactersQueryHandler : IRequestHandler<ListCharactersQuery, IReadOnlyList<CharacterReadModel>>
{
    private readonly ICharacterQueries _characterQueries;

    public ListCharactersQueryHandler(ICharacterQueries characterQueries)
    {
        _characterQueries = characterQueries;
    }

    public Task<IReadOnlyList<CharacterReadModel>> Handle(ListCharactersQuery query, CancellationToken cancellationToken)
        => _characterQueries.ListAsync(query, cancellationToken);
}
