using System.Text.RegularExpressions;
using LocalLoop.Web.DTO;
using LocalLoop.Web.Models;
using LocalLoop.Web.Models.Enums;
using LocalLoop.Web.Repositories.Interface;
using LocalLoop.Web.Services.ServiceHelper;
using Microsoft.AspNetCore.Identity;

namespace LocalLoop.Web.Services.ServiceModel;

public class UtilisateurService
{
    private readonly IUtilisateurRepository _repository;
    private readonly PasswordHasher<string> _hasher = new();
    private readonly Regex _regexEmail = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

    public UtilisateurService(IUtilisateurRepository repository)
    {
        _repository = repository;
    }

    public async Task<Resultat<Utilisateur>> CreateUser(Utilisateur utilisateur)
    {
        var erreur = ValidationUser(utilisateur)
            ?? ValidationConditions(utilisateur.ConditionsAcceptees)
            ?? ValidationPassword(utilisateur.MotDePasse, utilisateur.ConfirmationMotDePasse);

        if (erreur is not null)
            return Resultat<Utilisateur>.Echec(erreur.Message, erreur.Champ);

        var email = utilisateur.Email.Trim().ToLowerInvariant();

        if (await _repository.EmailExists(email))
            return Resultat<Utilisateur>.Echec("Cette adresse mail est indisponible.", "email");

        var dto = new UtilisateurDTO
        {
            Email = email,
            MotDePasseHash = _hasher.HashPassword(email, utilisateur.MotDePasse!),
            Nom = utilisateur.Nom.Trim(),
            Prenom = utilisateur.Prenom.Trim(),
            DateDeNaissance = utilisateur.DateDeNaissance,
            Langue = string.IsNullOrWhiteSpace(utilisateur.Langue) ? "fr" : utilisateur.Langue,
            Role = RoleUtilisateur.Utilisateur.ToString(),
            Actif = true,
            DateInscription = DateTime.UtcNow,
            Adresse = ParseTo(utilisateur.Adresse)
        };

        dto.Id = await _repository.CreateUser(dto);

        var cree = await _repository.GetUser(dto.Id) ?? dto;

        return Resultat<Utilisateur>.Ok(ParseTo(cree));
    }

    public async Task<Resultat<Utilisateur>> UpdateUser(int id, Utilisateur utilisateur)
    {
        var erreur = ValidationUser(utilisateur);
        if (erreur is not null)
            return Resultat<Utilisateur>.Echec(erreur.Message, erreur.Champ);

        var dto = await _repository.GetUser(id);
        if (dto is null)
            return Resultat<Utilisateur>.Echec("Utilisateur introuvable.");

        var email = utilisateur.Email.Trim().ToLowerInvariant();

        if (email != dto.Email && await _repository.EmailExists(email))
            return Resultat<Utilisateur>.Echec("Cette adresse mail est indisponible.", "email");

        dto.Email = email;
        dto.Nom = utilisateur.Nom.Trim();
        dto.Prenom = utilisateur.Prenom.Trim();
        dto.DateDeNaissance = utilisateur.DateDeNaissance;
        dto.Langue = string.IsNullOrWhiteSpace(utilisateur.Langue) ? "fr" : utilisateur.Langue;
        dto.Adresse = ParseTo(utilisateur.Adresse);

        await _repository.UpdateUser(dto);

        return Resultat<Utilisateur>.Ok(ParseTo(dto));
    }

    public async Task<Utilisateur?> GetUser(int id)
    {
        var dto = await _repository.GetUser(id);
        return dto is null ? null : ParseTo(dto);
    }

    public async Task<Utilisateur?> GetUserByEmail(string email)
    {
        var dto = await _repository.GetUserByEmail(email.Trim().ToLowerInvariant());
        return dto is null ? null : ParseTo(dto);
    }

    private ErreurValidation? ValidationUser(Utilisateur u)
    {
        if (string.IsNullOrWhiteSpace(u.Email))
            return new ErreurValidation("email", "L'adresse mail est obligatoire.");

        if (!ValidationEmail(u.Email))
            return new ErreurValidation("email", "Le format de l'adresse mail est incorrect.");

        if (string.IsNullOrWhiteSpace(u.Nom))
            return new ErreurValidation("nom", "Le nom est obligatoire.");

        if (string.IsNullOrWhiteSpace(u.Prenom))
            return new ErreurValidation("prenom", "Le prenom est obligatoire.");

        return ValidationAdresse(u.Adresse);
    }

    private ErreurValidation? ValidationAdresse(Adresse? a)
    {
        if (a is null) return null;

        var champs = new[] { a.Rue, a.NumeroDeMaison, a.CodePostal, a.Ville, a.Pays };

        return champs.Any(string.IsNullOrWhiteSpace)
            ? new ErreurValidation("adresse", "L'adresse doit etre complete.")
            : null;
    }

    private ErreurValidation? ValidationConditions(bool acceptees)
    {
        return acceptees
            ? null
            : new ErreurValidation("conditionsAcceptees", "Vous devez accepter les conditions generales.");
    }

    private bool ValidationEmail(string email)
    {
        return _regexEmail.IsMatch(email.Trim());
    }

    private ErreurValidation? ValidationPassword(string? motDePasse, string? confirmation)
    {
        if (string.IsNullOrWhiteSpace(motDePasse))
            return new ErreurValidation("motDePasse", "Le mot de passe est obligatoire.");

        if (motDePasse.Length < 12)
            return new ErreurValidation("motDePasse",
                "Le mot de passe doit comporter au moins 12 caracteres.");

        if (motDePasse != confirmation)
            return new ErreurValidation("confirmationMotDePasse",
                "Le mot de passe et sa confirmation sont differents.");

        return null;
    }

    private AdresseDTO? ParseTo(Adresse? a)
    {
        return a is null ? null : new AdresseDTO
        {
            Rue = a.Rue.Trim(),
            NumeroDeMaison = a.NumeroDeMaison.Trim(),
            CodePostal = a.CodePostal.Trim(),
            Ville = a.Ville.Trim(),
            Pays = a.Pays.Trim()
        };
    }

    private Adresse? ParseTo(AdresseDTO? dto)
    {
        return dto is null ? null : new Adresse
        {
            Id = dto.Id,
            Rue = dto.Rue,
            NumeroDeMaison = dto.NumeroDeMaison,
            CodePostal = dto.CodePostal,
            Ville = dto.Ville,
            Pays = dto.Pays
        };
    }

    private Utilisateur ParseTo(UtilisateurDTO dto)
    {
        return new Utilisateur
        {
            Id = dto.Id,
            Email = dto.Email,
            MotDePasseHash = dto.MotDePasseHash,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            DateDeNaissance = dto.DateDeNaissance,
            Langue = dto.Langue,
            Role = Enum.TryParse<RoleUtilisateur>(dto.Role, true, out var r)
                       ? r
                       : RoleUtilisateur.Utilisateur,
            Actif = dto.Actif,
            DateInscription = dto.DateInscription,
            Adresse = ParseTo(dto.Adresse)
        };
    }
}
