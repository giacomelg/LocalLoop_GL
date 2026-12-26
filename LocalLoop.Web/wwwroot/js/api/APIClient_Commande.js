const APIClient_Commande = (() => {

    const BASE = '/api/commandes';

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

        async getCommandesByLocateur() {
            const reponse = await fetch(BASE);
            return traiter(reponse);
        },

        async getCommandesByProprietaire() {
            const reponse = await fetch(`${BASE}/recues`);
            return traiter(reponse);
        },

        async createCommandes(commandes) {
            const reponse = await fetch(BASE, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(commandes)
            });
            return traiter(reponse);
        },

        async acceptCommande(id) {
            const reponse = await fetch(`${BASE}/${id}/accepter`, { method: 'PUT' });
            return traiter(reponse);
        },

        async refuseCommande(id, raisonRefus) {
            const reponse = await fetch(`${BASE}/${id}/refuser`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ raisonRefus: raisonRefus })
            });
            return traiter(reponse);
        },

        async createPaiement() {
            const reponse = await fetch(`${BASE}/payer`, { method: 'POST' });
            return traiter(reponse);
        },

        async confirmPaiement(paiementId) {
            const reponse = await fetch(`${BASE}/payer/${encodeURIComponent(paiementId)}`, { method: 'PUT' });
            return traiter(reponse);
        }
    };
})();
