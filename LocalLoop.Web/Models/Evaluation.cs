namespace LocalLoop.Web.Models;

public class Evaluation
{
    public int Id { get; set; }
    public int NoteObjet { get; set; }
    public string? CommentaireObjet { get; set; }
    public DateTime DateEvaluation { get; set; }

    public int ObjetId { get; set; }
    public int CommandeId { get; set; }

    public int AuteurId { get; set; }
    public string AuteurNom { get; set; } = string.Empty;
}
