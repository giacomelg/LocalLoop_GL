using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[Authorize]
[ApiController]
[Route("api/commandes")]
public class CommandeController : ControllerBase
{
    private readonly CommandeService _service;
    private readonly ConnectionService _connectionService;

    public CommandeController(CommandeService service, ConnectionService connectionService)
    {
        _service = service;
        _connectionService = connectionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCommandesByLocateur()
    {
        return Ok(await _service.GetCommandesByLocateur(_connectionService.GetSessionId()));
    }

    [HttpGet("recues")]
    public async Task<IActionResult> GetCommandesByProprietaire()
    {
        return Ok(await _service.GetCommandesByProprietaire(_connectionService.GetSessionId()));
    }

    [HttpPost]
    public async Task<IActionResult> CreateCommandes([FromBody] List<Commande> commandes)
    {
        var resultat = await _service.CreateCommandes(_connectionService.GetSessionId(), commandes);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }

    [HttpPut("{id:int}/accepter")]
    public async Task<IActionResult> AcceptCommande(int id)
    {
        var resultat = await _service.AcceptCommande(id, _connectionService.GetSessionId());

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }

    [HttpPut("{id:int}/refuser")]
    public async Task<IActionResult> RefuseCommande(int id, [FromBody] Commande commande)
    {
        var resultat = await _service.RefuseCommande(id, _connectionService.GetSessionId(), commande.RaisonRefus);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }

    [HttpPost("payer")]
    public async Task<IActionResult> CreatePaiement()
    {
        var urlRetour = $"{Request.Scheme}://{Request.Host}/paiement";
        var resultat = await _service.CreatePaiement(_connectionService.GetSessionId(), urlRetour);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(new { url = resultat.Valeur });
    }

    [HttpPut("payer/{paiementId}")]
    public async Task<IActionResult> ConfirmPaiement(string paiementId)
    {
        var resultat = await _service.ConfirmPaiement(_connectionService.GetSessionId(), paiementId);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }
}
