const APIClient_Categorie = (() => {

    const BASE = '/api/categories';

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

    return {

        async getCategories() {
            const reponse = await fetch(BASE);
            return traiter(reponse);
        },

        async createCategorie(categorie) {
            const reponse = await fetch(BASE, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(categorie)
            });
            return traiter(reponse);
        },

        async deleteCategorie(id) {
            const reponse = await fetch(`${BASE}/${id}`, { method: 'DELETE' });
            return traiter(reponse);
        }
    };
})();
