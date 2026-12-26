namespace LocalLoop.Web.Services.ServiceHelper;

public class Resultat<T>
{
    public bool Succes { get; private set; }
    public T? Valeur { get; private set; }
    public string? Erreur { get; private set; }
    public string? Champ { get; private set; }

    public static Resultat<T> Ok(T valeur)
    {
        return new Resultat<T> { Succes = true, Valeur = valeur };
    }

    public static Resultat<T> Echec(string erreur, string? champ = null)
    {
        return new Resultat<T> { Succes = false, Erreur = erreur, Champ = champ };
    }
}
