namespace LocalLoop.Web.DTO;

public class CommandeDTO
{
    public int Id { get; set; }
    public DateOnly DateDebut { get; set; }
    public DateOnly DateFin { get; set; }
    public decimal Montant { get; set; }
    public string? Paiement { get; set; }
    public string Statut { get; set; } = string.Empty;
    public string? RaisonRefus { get; set; }

    public int ObjetId { get; set; }
    public int LocateurId { get; set; }
    public string LocateurNom { get; set; } = string.Empty;
}
