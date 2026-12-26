namespace LocalLoop.Web.DTO;

public class PanierDTO
{
    public int Id { get; set; }
    public DateTime DateAjout { get; set; }
    public int UtilisateurId { get; set; }

    public List<int> ObjetIds { get; set; } = new();
}
