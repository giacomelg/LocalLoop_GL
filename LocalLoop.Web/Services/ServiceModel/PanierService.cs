using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;

namespace LocalLoop.Web.Services.ServiceModel;

public class PanierService
{
    private readonly IPanierRepository _repository;
    private readonly ObjetService _objetService;

    public PanierService(IPanierRepository repository, ObjetService objetService)
    {
        _repository = repository;
        _objetService = objetService;
    }

    public async Task<Panier> GetPanier(int utilisateurId)
    {
        var dto = await _repository.GetPanier(utilisateurId);
        return dto is null ? new Panier { UtilisateurId = utilisateurId } : await ParseTo(dto);
    }

    public async Task<Resultat<Panier>> AddObjet(int utilisateurId, int objetId)
    {
        var objet = await _objetService.GetObjet(objetId);
        if (objet is null || !objet.Actif)
            return Resultat<Panier>.Echec("Objet introuvable.");

        if (objet.ProprietaireId == utilisateurId)
            return Resultat<Panier>.Echec("Vous ne pouvez pas réserver votre propre objet.");

        await _repository.AddObjet(utilisateurId, objetId);

        return Resultat<Panier>.Ok(await GetPanier(utilisateurId));
    }

    public async Task DeleteObjet(int utilisateurId, int objetId)
    {
        await _repository.DeleteObjet(utilisateurId, objetId);
    }

    private async Task<Panier> ParseTo(PanierDTO dto)
    {
        var panier = new Panier
        {
            Id = dto.Id,
            DateAjout = dto.DateAjout,
            UtilisateurId = dto.UtilisateurId
        };

        foreach (var objetId in dto.ObjetIds)
            panier.Objets.Add((await _objetService.GetObjet(objetId))!);

        return panier;
    }
}
