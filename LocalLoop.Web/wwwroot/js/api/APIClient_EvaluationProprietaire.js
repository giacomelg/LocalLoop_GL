const APIClient_EvaluationProprietaire = (() => {

    const BASE = '/api/evaluations-proprietaires';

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

        async getEvaluationsByProprietaire(proprietaireId) {
            const reponse = await fetch(`${BASE}/${proprietaireId}`);
            return traiter(reponse);
        },

        async createEvaluation(evaluation) {
            const reponse = await fetch(BASE, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(evaluation)
            });
            return traiter(reponse);
        }
    };
})();
