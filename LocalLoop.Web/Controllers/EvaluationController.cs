using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceHelper;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

[ApiController]
[Route("api/evaluations")]
public class EvaluationController : ControllerBase
{
    private readonly EvaluationService _service;
    private readonly ConnectionService _connectionService;

    public EvaluationController(EvaluationService service, ConnectionService connectionService)
    {
        _service = service;
        _connectionService = connectionService;
    }

    [HttpGet("{objetId:int}")]
    public async Task<IActionResult> GetEvaluationsByObjet(int objetId)
    {
        return Ok(await _service.GetEvaluationsByObjet(objetId));
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateEvaluation([FromBody] Evaluation evaluation)
    {
        var resultat = await _service.CreateEvaluation(_connectionService.GetSessionId(), evaluation);

        if (!resultat.Succes)
            return BadRequest(new { champ = resultat.Champ, message = resultat.Erreur });

        return Ok(resultat.Valeur);
    }
}
