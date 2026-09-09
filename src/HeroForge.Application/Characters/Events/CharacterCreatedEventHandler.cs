using HeroForge.Domain.Characters.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace HeroForge.Application.Characters.Events;

public class CharacterCreatedEventHandler : INotificationHandler<CharacterCreatedEvent>
{
    private readonly ILogger<CharacterCreatedEventHandler> _logger;

    public CharacterCreatedEventHandler(ILogger<CharacterCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(CharacterCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Character {CharacterId} ({Name}) was created as a {Race} {Class}.",
            notification.CharacterId,
            notification.Name,
            notification.Race,
            notification.Class);

        return Task.CompletedTask;
    }
}
