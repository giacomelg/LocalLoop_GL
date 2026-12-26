namespace LocalLoop.Web.DTO;

public class EvaluationProprietaireDTO
{
    public int Id { get; set; }
    public int NoteProprietaire { get; set; }
    public string? CommentaireProprietaire { get; set; }
    public DateTime DateEvaluation { get; set; }

    public int ProprietaireId { get; set; }
    public int CommandeId { get; set; }

    public int AuteurId { get; set; }
    public string AuteurNom { get; set; } = string.Empty;
}
