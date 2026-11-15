// COUCHE 2 du schema : logique de la page.
// Elle ne connait pas les URL de l'API, uniquement APIClient_Objets.

document.addEventListener('DOMContentLoaded', () => {

    const liste = document.getElementById('liste-objets');
    const selectCategorie = document.getElementById('filtre-categorie');
    const message = document.getElementById('message');

    async function load() {
        message.textContent = 'Chargement en cours';
        liste.innerHTML = '';

        try {
            const objets = await APIClient_Objets.GetByCat(selectCategorie.value || null);

            if (objets.length === 0) {
                message.textContent = "Aucun objet ne correspond a cette recherche.";
                return;
            }

            message.textContent = '';
            objets.forEach(afficher);

        } catch (erreur) {
            message.textContent = "Les objets n'ont pas pu etre charges. Reessayez.";
            console.error(erreur);
        }
    }

    function afficher(objet) {
        const li = document.createElement('li');

        const titre = document.createElement('h2');
        titre.textContent = objet.nom;

        const prix = document.createElement('p');
        prix.textContent = objet.prix > 0 ? `${objet.prix} EUR par jour` : 'Gratuit';

        li.append(titre, prix);
        liste.append(li);
    }

    selectCategorie.addEventListener('change', load);
    load();
});
