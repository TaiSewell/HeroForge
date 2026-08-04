using HeroForge.API.ViewModels;
using HeroForge.Domain.Characters;
using Microsoft.AspNetCore.Mvc;

namespace HeroForge.API.Controllers;

[ApiController]
[Route("api/characters")]
public class CharactersController : ControllerBase
{
    [HttpGet]
    public ActionResult<CharacterViewModel> Get()
    {
        var character = new Character(
            new CharacterInfo("Arthas", CharacterRace.Human),
            CharacterClass.Warrior,
            new CharacterStats(Health: 100, Mana: 50, Damage: 20, Defense: 10, Speed: 15, Level: 1, Experience: 0));

        var viewModel = CharacterViewModel.FromDomain(character);

        return Ok(viewModel);
    }
}
