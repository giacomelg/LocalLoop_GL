const APIClient_Panier = (() => {

    const BASE = '/api/panier';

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

        async getPanier() {
            const reponse = await fetch(BASE);
            return traiter(reponse);
        },

        async addObjet(objetId) {
            const reponse = await fetch(`${BASE}/${objetId}`, { method: 'POST' });
            return traiter(reponse);
        },

        async deleteObjet(objetId) {
            const reponse = await fetch(`${BASE}/${objetId}`, { method: 'DELETE' });
            return traiter(reponse);
        }
    };
})();
