namespace LocalLoop.Web.Models;

/// <summary>
/// Entite Objet, telle qu'elle existe en base de donnees.
/// Cette classe ne sort jamais de l'application : les controleurs
/// renvoient des DTO (voir le dossier DTO).
/// </summary>
public class Objet
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Prix { get; set; }
    public decimal? Caution { get; set; }
    public string? Dimension { get; set; }
    public decimal? Poids { get; set; }
    public string? Photo { get; set; }
    public bool Actif { get; set; } = true;
    public int CategorieId { get; set; }
    public int ProprietaireId { get; set; }
}
