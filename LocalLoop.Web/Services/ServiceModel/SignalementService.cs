using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Models.Enums;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;

namespace LocalLoop.Web.Services.ServiceModel;

public class SignalementService
{
    private readonly ISignalementRepository _repository;
    private readonly ObjetService _objetService;
    private readonly EvaluationService _evaluationService;
    private readonly EvaluationProprietaireService _evaluationProprietaireService;

    public SignalementService(
        ISignalementRepository repository,
        ObjetService objetService,
        EvaluationService evaluationService,
        EvaluationProprietaireService evaluationProprietaireService)
    {
        _repository = repository;
        _objetService = objetService;
        _evaluationService = evaluationService;
        _evaluationProprietaireService = evaluationProprietaireService;
    }

    public async Task<List<Signalement>> GetSignalements()
    {
        var signalements = (await _repository.GetSignalements()).Select(ParseTo).ToList();

        foreach (var signalement in signalements)
            signalement.Contenu = await GetContenu(signalement);

        return signalements;
    }

    public async Task CloseSignalement(int id)
    {
        await _repository.CloseSignalement(id);
    }

    public async Task<Resultat<Signalement>> CreateSignalement(int auteurId, Signalement signalement)
    {
        var erreur = ValidationSignalement(signalement);
        if (erreur is not null)
            return Resultat<Signalement>.Echec(erreur.Message, erreur.Champ);

        if (await GetContenu(signalement) is null)
            return Resultat<Signalement>.Echec("Ce contenu n'existe plus.");

        signalement.AuteurId = auteurId;
        var dto = ParseTo(signalement);

        if (await _repository.IsSignale(auteurId, dto.Cible, dto.CibleId))
            return Resultat<Signalement>.Echec("Vous avez déjà signalé ce contenu.");

        signalement.Id = await _repository.CreateSignalement(dto);

        return Resultat<Signalement>.Ok(signalement);
    }

    private async Task<string?> GetContenu(Signalement s)
    {
        return s.Cible switch
        {
            CibleSignalement.Objet => (await _objetService.GetObjet(s.CibleId))?.Nom,
            CibleSignalement.Evaluation => GetTexte(await _evaluationService.GetEvaluation(s.CibleId)),
            CibleSignalement.EvaluationProprietaire => GetTexte(await _evaluationProprietaireService.GetEvaluation(s.CibleId)),
            _ => null
        };
    }

    private string? GetTexte(Evaluation? e)
    {
        return e is null ? null : $"{e.AuteurNom} ({e.NoteObjet}/5) : {e.CommentaireObjet}";
    }

    private string? GetTexte(EvaluationProprietaire? e)
    {
        return e is null ? null : $"{e.AuteurNom} ({e.NoteProprietaire}/5) : {e.CommentaireProprietaire}";
    }

    private ErreurValidation? ValidationSignalement(Signalement s)
    {
        if (s.Raison is null)
            return new ErreurValidation("raison", "Le motif est obligatoire.");

        if (s.Commentaire?.Length > 1000)
            return new ErreurValidation("commentaire", "Le commentaire ne peut pas dépasser 1000 caractères.");

        return null;
    }

    private SignalementDTO ParseTo(Signalement s)
    {
        return new SignalementDTO
        {
            Raison = s.Raison.ToString()!,
            Commentaire = string.IsNullOrWhiteSpace(s.Commentaire) ? null : s.Commentaire.Trim(),
            Cible = s.Cible.ToString()!,
            CibleId = s.CibleId,
            AuteurId = s.AuteurId
        };
    }

    private Signalement ParseTo(SignalementDTO dto)
    {
        return new Signalement
        {
            Id = dto.Id,
            Raison = Enum.Parse<RaisonSignalement>(dto.Raison),
            Commentaire = dto.Commentaire,
            DateSignalement = dto.DateSignalement,
            Traite = dto.Traite,
            Cible = Enum.Parse<CibleSignalement>(dto.Cible),
            CibleId = dto.CibleId,
            AuteurId = dto.AuteurId
        };
    }
}
