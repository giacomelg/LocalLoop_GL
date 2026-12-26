using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;

namespace LocalLoop.Web.Services.ServiceModel;

public class CategorieService
{
    private readonly ICategorieRepository _repository;

    public CategorieService(ICategorieRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Categorie>> GetCategories()
    {
        var dtos = await _repository.GetCategories();
        return dtos.Select(ParseTo).ToList();
    }

    public async Task<Categorie?> GetCategorie(int id)
    {
        var dto = await _repository.GetCategorie(id);
        return dto is null ? null : ParseTo(dto);
    }

    public async Task<Resultat<Categorie>> CreateCategorie(Categorie categorie)
    {
        var erreur = await ValidationCategorie(categorie);
        if (erreur is not null)
            return Resultat<Categorie>.Echec(erreur.Message, erreur.Champ);

        var dto = ParseTo(categorie);
        dto.Id = await _repository.CreateCategorie(dto);

        return Resultat<Categorie>.Ok(ParseTo(dto));
    }

    public async Task<Resultat<Categorie>> DeleteCategorie(int id)
    {
        var categorie = await GetCategorie(id);
        if (categorie is null)
            return Resultat<Categorie>.Echec("Catégorie introuvable.");

        if (await _repository.IsUtilisee(id))
            return Resultat<Categorie>.Echec("Cette catégorie contient des objets, elle ne peut pas être supprimée.");

        await _repository.DeleteCategorie(id);

        return Resultat<Categorie>.Ok(categorie);
    }

    private async Task<ErreurValidation?> ValidationCategorie(Categorie c)
    {
        if (string.IsNullOrWhiteSpace(c.Nom))
            return new ErreurValidation("nom", "Le nom est obligatoire.");

        if (c.Nom.Trim().Length > 100)
            return new ErreurValidation("nom", "Le nom ne peut pas dépasser 100 caractères.");

        var categories = await _repository.GetCategories();

        return categories.Any(x => string.Equals(x.Nom, c.Nom.Trim(), StringComparison.OrdinalIgnoreCase))
            ? new ErreurValidation("nom", "Cette catégorie existe déjà.")
            : null;
    }

    private CategorieDTO ParseTo(Categorie c)
    {
        return new CategorieDTO
        {
            Id = c.Id,
            Nom = c.Nom.Trim()
        };
    }

    private Categorie ParseTo(CategorieDTO dto)
    {
        return new Categorie
        {
            Id = dto.Id,
            Nom = dto.Nom
        };
    }
}
