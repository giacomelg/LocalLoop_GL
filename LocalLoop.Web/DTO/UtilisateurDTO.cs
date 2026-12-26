namespace LocalLoop.Web.DTO;

public class UtilisateurDTO
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string MotDePasseHash { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateOnly? DateDeNaissance { get; set; }
    public string Langue { get; set; } = "fr";
    public string Role { get; set; } = "Utilisateur";
    public bool Actif { get; set; } = true;
    public DateTime DateInscription { get; set; }

    public int? AdresseId { get; set; }
    public AdresseDTO? Adresse { get; set; }
}
