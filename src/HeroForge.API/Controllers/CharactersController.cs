using HeroForge.API.Requests;
using HeroForge.API.ViewModels;
using HeroForge.Application.Characters;
using HeroForge.Domain.Characters;
using HeroForge.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace HeroForge.API.Controllers;

[ApiController]
[Route("api/characters")]
public class CharactersController : ControllerBase
{
    private readonly ICharacterRepository _characterRepository;

    public CharactersController(ICharacterRepository characterRepository)
    {
        _characterRepository = characterRepository;
    }

    [HttpPost]
    public async Task<ActionResult<CharacterViewModel>> Create(CreateCharacterRequest request)
    {
        Character character;
        try
        {
            character = new Character(
                new CharacterInfo(request.Name, request.Race),
                request.Class,
                new CharacterStats(
                    request.Health,
                    request.Mana,
                    request.Damage,
                    request.Defense,
                    request.Speed,
                    request.Level,
                    request.Experience));
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }

        await _characterRepository.AddAsync(character);

        var viewModel = CharacterViewModel.FromDomain(character);
        return CreatedAtAction(nameof(GetById), new { id = viewModel.Id }, viewModel);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CharacterViewModel>> GetById(Guid id)
    {
        var character = await _characterRepository.GetByIdAsync(id);
        if (character is null)
            return NotFound();

        return Ok(CharacterViewModel.FromDomain(character));
    }
}
