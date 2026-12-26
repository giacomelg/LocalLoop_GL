using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[ApiController]
[Route("api/objets")]
public class ObjetController : ControllerBase
{
    private readonly ObjetService _service;
    private readonly ConnectionService _connectionService;

    public ObjetController(ObjetService service, ConnectionService connectionService)
    {
        _service = service;
        _connectionService = connectionService;
    }

    [HttpGet]
    public async Task<IActionResult> SearchObjets([FromQuery] string? nom, [FromQuery] int categorieId)
    {
        return Ok(await _service.SearchObjets(nom, categorieId));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetObjet(int id)
    {
        var objet = await _service.GetObjet(id);
        if (objet is null) return NotFound();

        return Ok(objet);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetObjetsByUser()
    {
        return Ok(await _service.GetObjetsByUser(_connectionService.GetSessionId()));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateObjet([FromForm] Objet objet, IFormFile? fichier)
    {
        var resultat = await _service.CreateObjet(_connectionService.GetSessionId(), objet, fichier);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return CreatedAtAction(nameof(GetObjet), new { id = resultat.Valeur!.Id }, resultat.Valeur);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateObjet(int id, [FromForm] Objet objet, IFormFile? fichier)
    {
        var resultat = await _service.UpdateObjet(id, _connectionService.GetSessionId(), objet, fichier);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteObjet(int id)
    {
        var resultat = await _service.DeleteObjet(
            id, _connectionService.GetSessionId(), _connectionService.IsModerateur());

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return NoContent();
    }
}
