using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Models.Enums;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;

namespace LocalLoop.Web.Services.ServiceModel;

public class EvaluationService
{
    private readonly IEvaluationRepository _repository;
    private readonly CommandeService _commandeService;

    public EvaluationService(IEvaluationRepository repository, CommandeService commandeService)
    {
        _repository = repository;
        _commandeService = commandeService;
    }

    public async Task<Resultat<Evaluation>> CreateEvaluation(int auteurId, Evaluation evaluation)
    {
        var erreur = ValidationEvaluation(evaluation);
        if (erreur is not null)
            return Resultat<Evaluation>.Echec(erreur.Message, erreur.Champ);

        var commande = await _commandeService.GetCommande(evaluation.CommandeId);
        if (commande is null || commande.LocateurId != auteurId)
            return Resultat<Evaluation>.Echec("Réservation introuvable.");

        if (commande.Statut != StatutCommande.Terminee)
            return Resultat<Evaluation>.Echec("Vous pourrez évaluer une fois la réservation terminée.");

        if (await _repository.IsEvaluee(commande.Id, auteurId))
            return Resultat<Evaluation>.Echec("Vous avez déjà fait cette évaluation.");

        evaluation.AuteurId = auteurId;
        evaluation.ObjetId = commande.ObjetId;

        var id = await _repository.CreateEvaluation(ParseTo(evaluation));

        return Resultat<Evaluation>.Ok((await GetEvaluation(id))!);
    }

    public async Task<Evaluation?> GetEvaluation(int id)
    {
        var dto = await _repository.GetEvaluation(id);
        return dto is null ? null : ParseTo(dto);
    }

    public async Task<List<Evaluation>> GetEvaluationsByObjet(int objetId)
    {
        var dtos = await _repository.GetEvaluationsByObjet(objetId);
        return dtos.Select(ParseTo).ToList();
    }

    private ErreurValidation? ValidationEvaluation(Evaluation e)
    {
        if (e.NoteObjet < 1 || e.NoteObjet > 5)
            return new ErreurValidation("note", "La note est obligatoire, de 1 à 5.");

        if (e.CommentaireObjet?.Length > 1000)
            return new ErreurValidation("commentaire", "Le commentaire ne peut pas dépasser 1000 caractères.");

        return null;
    }

    private EvaluationDTO ParseTo(Evaluation e)
    {
        return new EvaluationDTO
        {
            Id = e.Id,
            NoteObjet = e.NoteObjet,
            CommentaireObjet = string.IsNullOrWhiteSpace(e.CommentaireObjet) ? null : e.CommentaireObjet.Trim(),
            DateEvaluation = e.DateEvaluation,
            ObjetId = e.ObjetId,
            CommandeId = e.CommandeId,
            AuteurId = e.AuteurId,
            AuteurNom = e.AuteurNom
        };
    }

    private Evaluation ParseTo(EvaluationDTO dto)
    {
        return new Evaluation
        {
            Id = dto.Id,
            NoteObjet = dto.NoteObjet,
            CommentaireObjet = dto.CommentaireObjet,
            DateEvaluation = dto.DateEvaluation,
            ObjetId = dto.ObjetId,
            CommandeId = dto.CommandeId,
            AuteurId = dto.AuteurId,
            AuteurNom = dto.AuteurNom
        };
    }
}
