using LocalLoop.Web.Models.Enums;

namespace LocalLoop.Web.Models;

public class Commande
{
    public int Id { get; set; }
    public DateOnly? DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }
    public decimal Montant { get; set; }
    public string? Paiement { get; set; }
    public StatutCommande Statut { get; set; }
    public string? RaisonRefus { get; set; }

    public int ObjetId { get; set; }
    public Objet? Objet { get; set; }

    public int LocateurId { get; set; }
    public string LocateurNom { get; set; } = string.Empty;
}
