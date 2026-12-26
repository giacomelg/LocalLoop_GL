using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;

namespace LocalLoop.Web.Services.ServiceModel;

public class ObjetService
{
    private readonly IObjetRepository _repository;
    private readonly ICommandeRepository _commandeRepository;
    private readonly CategorieService _categorieService;
    private readonly PhotoService _photoService;

    public ObjetService(
        IObjetRepository repository,
        ICommandeRepository commandeRepository,
        CategorieService categorieService,
        PhotoService photoService)
    {
        _repository = repository;
        _commandeRepository = commandeRepository;
        _categorieService = categorieService;
        _photoService = photoService;
    }

    public async Task<Resultat<Objet>> CreateObjet(int proprietaireId, Objet objet, IFormFile? fichier)
    {
        var erreur = await ValidationObjet(objet);
        if (erreur is not null)
            return Resultat<Objet>.Echec(erreur.Message, erreur.Champ);

        var dto = ParseTo(objet);
        dto.ProprietaireId = proprietaireId;
        dto.Photo = null;

        if (fichier is not null)
        {
            var photo = await _photoService.SavePhoto(fichier);
            if (!photo.Succes)
                return Resultat<Objet>.Echec(photo.Erreur!, photo.Champ);

            dto.Photo = photo.Valeur;
        }

        var id = await _repository.CreateObjet(dto);

        return Resultat<Objet>.Ok((await GetObjet(id))!);
    }

    public async Task<Resultat<Objet>> UpdateObjet(int id, int proprietaireId, Objet objet, IFormFile? fichier)
    {
        var erreur = await ValidationObjet(objet);
        if (erreur is not null)
            return Resultat<Objet>.Echec(erreur.Message, erreur.Champ);

        var actuel = await _repository.GetObjet(id);
        if (actuel is null || !actuel.Actif || actuel.ProprietaireId != proprietaireId)
            return Resultat<Objet>.Echec("Objet introuvable.");

        if (await IsReserve(id))
            return Resultat<Objet>.Echec("Cet objet est réservé, il ne peut pas être modifié.");

        var dto = ParseTo(objet);
        dto.Id = id;
        dto.ProprietaireId = proprietaireId;
        dto.Photo = actuel.Photo;

        if (fichier is not null)
        {
            var photo = await _photoService.SavePhoto(fichier);
            if (!photo.Succes)
                return Resultat<Objet>.Echec(photo.Erreur!, photo.Champ);

            dto.Photo = photo.Valeur;
        }

        await _repository.UpdateObjet(dto);

        if (dto.Photo != actuel.Photo)
            _photoService.DeletePhoto(actuel.Photo);

        return Resultat<Objet>.Ok((await GetObjet(id))!);
    }

    public async Task<Resultat<Objet>> DeleteObjet(int id, int utilisateurId, bool estModerateur)
    {
        var objet = await GetObjet(id);
        if (objet is null || !objet.Actif || (objet.ProprietaireId != utilisateurId && !estModerateur))
            return Resultat<Objet>.Echec("Objet introuvable.");

        if (await IsReserve(id))
            return Resultat<Objet>.Echec("Cet objet est réservé, il ne peut pas être supprimé.");

        await _repository.DeleteObjet(id);

        return Resultat<Objet>.Ok(objet);
    }

    public async Task<Objet?> GetObjet(int id)
    {
        var dto = await _repository.GetObjet(id);
        return dto is null ? null : ParseTo(dto);
    }

    public async Task<List<Objet>> GetObjetsByUser(int proprietaireId)
    {
        var dtos = await _repository.GetObjetsByUser(proprietaireId);
        return dtos.Select(ParseTo).ToList();
    }

    public async Task<List<Objet>> SearchObjets(string? nom, int categorieId)
    {
        var dtos = await _repository.SearchObjets(nom?.Trim() ?? string.Empty, categorieId);
        return dtos.Select(ParseTo).ToList();
    }

    private async Task<bool> IsReserve(int id)
    {
        return await _commandeRepository.IsObjetReserve(id, DateOnly.FromDateTime(DateTime.Today), DateOnly.MaxValue);
    }

    private async Task<ErreurValidation?> ValidationObjet(Objet o)
    {
        var erreur = ValidationTexte("nom", o.Nom, 150)
            ?? ValidationTexte("description", o.Description, 1000)
            ?? ValidationTexte("dimension", o.Dimension, 100)
            ?? ValidationNombres(o)
            ?? ValidationDates(o.DateDebut, o.DateFin);

        if (erreur is not null) return erreur;

        return await _categorieService.GetCategorie(o.CategorieId) is null
            ? new ErreurValidation("categorieId", "La catégorie est obligatoire.")
            : null;
    }

    private ErreurValidation? ValidationTexte(string champ, string? valeur, int longueurMax)
    {
        if (string.IsNullOrWhiteSpace(valeur))
            return new ErreurValidation(champ, $"Le champ {champ} est obligatoire.");

        if (valeur.Trim().Length > longueurMax)
            return new ErreurValidation(champ, $"Le champ {champ} ne peut pas dépasser {longueurMax} caractères.");

        return null;
    }

    private ErreurValidation? ValidationNombres(Objet o)
    {
        if (o.Poids <= 0 || o.Poids > 99999)
            return new ErreurValidation("poids", "Le poids doit être compris entre 0 et 99999 kg.");

        if (o.Prix < 0 || o.Prix > 99999)
            return new ErreurValidation("prix", "Le prix doit être compris entre 0 et 99999 euros.");

        if (o.Remise < 0 || o.Remise > 100)
            return new ErreurValidation("remise", "La remise doit être comprise entre 0 et 100 %.");

        return null;
    }

    private ErreurValidation? ValidationDates(DateOnly? debut, DateOnly? fin)
    {
        if (debut is null)
            return new ErreurValidation("dateDebut", "La date de début est obligatoire.");

        if (fin is null)
            return new ErreurValidation("dateFin", "La date de fin est obligatoire.");

        if (fin < debut)
            return new ErreurValidation("dateFin", "La date de fin doit suivre la date de début.");

        return null;
    }

    private ObjetDTO ParseTo(Objet o)
    {
        return new ObjetDTO
        {
            Id = o.Id,
            Nom = o.Nom.Trim(),
            Description = o.Description.Trim(),
            Prix = o.Prix,
            Remise = o.Remise,
            Dimension = o.Dimension.Trim(),
            Poids = o.Poids,
            Photo = o.Photo,
            DateDebut = o.DateDebut,
            DateFin = o.DateFin,
            CategorieId = o.CategorieId,
            ProprietaireId = o.ProprietaireId
        };
    }

    private Objet ParseTo(ObjetDTO dto)
    {
        return new Objet
        {
            Id = dto.Id,
            Nom = dto.Nom,
            Description = dto.Description,
            Prix = dto.Prix,
            Remise = dto.Remise,
            Dimension = dto.Dimension,
            Poids = dto.Poids,
            Photo = dto.Photo,
            DateDebut = dto.DateDebut,
            DateFin = dto.DateFin,
            Actif = dto.Actif,
            CategorieId = dto.CategorieId,
            Categorie = dto.Categorie is null ? null : new Categorie
            {
                Id = dto.Categorie.Id,
                Nom = dto.Categorie.Nom
            },
            ProprietaireId = dto.ProprietaireId,
            ProprietaireNom = dto.ProprietaireNom
        };
    }
}
