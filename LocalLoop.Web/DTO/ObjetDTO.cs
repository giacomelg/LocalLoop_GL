namespace LocalLoop.Web.DTO;

public class ObjetDTO
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Prix { get; set; }
    public int Remise { get; set; }
    public string Dimension { get; set; } = string.Empty;
    public decimal Poids { get; set; }
    public string? Photo { get; set; }
    public DateOnly? DateDebut { get; set; }
    public DateOnly? DateFin { get; set; }

    public bool Actif { get; set; } = true;

    public int CategorieId { get; set; }
    public CategorieDTO? Categorie { get; set; }

    public int ProprietaireId { get; set; }
    public string ProprietaireNom { get; set; } = string.Empty;
}
