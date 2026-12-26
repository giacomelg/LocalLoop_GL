using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/panier")]
public class PanierController : ControllerBase
{
    private readonly PanierService _service;
    private readonly ConnectionService _connectionService;

    public PanierController(PanierService service, ConnectionService connectionService)
    {
        _service = service;
        _connectionService = connectionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPanier()
    {
        return Ok(await _service.GetPanier(_connectionService.GetSessionId()));
    }

    [HttpPost("{objetId:int}")]
    public async Task<IActionResult> AddObjet(int objetId)
    {
        var resultat = await _service.AddObjet(_connectionService.GetSessionId(), objetId);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }

    [HttpDelete("{objetId:int}")]
    public async Task<IActionResult> DeleteObjet(int objetId)
    {
        await _service.DeleteObjet(_connectionService.GetSessionId(), objetId);
        return NoContent();
    }
}
