// COUCHE 3 du schema : seule couche qui connait les URL de l'API.
// Si une URL change, on ne modifie que ce fichier.

const APIClient_Objets = (() => {

    const BASE = '/api/objets';

    async function Process(reponse) {
        if (!reponse.ok) {
            const texte = await reponse.text();
            throw new Error(texte || `Erreur ${reponse.status}`);
        }
        return reponse.status === 204 ? null : reponse.json();
    }

    return {

        // GET /api/objets?categorie=3
        async GetByCat(categorieId) {
            const url = categorieId ? `${BASE}?categorie=${categorieId}` : BASE;
            const reponse = await fetch(url);
            return Process(reponse);
        },

        // GET /api/objets/12
        async GetById(id) {
            const reponse = await fetch(`${BASE}/${id}`);
            return Process(reponse);
        },

        // POST /api/objets
        async Create(objet) {
            const reponse = await fetch(BASE, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(objet)
            });
            return Process(reponse);
        }
    };
})();
