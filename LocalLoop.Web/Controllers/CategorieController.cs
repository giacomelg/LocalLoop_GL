using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[ApiController]
[Route("api/categories")]
public class CategorieController : ControllerBase
{
    private readonly CategorieService _service;

    public CategorieController(CategorieService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        return Ok(await _service.GetCategories());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateCategorie([FromBody] Categorie categorie)
    {
        var resultat = await _service.CreateCategorie(categorie);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategorie(int id)
    {
        var resultat = await _service.DeleteCategorie(id);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return NoContent();
    }
}
