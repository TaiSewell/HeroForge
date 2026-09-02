using HeroForge.API.Requests;
using HeroForge.API.ViewModels;
using HeroForge.Application.Characters;
using HeroForge.Domain.Characters;
using HeroForge.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HeroForge.API.Controllers;

[ApiController]
[Route("api/characters")]
public class CharactersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CharactersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<CharacterViewModel>> Create(CreateCharacterRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateCharacterCommand(
            request.Name,
            request.Race,
            request.Class,
            request.Health,
            request.Mana,
            request.Damage,
            request.Defense,
            request.Speed,
            request.Level,
            request.Experience);

        Character character;
        try
        {
            character = await _mediator.Send(command, cancellationToken);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }

        var viewModel = CharacterViewModel.FromDomain(character);
        return CreatedAtAction(nameof(GetById), new { id = viewModel.Id }, viewModel);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CharacterViewModel>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var results = await _mediator.Send(new ListCharactersQuery(Id: id), cancellationToken);
        var result = results.FirstOrDefault();
        if (result is null)
            return NotFound();

        return Ok(CharacterViewModel.FromReadModel(result));
    }
}
