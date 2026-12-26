const APIClient_Utilisateur = (() => {

    const BASE = '/api/utilisateurs';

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

        async createUser(utilisateur) {
            const reponse = await fetch(BASE, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(utilisateur)
            });
            return traiter(reponse);
        },

        async login(utilisateur) {
            const reponse = await fetch(`${BASE}/login`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(utilisateur)
            });
            return traiter(reponse);
        },

        async logout() {
            const reponse = await fetch(`${BASE}/logout`, { method: 'POST' });
            return traiter(reponse);
        },

        async getUser() {
            const reponse = await fetch(`${BASE}/me`);
            return traiter(reponse);
        },

        async updateUser(utilisateur) {
            const reponse = await fetch(`${BASE}/me`, {
                method: 'PUT',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(utilisateur)
            });
            return traiter(reponse);
        }
    };
})();
