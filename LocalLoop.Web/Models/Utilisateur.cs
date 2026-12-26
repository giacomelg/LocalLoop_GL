using System.Text.Json.Serialization;
using LocalLoop.Web.Models.Enums;

namespace LocalLoop.Web.Models;

public class Utilisateur
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateOnly? DateDeNaissance { get; set; }
    public string Langue { get; set; } = "fr";
    public RoleUtilisateur Role { get; set; } = RoleUtilisateur.Utilisateur;
    public bool Actif { get; set; } = true;
    public DateTime DateInscription { get; set; }

    public Adresse? Adresse { get; set; }

    [JsonIgnore]
    public string MotDePasseHash { get; set; } = string.Empty;

    public string? MotDePasse { get; set; }
    public string? ConfirmationMotDePasse { get; set; }
    public bool ConditionsAcceptees { get; set; }

    public string NomComplet => $"{Prenom} {Nom}";
}
