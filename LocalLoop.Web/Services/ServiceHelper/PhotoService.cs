namespace LocalLoop.Web.Services.ServiceHelper;

/// <summary>
/// Gère les fichiers image des objets.
/// L'image est enregistrée dans wwwroot/images/objets.
/// La base de données ne contient que son chemin (Objet.Photo).
/// </summary>
public class PhotoService
{
    private const string Dossier = "images/objets";
    private const int TailleMax = 5 * 1024 * 1024;

    private readonly string _racine;
    private readonly string[] _extensions = { ".jpg", ".jpeg", ".png", ".webp" };

    public PhotoService(IWebHostEnvironment environment)
    {
        _racine = environment.WebRootPath;
    }

    /// <summary>
    /// Vérifie puis enregistre l'image sous un nom unique,
    /// pour que deux fichiers du même nom ne s'écrasent pas.
    /// Renvoie le chemin à stocker en base, par exemple /images/objets/a1b2c3.png.
    /// </summary>
    /// <param name="fichier">L'image envoyée par le formulaire.</param>
    public async Task<Resultat<string>> SavePhoto(IFormFile fichier)
    {
        var erreur = ValidationPhoto(fichier);
        if (erreur is not null)
            return Resultat<string>.Echec(erreur.Message, erreur.Champ);

        var nom = Guid.NewGuid() + Path.GetExtension(fichier.FileName).ToLowerInvariant();
        Directory.CreateDirectory(Path.Combine(_racine, Dossier));

        await using var flux = File.Create(Path.Combine(_racine, Dossier, nom));
        await fichier.CopyToAsync(flux);

        return Resultat<string>.Ok($"/{Dossier}/{nom}");
    }

    /// <summary>
    /// Supprime l'image du dossier. Sert quand une photo est remplacée.
    /// Ne fait rien si l'objet n'avait pas de photo.
    /// </summary>
    /// <param name="chemin">Le chemin stocké en base (Objet.Photo).</param>
    public void DeletePhoto(string? chemin)
    {
        if (chemin is null) return;

        File.Delete(Path.Combine(_racine, chemin.TrimStart('/')));
    }

    /// <summary>
    /// Vérifie que l'image n'est pas vide, que son format est JPG, PNG ou WEBP,
    /// et qu'elle ne dépasse pas 5 Mo. Renvoie null si tout est correct.
    /// </summary>
    private ErreurValidation? ValidationPhoto(IFormFile fichier)
    {
        if (fichier.Length == 0)
            return new ErreurValidation("photo", "La photo est vide.");

        if (!_extensions.Contains(Path.GetExtension(fichier.FileName).ToLowerInvariant()))
            return new ErreurValidation("photo", "La photo doit être au format JPG, PNG ou WEBP.");

        if (fichier.Length > TailleMax)
            return new ErreurValidation("photo", "La photo ne peut pas dépasser 5 Mo.");

        return null;
    }
}
