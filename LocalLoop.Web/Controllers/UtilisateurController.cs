using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[ApiController]
[Route("api/utilisateurs")]
public class UtilisateurController : ControllerBase
{
    private readonly UtilisateurService _service;
    private readonly ConnectionService _connectionService;

    public UtilisateurController(UtilisateurService service, ConnectionService connectionService)
    {
        _service = service;
        _connectionService = connectionService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] Utilisateur utilisateur)
    {
        var resultat = await _service.CreateUser(utilisateur);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Created("/api/utilisateurs/me", resultat.Valeur);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] Utilisateur utilisateur)
    {
        var resultat = await _connectionService.Login(utilisateur);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        await _connectionService.OpenSession(resultat.Valeur!);
        return Ok(resultat.Valeur);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _connectionService.CloseSession();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetUser()
    {
        var utilisateur = await _service.GetUser(_connectionService.GetSessionId());
        if (utilisateur is null) return NotFound();

        return Ok(utilisateur);
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateUser([FromBody] Utilisateur utilisateur)
    {
        var resultat = await _service.UpdateUser(_connectionService.GetSessionId(), utilisateur);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        await _connectionService.OpenSession(resultat.Valeur!);
        return Ok(resultat.Valeur);
    }
}
