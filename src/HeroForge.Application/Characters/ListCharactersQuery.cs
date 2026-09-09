using HeroForge.Domain.Characters;
using MediatR;

namespace HeroForge.Application.Characters;

public record ListCharactersQuery(
    Guid? Id = null,
    string? Name = null,
    CharacterRace? Race = null,
    CharacterClass? Class = null) : IRequest<IReadOnlyList<CharacterReadModel>>;
