using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[ApiController]
[Route("api/evaluations-proprietaires")]
public class EvaluationProprietaireController : ControllerBase
{
    private readonly EvaluationProprietaireService _service;
    private readonly ConnectionService _connectionService;

    public EvaluationProprietaireController(EvaluationProprietaireService service, ConnectionService connectionService)
    {
        _service = service;
        _connectionService = connectionService;
    }

    [HttpGet("{proprietaireId:int}")]
    public async Task<IActionResult> GetEvaluationsByProprietaire(int proprietaireId)
    {
        return Ok(await _service.GetEvaluationsByProprietaire(proprietaireId));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateEvaluation([FromBody] EvaluationProprietaire evaluation)
    {
        var resultat = await _service.CreateEvaluation(_connectionService.GetSessionId(), evaluation);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }
}
