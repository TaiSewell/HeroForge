using HeroForge.Domain.Characters;
using MediatR;

namespace HeroForge.Application.Characters;

public class CreateCharacterCommandHandler : IRequestHandler<CreateCharacterCommand, Character>
{
    private readonly ICharacterRepository _characterRepository;

    public CreateCharacterCommandHandler(ICharacterRepository characterRepository)
    {
        _characterRepository = characterRepository;
    }

    public async Task<Character> Handle(CreateCharacterCommand command, CancellationToken cancellationToken)
    {
        var character = new Character(
            new CharacterInfo(command.Name, command.Race),
            command.Class,
            new CharacterStats(
                command.Health,
                command.Mana,
                command.Damage,
                command.Defense,
                command.Speed,
                command.Level,
                command.Experience));

        await _characterRepository.AddAsync(character);

        return character;
    }
}
