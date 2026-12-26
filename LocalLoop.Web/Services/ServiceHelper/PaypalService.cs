using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LocalLoop.Web.Models;

namespace LocalLoop.Web.Services.ServiceHelper;

/// <summary>
/// Communique avec l'API de PayPal (aucun NuGet, seulement HttpClient).
/// Déroulement d'un paiement :
/// 1. CreatePaiement : on annonce le montant à PayPal, qui renvoie un lien.
/// 2. L'utilisateur valide le paiement sur le site de PayPal.
/// 3. CapturePaiement : on demande à PayPal d'encaisser l'argent.
/// Configuration : Paypal:Url, Paypal:ClientId et Paypal:Secret.
/// </summary>
public class PaypalService
{
    private const string Indisponible = "Le paiement est momentanément impossible. Réessayez plus tard.";

    private readonly HttpClient _client;
    private readonly IConfiguration _configuration;

    public PaypalService(HttpClient client, IConfiguration configuration)
    {
        _client = client;
        _configuration = configuration;
    }

    /// <summary>
    /// Crée un seul paiement PayPal pour toutes les commandes reçues.
    /// Le numéro du paiement est placé dans Commande.Paiement.
    /// Renvoie le lien PayPal vers lequel rediriger l'utilisateur.
    /// L'argent n'est pas encore pris à cette étape.
    /// </summary>
    /// <param name="commandes">Les commandes à payer.</param>
    /// <param name="urlRetour">La page de notre site où PayPal renvoie l'utilisateur.</param>
    public async Task<Resultat<string>> CreatePaiement(List<Commande> commandes, string urlRetour)
    {
        var montant = commandes.Sum(c => c.Montant);

        var contenu = new
        {
            intent = "CAPTURE",
            purchase_units = new[]
            {
                new { amount = new { currency_code = "EUR", value = montant.ToString("0.00", CultureInfo.InvariantCulture) } }
            },
            payment_source = new
            {
                paypal = new
                {
                    experience_context = new
                    {
                        user_action = "PAY_NOW",
                        return_url = urlRetour,
                        cancel_url = $"{urlRetour}?annule=1"
                    }
                }
            }
        };

        var reponse = await Send("/v2/checkout/orders", contenu);
        if (reponse is null)
            return Resultat<string>.Echec(Indisponible);

        var lien = reponse.Value.GetProperty("links").EnumerateArray()
            .First(l => l.GetProperty("rel").GetString() is "payer-action" or "approve");

        foreach (var commande in commandes)
            commande.Paiement = reponse.Value.GetProperty("id").GetString();

        return Resultat<string>.Ok(lien.GetProperty("href").GetString()!);
    }

    /// <summary>
    /// Encaisse un paiement que l'utilisateur a validé chez PayPal.
    /// Renvoie true seulement si PayPal confirme que l'argent est pris.
    /// </summary>
    /// <param name="id">Le numéro du paiement (Commande.Paiement).</param>
    public async Task<bool> CapturePaiement(string id)
    {
        var reponse = await Send($"/v2/checkout/orders/{Uri.EscapeDataString(id)}/capture", new { });
        return reponse?.GetProperty("status").GetString() == "COMPLETED";
    }

    /// <summary>
    /// Envoie une requête à PayPal et renvoie sa réponse.
    /// Renvoie null si PayPal refuse la requête ou ne répond pas.
    /// </summary>
    private async Task<JsonElement?> Send(string chemin, object contenu)
    {
        try
        {
            var jeton = await GetJeton();
            if (jeton is null) return null;

            using var requete = new HttpRequestMessage(HttpMethod.Post, GetUrl(chemin));
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", jeton);
            requete.Content = JsonContent.Create(contenu);

            using var reponse = await _client.SendAsync(requete);
            if (!reponse.IsSuccessStatusCode) return null;

            return await reponse.Content.ReadFromJsonAsync<JsonElement>();
        }
        catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
        {
            return null;
        }
    }

    /// <summary>
    /// Identifie notre site auprès de PayPal avec le ClientId et le Secret.
    /// Renvoie un jeton temporaire, obligatoire pour toute autre requête.
    /// </summary>
    private async Task<string?> GetJeton()
    {
        var identifiants = $"{_configuration["Paypal:ClientId"]}:{_configuration["Paypal:Secret"]}";

        using var requete = new HttpRequestMessage(HttpMethod.Post, GetUrl("/v1/oauth2/token"));
        requete.Headers.Authorization = new AuthenticationHeaderValue(
            "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(identifiants)));
        requete.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials"
        });

        using var reponse = await _client.SendAsync(requete);
        if (!reponse.IsSuccessStatusCode) return null;

        var json = await reponse.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("access_token").GetString();
    }

    /// <summary>
    /// Ajoute l'adresse de PayPal (test ou production) devant le chemin.
    /// </summary>
    private string GetUrl(string chemin)
    {
        return _configuration["Paypal:Url"] + chemin;
    }
}
