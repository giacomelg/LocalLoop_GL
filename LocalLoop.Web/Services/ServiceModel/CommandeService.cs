using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Models.Enums;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;

namespace LocalLoop.Web.Services.ServiceModel;

public class CommandeService
{
    private readonly ICommandeRepository _repository;
    private readonly PanierService _panierService;
    private readonly ObjetService _objetService;
    private readonly UtilisateurService _utilisateurService;
    private readonly PaypalService _paypalService;
    private readonly MailService _mailService;

    public CommandeService(
        ICommandeRepository repository,
        PanierService panierService,
        ObjetService objetService,
        UtilisateurService utilisateurService,
        PaypalService paypalService,
        MailService mailService)
    {
        _repository = repository;
        _panierService = panierService;
        _objetService = objetService;
        _utilisateurService = utilisateurService;
        _paypalService = paypalService;
        _mailService = mailService;
    }

    public async Task<Commande?> GetCommande(int id)
    {
        var dto = await _repository.GetCommande(id);
        return dto is null ? null : (await ParseTo(new List<CommandeDTO> { dto })).First();
    }

    public async Task<List<Commande>> GetCommandesByLocateur(int locateurId)
    {
        return await ParseTo(await _repository.GetCommandesByLocateur(locateurId));
    }

    public async Task<List<Commande>> GetCommandesByProprietaire(int proprietaireId)
    {
        return await ParseTo(await _repository.GetCommandesByProprietaire(proprietaireId));
    }

    public async Task<Resultat<List<Commande>>> CreateCommandes(int locateurId, List<Commande> commandes)
    {
        if (commandes.Count == 0)
            return Resultat<List<Commande>>.Echec("Votre panier est vide.");

        var panier = await _panierService.GetPanier(locateurId);
        var dtos = new List<CommandeDTO>();

        foreach (var commande in commandes.DistinctBy(c => c.ObjetId))
        {
            var objet = panier.Objets.FirstOrDefault(o => o.Id == commande.ObjetId);
            if (objet is null)
                return Resultat<List<Commande>>.Echec("Cet objet n'est pas dans votre panier.");

            var erreur = await ValidationCommande(commande, objet);
            if (erreur is not null)
                return Resultat<List<Commande>>.Echec(erreur.Message, erreur.Champ);

            commande.Montant = objet.PrixRemise * GetNombreJours(commande);
            commande.LocateurId = locateurId;
            commande.Statut = StatutCommande.EnAttente;
            commande.Objet = objet;
            dtos.Add(ParseTo(commande));
        }

        await _repository.CreateCommandes(dtos);

        foreach (var dto in dtos)
        {
            var objet = panier.Objets.First(o => o.Id == dto.ObjetId);
            await NotifyUser(objet.ProprietaireId, "Nouvelle demande de réservation",
                $"Votre objet « {objet.Nom} » est demandé du {dto.DateDebut:dd/MM/yyyy} au {dto.DateFin:dd/MM/yyyy}.");
        }

        return Resultat<List<Commande>>.Ok(await ParseTo(dtos));
    }

    public async Task<Resultat<Commande>> AcceptCommande(int id, int proprietaireId)
    {
        var commande = await GetCommandeEnAttente(id, proprietaireId);
        if (commande is null)
            return Resultat<Commande>.Echec("Commande introuvable.");

        commande.Statut = commande.Montant > 0 ? StatutCommande.AttentePaiement : StatutCommande.Confirmee;
        await _repository.UpdateCommande(ParseTo(commande));

        var suite = commande.Montant > 0 ? $"Il reste {commande.Montant:0.00} euros à payer." : "Elle est gratuite.";
        await NotifyUser(commande.LocateurId, "Réservation acceptée",
            $"Votre réservation de « {commande.Objet!.Nom} » est acceptée. {suite}");

        if (commande.Statut == StatutCommande.Confirmee)
            await NotifyConfirmation(commande);

        return Resultat<Commande>.Ok(commande);
    }

    public async Task<Resultat<Commande>> RefuseCommande(int id, int proprietaireId, string? raisonRefus)
    {
        if (string.IsNullOrWhiteSpace(raisonRefus))
            return Resultat<Commande>.Echec("La raison du refus est obligatoire.", "raisonRefus");

        if (raisonRefus.Trim().Length > 500)
            return Resultat<Commande>.Echec("La raison ne peut pas dépasser 500 caractères.", "raisonRefus");

        var commande = await GetCommandeEnAttente(id, proprietaireId);
        if (commande is null)
            return Resultat<Commande>.Echec("Commande introuvable.");

        commande.Statut = StatutCommande.Refusee;
        commande.RaisonRefus = raisonRefus.Trim();
        await _repository.UpdateCommande(ParseTo(commande));

        await NotifyUser(commande.LocateurId, "Réservation refusée",
            $"Votre réservation de « {commande.Objet!.Nom} » est refusée : {commande.RaisonRefus}");

        return Resultat<Commande>.Ok(commande);
    }

    public async Task<Resultat<string>> CreatePaiement(int locateurId, string urlRetour)
    {
        var commandes = (await GetCommandesByLocateur(locateurId))
            .Where(c => c.Statut == StatutCommande.AttentePaiement)
            .ToList();

        if (commandes.Count == 0)
            return Resultat<string>.Echec("Aucune réservation à payer.");

        var expirees = commandes.Where(c => c.DateDebut < GetToday()).ToList();
        if (expirees.Count > 0)
        {
            await UpdateStatut(expirees, StatutCommande.Annulee);
            var noms = string.Join(", ", expirees.Select(c => c.Objet!.Nom));
            return Resultat<string>.Echec($"Réservation expirée, retirée du total : {noms}.", "commandes");
        }

        var paiement = await _paypalService.CreatePaiement(commandes, urlRetour);
        if (!paiement.Succes) return paiement;

        foreach (var commande in commandes)
            await _repository.UpdateCommande(ParseTo(commande));

        return paiement;
    }

    public async Task<Resultat<List<Commande>>> ConfirmPaiement(int locateurId, string paiementId)
    {
        var commandes = (await GetCommandesByLocateur(locateurId))
            .Where(c => c.Statut == StatutCommande.AttentePaiement && c.Paiement == paiementId)
            .ToList();

        if (commandes.Count == 0)
            return Resultat<List<Commande>>.Echec("Paiement introuvable.");

        if (!await _paypalService.CapturePaiement(paiementId))
            return Resultat<List<Commande>>.Echec("Le paiement a été refusé. Vos réservations restent en attente de paiement.");

        await UpdateStatut(commandes, StatutCommande.Confirmee);

        foreach (var commande in commandes)
            await NotifyConfirmation(commande);

        return Resultat<List<Commande>>.Ok(commandes);
    }

    private async Task<ErreurValidation?> ValidationCommande(Commande c, Objet objet)
    {
        var champ = $"objet-{objet.Id}";

        if (c.DateDebut is null || c.DateFin is null)
            return new ErreurValidation(champ, "Les deux dates sont obligatoires.");

        if (c.DateFin < c.DateDebut || c.DateDebut < GetToday())
            return new ErreurValidation(champ, "Les dates ne sont pas valides.");

        if (c.DateDebut < objet.DateDebut || c.DateFin > objet.DateFin)
            return new ErreurValidation(champ,
                $"L'objet est disponible du {objet.DateDebut:dd/MM/yyyy} au {objet.DateFin:dd/MM/yyyy}.");

        if (await _repository.IsObjetReserve(objet.Id, c.DateDebut.Value, c.DateFin.Value))
            return new ErreurValidation(champ, "L'objet est déjà réservé à ces dates.");

        return null;
    }

    private async Task<Commande?> GetCommandeEnAttente(int id, int proprietaireId)
    {
        var commande = await GetCommande(id);

        return commande?.Objet!.ProprietaireId == proprietaireId && commande.Statut == StatutCommande.EnAttente
            ? commande
            : null;
    }

    private async Task UpdateStatut(List<Commande> commandes, StatutCommande statut)
    {
        foreach (var commande in commandes)
        {
            commande.Statut = statut;
            await _repository.UpdateCommande(ParseTo(commande));
        }
    }

    private async Task NotifyConfirmation(Commande commande)
    {
        await NotifyUser(commande.Objet!.ProprietaireId, "Réservation confirmée",
            $"La réservation de « {commande.Objet.Nom} » est confirmée. Montant payé : {commande.Montant:0.00} euros.");
    }

    private async Task NotifyUser(int utilisateurId, string sujet, string texte)
    {
        var utilisateur = await _utilisateurService.GetUser(utilisateurId);
        if (utilisateur is not null)
            await _mailService.SendMail(utilisateur.Email, sujet, texte);
    }

    private StatutCommande GetStatut(CommandeDTO dto)
    {
        var statut = Enum.Parse<StatutCommande>(dto.Statut);

        if (statut != StatutCommande.Confirmee || dto.DateDebut > GetToday()) return statut;

        return dto.DateFin < GetToday() ? StatutCommande.Terminee : StatutCommande.EnCours;
    }

    private int GetNombreJours(Commande c)
    {
        return c.DateFin!.Value.DayNumber - c.DateDebut!.Value.DayNumber + 1;
    }

    private DateOnly GetToday()
    {
        return DateOnly.FromDateTime(DateTime.Today);
    }

    private CommandeDTO ParseTo(Commande c)
    {
        return new CommandeDTO
        {
            Id = c.Id,
            DateDebut = c.DateDebut!.Value,
            DateFin = c.DateFin!.Value,
            Montant = c.Montant,
            Paiement = c.Paiement,
            Statut = c.Statut.ToString(),
            RaisonRefus = c.RaisonRefus,
            ObjetId = c.ObjetId,
            LocateurId = c.LocateurId
        };
    }

    private async Task<List<Commande>> ParseTo(List<CommandeDTO> dtos)
    {
        var commandes = new List<Commande>();

        foreach (var dto in dtos)
        {
            commandes.Add(new Commande
            {
                Id = dto.Id,
                DateDebut = dto.DateDebut,
                DateFin = dto.DateFin,
                Montant = dto.Montant,
                Paiement = dto.Paiement,
                Statut = GetStatut(dto),
                RaisonRefus = dto.RaisonRefus,
                ObjetId = dto.ObjetId,
                Objet = await _objetService.GetObjet(dto.ObjetId),
                LocateurId = dto.LocateurId,
                LocateurNom = dto.LocateurNom
            });
        }

        return commandes;
    }
}
