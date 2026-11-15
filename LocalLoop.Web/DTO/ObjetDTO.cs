namespace LocalLoop.Web.DTO;

/// <summary>
/// Ce qui transite reellement entre l'API et le navigateur.
/// Permet de ne jamais exposer de champ sensible (mot de passe hache, etc.).
/// </summary>
public class ObjetDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Prix { get; set; }
    public string? Photo { get; set; }
    public int CategorieId { get; set; }
}
