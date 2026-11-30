# LocalLoop\_GL

Dépôt de fichier pour projet d’intégration du groupe 5 Giacomel Lebon

14/09->18/09
Début d’écriture du cahier des charges avec le contexte, le périmètre, les objectifs, les hypothèses, les acteurs, les fonctionnalités et les contraintes.

21/09->25/09
Continuation du cahier des charges.

28/09->02/10
Fin rédaction cahier des charges et début d'analyse du projet avec v1 MCD.

05/10->11/10
Analyse des fonctionnalités/règles métier pour les cas d'utilisateur.

12/10->18/10
Analyse des cas d'utilisation.

19/10->25/10
Fin analyse des cas d'utilisation, mise à jour du MCD et début des écrans/maquettes.

02/11->08/11
Finalisation du cahier d'analyse

09/11 -> 15/11
Création de l'architecture de base de l'application

23/11 -> 29/11
Ajout du front end dans le projet



# LocalLoop

Squelette du projet, structure selon le schema d'architecture en 5 couches.

## Correspondance avec le schema

|Couche du schema|Fichier dans le projet|
|-|-|
|TaNouvellePage.aspx.cs|`Pages/Objets/Index.cshtml.cs`|
|TaNouvellePage.aspx|`Pages/Objets/Index.cshtml`|
|page.js|`wwwroot/js/pages/objets.js`|
|APIClient\_Page.js|`wwwroot/js/api/APIClient\\\_Objets.js`|
|PageController.cs|`Controllers/ObjetsController.cs`|
|DS\_Page.cs|`DataServices/DS\\\_Objet.cs`|

Chaque couche ne connait que celle du dessous. Les donnees remontent dans l'autre sens.

## Demarrage

1. Creer la base PostgreSQL :

   createdb localloop
psql -d localloop -f schema.sql

2. Ajuster la chaine de connexion dans `appsettings.json`.
3. Lancer :

   dotnet run --project LocalLoop.Web

4. Ouvrir :

   * https://localhost:5001/objets   la page
   * https://localhost:5001/swagger  les endpoints de l'API

## Ajouter une nouvelle entite

Dupliquer les six fichiers de la table ci-dessus en remplacant `Objet` par le nom
de l'entite, puis enregistrer le nouveau DS\_ dans `Program.cs`.



