using System.Security.Claims;
using LocalLoop.Web.Models;
using LocalLoop.Web.Services.ServiceModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace LocalLoop.Web.Services.ServiceHelper;

public class ConnectionService
{
    private readonly UtilisateurService _utilisateurService;
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly PasswordHasher<string> _hasher = new();

    public ConnectionService(UtilisateurService utilisateurService, IHttpContextAccessor contextAccessor)
    {
        _utilisateurService = utilisateurService;
        _contextAccessor = contextAccessor;
    }

    public async Task<Resultat<Utilisateur>> Login(Utilisateur utilisateur)
    {
        var erreur = ValidationLogin(utilisateur);
        if (erreur is not null)
            return Resultat<Utilisateur>.Echec(erreur.Message, erreur.Champ);

        var compte = await _utilisateurService.GetUserByEmail(utilisateur.Email);

        if (compte is null || !CheckPassword(compte, utilisateur.MotDePasse!))
            return Resultat<Utilisateur>.Echec("Email ou mot de passe incorrect.");

        if (!compte.Actif)
            return Resultat<Utilisateur>.Echec("Ce compte est desactive.");

        return Resultat<Utilisateur>.Ok(compte);
    }

    public async Task OpenSession(Utilisateur utilisateur)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
            new(ClaimTypes.Name, utilisateur.NomComplet),
            new(ClaimTypes.Role, utilisateur.Role.ToString())
        };

        var identite = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await _contextAccessor.HttpContext!.SignInAsync(new ClaimsPrincipal(identite));
    }

    public async Task CloseSession()
    {
        await _contextAccessor.HttpContext!.SignOutAsync();
    }

    public int GetSessionId()
    {
        return int.Parse(_contextAccessor.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public bool IsModerateur()
    {
        var utilisateur = _contextAccessor.HttpContext!.User;
        return utilisateur.IsInRole("Admin") || utilisateur.IsInRole("Moderateur");
    }

    private bool CheckPassword(Utilisateur utilisateur, string motDePasse)
    {
        var resultat = _hasher.VerifyHashedPassword(utilisateur.Email, utilisateur.MotDePasseHash, motDePasse);
        return resultat != PasswordVerificationResult.Failed;
    }

    private ErreurValidation? ValidationLogin(Utilisateur u)
    {
        if (string.IsNullOrWhiteSpace(u.Email))
            return new ErreurValidation("email", "L'adresse mail est obligatoire.");

        if (string.IsNullOrWhiteSpace(u.MotDePasse))
            return new ErreurValidation("motDePasse", "Le mot de passe est obligatoire.");

        return null;
    }
}
