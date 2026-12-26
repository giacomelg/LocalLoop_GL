namespace LocalLoop.Web.DTO;

public class SignalementDTO
{
    public int Id { get; set; }
    public string Raison { get; set; } = string.Empty;
    public string? Commentaire { get; set; }
    public DateTime DateSignalement { get; set; }
    public bool Traite { get; set; }

    public string Cible { get; set; } = string.Empty;
    public int CibleId { get; set; }

    public int AuteurId { get; set; }
}
