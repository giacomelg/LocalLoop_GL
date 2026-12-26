# LocalLoop

Plateforme de pret et de location entre particuliers.
ASP.NET Core 8 (Razor Pages + API) et PostgreSQL.

## Conventions de code

- Pas de suffixe `Async` sur les methodes.
- Pas de commentaires dans le code, sauf la documentation de `PaypalService` et `PhotoService`.
- Verbes CRUD en anglais : `CreateUser`, `GetUser`, `UpdateUser`, `DeleteUser`.
- Conversion entre DTO et objet metier : methode `ParseTo`, dans les deux sens.
- Un seul model par table, aucun model supplementaire.
- Le dossier `Pages` appartient au front : le backend n'y touche pas.
- Aucune methode `static`, sauf `Resultat.Ok` et `Resultat.Echec`. Toute autre exception est a valider avant.
- Fonctions de validation nommees `ValidationXXX` / `validationXXX`.
- Validation minimale : champ rempli, non null, regex pour l'email.

## Architecture

Chaque maquette a sa page, chaque page a son fichier JavaScript.

```
Pages/Compte/Profil.cshtml
  wwwroot/js/pages/                      (a venir, un fichier par maquette)
    wwwroot/js/api/APIClient_Utilisateur.js
      Controllers/UtilisateurController.cs
        Services/ServiceModel/UtilisateurService.cs
          Repositories/UtilisateurRepository.cs
            PostgreSQL
```

Chaque couche ne connait que celle du dessous.

## Etat du projet

- Backend : use cases 1 a 13, categories et signalements (admin).
- Front : a faire (`Pages` et `wwwroot/js/pages`).
- Pas encore faits : tests avec PostgreSQL, PayPal et serveur mail.

## Fonctions JavaScript disponibles

| Fichier (`wwwroot/js/api`) | Fonctions |
|---|---|
| `APIClient_Categorie.js` | `getCategories()`, `createCategorie(categorie)`, `deleteCategorie(id)` |
| `APIClient_Commande.js` | `getCommandesByLocateur()`, `getCommandesByProprietaire()`, `createCommandes(commandes)`, `acceptCommande(id)`, `refuseCommande(id, raisonRefus)`, `createPaiement()`, `confirmPaiement(paiementId)` |
| `APIClient_Evaluation.js` | `getEvaluationsByObjet(objetId)`, `createEvaluation(evaluation)` |
| `APIClient_EvaluationProprietaire.js` | `getEvaluationsByProprietaire(proprietaireId)`, `createEvaluation(evaluation)` |
| `APIClient_Objet.js` | `searchObjets(nom, categorieId)`, `getObjet(id)`, `getObjetsByUser()`, `createObjet(objet, photo)`, `updateObjet(id, objet, photo)`, `deleteObjet(id)` |
| `APIClient_Panier.js` | `getPanier()`, `addObjet(objetId)`, `deleteObjet(objetId)` |
| `APIClient_Signalement.js` | `createSignalement(signalement)`, `getSignalements()`, `closeSignalement(id)` |
| `APIClient_Utilisateur.js` | `createUser(utilisateur)`, `login(utilisateur)`, `logout()`, `getUser()`, `updateUser(utilisateur)` |

## Les services

| Dossier | Contenu |
|---|---|
| `Services/ServiceModel` | un service par model : `UtilisateurService`, `ObjetService`, `CategorieService`, `PanierService`, `CommandeService`, `EvaluationService`, `EvaluationProprietaireService`, `SignalementService` |
| `Services/ServiceHelper` | le reste : `ConnectionService`, `PhotoService`, `MailService`, `PaypalService`, `Resultat`, `ErreurValidation` |

## Les deux vocabulaires

| Type | Ou il vit | Role |
|---|---|---|
| `DTO/*DTO.cs` | entre repository et service | image fidele d'une table |
| `Models/*.cs` | du service jusqu'au JavaScript | objet metier |

Le repository renvoie un DTO. Le service le transforme en objet metier
avec `ParseTo` et renvoie ce dernier. Le controller ne voit jamais de DTO.

## Mise en route

1. Installer PostgreSQL (pgAdmin est inclus) et le SDK .NET 8.
2. Dans pgAdmin, creer une base nommee `localloop`.
3. Clic droit sur `localloop`, "Query Tool", ouvrir `schema.sql` et l'executer.
   Attention : ce script efface puis recree toutes les tables.
4. Donner son mot de passe PostgreSQL au projet. Clic droit sur `LocalLoop.Web`,
   "Gerer les secrets utilisateur" :

```json
{
  "ConnectionStrings": {
    "LocalLoop": "Host=localhost;Port=5432;Database=localloop;Username=postgres;Password=VOTRE_MOT_DE_PASSE"
  }
}
```

5. Lancer le projet et ouvrir https://localhost:5001/swagger

Premier test : `GET /api/categories` doit renvoyer 5 categories.

Pour creer le premier admin, puis se reconnecter :

```sql
UPDATE utilisateur SET role = 'Admin' WHERE email = 'votre@mail.com';
```

## PayPal et mail

Dans Visual Studio : clic droit sur `LocalLoop.Web`, "Gerer les secrets utilisateur".
Ne jamais mettre ces valeurs dans `appsettings.json`, qui part sur GitHub.

```json
{
  "Paypal": { "ClientId": "...", "Secret": "..." },
  "Mail": { "Serveur": "smtp.gmail.com", "Utilisateur": "...", "MotDePasse": "..." }
}
```

Sans serveur mail, les mails s'affichent dans la console.

## Session

Cookie de session ASP.NET, valable 2 heures. Pour reserver un endpoint aux
utilisateurs connectes : `[Authorize]`. L'id vient de `ConnectionService.GetSessionId()`.

