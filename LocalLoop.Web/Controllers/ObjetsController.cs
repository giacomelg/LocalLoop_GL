using LocalLoop.Web.DataServices;
using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace LocalLoop.Web.Controllers;

/// <summary>
/// COUCHE 4 du schema : expose l'API appelee par APIClient_Objets.js.
/// Ne contient aucune requete SQL : il delegue au DS_.
/// </summary>
[ApiController]
[Route("api/objets")]
public class ObjetsController : ControllerBase
{
    private readonly ObjetRepository _ObjetRepository;

    public ObjetsController(ObjetRepository dsObjet)
    {
        _ObjetRepository = dsObjet;
    }

    /// <summary>GET /api/objets?categorie=3</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<ObjetDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByCat([FromQuery] int? categorie)
    {
        var objets = await _ObjetRepository.GetByCat(categorie);
        return Ok(objets.Select(VersDTO).ToList());
    }

    /// <summary>GET /api/objets/12</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ObjetDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var objet = await _ObjetRepository.GetById(id);
        if (objet is null) return NotFound();
        return Ok(VersDTO(objet));
    }

    /// <summary>POST /api/objets</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ObjetDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ObjetDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nom))
            return BadRequest("Le nom de l'objet est obligatoire.");

        var objet = new Objet
        {
            Nom = dto.Nom,
            Description = dto.Description,
            Prix = dto.Prix,
            Photo = dto.Photo,
            CategorieId = dto.CategorieId,
            ProprietaireId = 1 // TODO : reprendre l'id du user authentifie
        };

        var id = await _ObjetRepository.Create(objet);
        dto.Id = id;

        return CreatedAtAction(nameof(GetById), new { id }, dto);
    }

    // TODO : PUT /api/objets/{id}
    // TODO : DELETE /api/objets/{id}

    private static ObjetDTO VersDTO(Objet o) => new()
    {
        Id = o.Id,
        Nom = o.Nom,
        Description = o.Description,
        Prix = o.Prix,
        Photo = o.Photo,
        CategorieId = o.CategorieId
    };
}
