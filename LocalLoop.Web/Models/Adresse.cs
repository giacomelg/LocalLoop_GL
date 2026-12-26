namespace LocalLoop.Web.Models;

public class Adresse
{
    public int Id { get; set; }
    public string Rue { get; set; } = string.Empty;
    public string NumeroDeMaison { get; set; } = string.Empty;
    public string CodePostal { get; set; } = string.Empty;
    public string Ville { get; set; } = string.Empty;
    public string Pays { get; set; } = string.Empty;
}
