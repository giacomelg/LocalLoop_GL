using LocalLoop.Web.Models.Enums;

namespace LocalLoop.Web.Models;

public class Signalement
{
    public int Id { get; set; }
    public RaisonSignalement? Raison { get; set; }
    public string? Commentaire { get; set; }
    public DateTime DateSignalement { get; set; }
    public bool Traite { get; set; }

    public CibleSignalement? Cible { get; set; }
    public int CibleId { get; set; }
    public string? Contenu { get; set; }

    public int AuteurId { get; set; }
}
