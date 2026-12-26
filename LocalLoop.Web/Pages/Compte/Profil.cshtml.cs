using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LocalLoop.Web.Pages.Compte;

public class ProfilModel : PageModel
{
    public int? UtilisateurId { get; private set; }

    public bool ModeModification => UtilisateurId is > 0;

    public void OnGet(int? id)
    {
        UtilisateurId = id;
    }
}
