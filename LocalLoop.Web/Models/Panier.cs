namespace LocalLoop.Web.Models;

public class Panier
{
    public int Id { get; set; }
    public DateTime DateAjout { get; set; }
    public int UtilisateurId { get; set; }

    public List<Objet> Objets { get; set; } = new();
}
