using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/signalements")]
public class SignalementController : ControllerBase
{
    private readonly SignalementService _service;
    private readonly ConnectionService _connectionService;

    public SignalementController(SignalementService service, ConnectionService connectionService)
    {
        _service = service;
        _connectionService = connectionService;
    }

    [Authorize(Roles = "Admin,Moderateur")]
    [HttpGet]
    public async Task<IActionResult> GetSignalements()
    {
        return Ok(await _service.GetSignalements());
    }

    [Authorize(Roles = "Admin,Moderateur")]
    [HttpPut("{id:int}/traiter")]
    public async Task<IActionResult> CloseSignalement(int id)
    {
        await _service.CloseSignalement(id);
        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> CreateSignalement([FromBody] Signalement signalement)
    {
        var resultat = await _service.CreateSignalement(_connectionService.GetSessionId(), signalement);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }
}
