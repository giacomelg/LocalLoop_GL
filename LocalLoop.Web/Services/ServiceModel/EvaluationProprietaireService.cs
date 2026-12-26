using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Models.Enums;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;

namespace LocalLoop.Web.Services.ServiceModel;

public class EvaluationProprietaireService
{
    private readonly IEvaluationProprietaireRepository _repository;
    private readonly CommandeService _commandeService;
    private readonly UtilisateurService _utilisateurService;
    private readonly MailService _mailService;

    public EvaluationProprietaireService(
        IEvaluationProprietaireRepository repository,
        CommandeService commandeService,
        UtilisateurService utilisateurService,
        MailService mailService)
    {
        _repository = repository;
        _commandeService = commandeService;
        _utilisateurService = utilisateurService;
        _mailService = mailService;
    }

    public async Task<Resultat<EvaluationProprietaire>> CreateEvaluation(int auteurId, EvaluationProprietaire evaluation)
    {
        var erreur = ValidationEvaluation(evaluation);
        if (erreur is not null)
            return Resultat<EvaluationProprietaire>.Echec(erreur.Message, erreur.Champ);

        var commande = await _commandeService.GetCommande(evaluation.CommandeId);
        if (commande is null || (commande.LocateurId != auteurId && commande.Objet!.ProprietaireId != auteurId))
            return Resultat<EvaluationProprietaire>.Echec("Réservation introuvable.");

        if (commande.Statut != StatutCommande.Terminee)
            return Resultat<EvaluationProprietaire>.Echec("Vous pourrez évaluer une fois la réservation terminée.");

        if (await _repository.IsEvaluee(commande.Id, auteurId))
            return Resultat<EvaluationProprietaire>.Echec("Vous avez déjà fait cette évaluation.");

        evaluation.AuteurId = auteurId;
        evaluation.ProprietaireId = commande.LocateurId == auteurId
            ? commande.Objet!.ProprietaireId
            : commande.LocateurId;

        var id = await _repository.CreateEvaluation(ParseTo(evaluation));

        var evalue = await _utilisateurService.GetUser(evaluation.ProprietaireId);
        if (evalue is not null)
            await _mailService.SendMail(evalue.Email, "Nouvelle évaluation",
                $"Vous avez reçu la note de {evaluation.NoteProprietaire}/5 pour « {commande.Objet!.Nom} ».");

        return Resultat<EvaluationProprietaire>.Ok((await GetEvaluation(id))!);
    }

    public async Task<EvaluationProprietaire?> GetEvaluation(int id)
    {
        var dto = await _repository.GetEvaluation(id);
        return dto is null ? null : ParseTo(dto);
    }

    public async Task<List<EvaluationProprietaire>> GetEvaluationsByProprietaire(int proprietaireId)
    {
        var dtos = await _repository.GetEvaluationsByProprietaire(proprietaireId);
        return dtos.Select(ParseTo).ToList();
    }

    private ErreurValidation? ValidationEvaluation(EvaluationProprietaire e)
    {
        if (e.NoteProprietaire < 1 || e.NoteProprietaire > 5)
            return new ErreurValidation("note", "La note est obligatoire, de 1 à 5.");

        if (e.CommentaireProprietaire?.Length > 1000)
            return new ErreurValidation("commentaire", "Le commentaire ne peut pas dépasser 1000 caractères.");

        return null;
    }

    private EvaluationProprietaireDTO ParseTo(EvaluationProprietaire e)
    {
        return new EvaluationProprietaireDTO
        {
            Id = e.Id,
            NoteProprietaire = e.NoteProprietaire,
            CommentaireProprietaire = string.IsNullOrWhiteSpace(e.CommentaireProprietaire) ? null : e.CommentaireProprietaire.Trim(),
            DateEvaluation = e.DateEvaluation,
            ProprietaireId = e.ProprietaireId,
            CommandeId = e.CommandeId,
            AuteurId = e.AuteurId,
            AuteurNom = e.AuteurNom
        };
    }

    private EvaluationProprietaire ParseTo(EvaluationProprietaireDTO dto)
    {
        return new EvaluationProprietaire
        {
            Id = dto.Id,
            NoteProprietaire = dto.NoteProprietaire,
            CommentaireProprietaire = dto.CommentaireProprietaire,
            DateEvaluation = dto.DateEvaluation,
            ProprietaireId = dto.ProprietaireId,
            CommandeId = dto.CommandeId,
            AuteurId = dto.AuteurId,
            AuteurNom = dto.AuteurNom
        };
    }
}
