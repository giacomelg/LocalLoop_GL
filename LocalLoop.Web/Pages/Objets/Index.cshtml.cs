using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LocalLoop.Web.Pages.Objets;

/// <summary>
/// COUCHE 1 du schema (l'equivalent de ton .aspx.cs).
/// Ne sert qu'a preparer ce dont la page a besoin au chargement.
/// Les donnees dynamiques arrivent ensuite via objets.js -> APIClient -> API.
/// </summary>
public class IndexModel : PageModel
{
    public record CategorieVue(int Id, string Nom);

    public List<CategorieVue> Categories { get; private set; } = new();

    public void OnGet()
    {
        // TODO : remplacer par un appel a DS_Categorie
        Categories =
        [
            new CategorieVue(1, "Outillage"),
            new CategorieVue(2, "Materiel de jardinage"),
            new CategorieVue(3, "Equipement de loisirs"),
            new CategorieVue(4, "Appareil menager"),
            new CategorieVue(5, "Materiel evenementiel")
        ];
    }
}
