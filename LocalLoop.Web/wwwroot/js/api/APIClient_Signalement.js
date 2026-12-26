const APIClient_Signalement = (() => {

    const BASE = '/api/signalements';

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

        async createSignalement(signalement) {
            const reponse = await fetch(BASE, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(signalement)
            });
            return traiter(reponse);
        },

        async getSignalements() {
            const reponse = await fetch(BASE);
            return traiter(reponse);
        },

        async closeSignalement(id) {
            const reponse = await fetch(`${BASE}/${id}/traiter`, { method: 'PUT' });
            return traiter(reponse);
        }
    };
})();
