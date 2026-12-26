const APIClient_Objet = (() => {

    const BASE = '/api/objets';

    async function traiter(reponse) {
        if (reponse.ok) {
            return reponse.status === 204 ? null : reponse.json();
        }

        let details = null;
        try {
            details = await reponse.json();
        } catch {
            details = null;
        }

        const erreur = new Error(details?.message ?? `Erreur ${reponse.status}`);
        erreur.champ = details?.champ ?? null;
        erreur.statut = reponse.status;
        throw erreur;
    }

    function creerFormulaire(objet, photo) {
        const donnees = new FormData();

        Object.entries(objet).forEach(([champ, valeur]) => donnees.append(champ, valeur ?? ''));
        if (photo) donnees.append('fichier', photo);

        return donnees;
    }

    return {

        async searchObjets(nom, categorieId) {
            const parametres = new URLSearchParams({ nom: nom, categorieId: categorieId || 0 });
            const reponse = await fetch(`${BASE}?${parametres}`);
            return traiter(reponse);
        },

        async getObjet(id) {
            const reponse = await fetch(`${BASE}/${id}`);
            return traiter(reponse);
        },

        async getObjetsByUser() {
            const reponse = await fetch(`${BASE}/me`);
            return traiter(reponse);
        },

        async createObjet(objet, photo) {
            const reponse = await fetch(BASE, {
                method: 'POST',
                body: creerFormulaire(objet, photo)
            });
            return traiter(reponse);
        },

        async updateObjet(id, objet, photo) {
            const reponse = await fetch(`${BASE}/${id}`, {
                method: 'PUT',
                body: creerFormulaire(objet, photo)
            });
            return traiter(reponse);
        },

        async deleteObjet(id) {
            const reponse = await fetch(`${BASE}/${id}`, { method: 'DELETE' });
            return traiter(reponse);
        }
    };
})();
