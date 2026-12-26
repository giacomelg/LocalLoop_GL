SET client_encoding = 'UTF8';

DROP TABLE IF EXISTS signalement;
DROP TABLE IF EXISTS evaluation_proprietaire;
DROP TABLE IF EXISTS evaluation;
DROP TABLE IF EXISTS commande;
DROP TABLE IF EXISTS panier_objet;
DROP TABLE IF EXISTS panier;
DROP TABLE IF EXISTS objet;
DROP TABLE IF EXISTS categorie;
DROP TABLE IF EXISTS utilisateur;
DROP TABLE IF EXISTS adresse;

CREATE TABLE adresse (
    id                SERIAL PRIMARY KEY,
    rue               VARCHAR(150) NOT NULL,
    numero_de_maison  VARCHAR(20)  NOT NULL,
    code_postal       VARCHAR(20)  NOT NULL,
    ville             VARCHAR(100) NOT NULL,
    pays              VARCHAR(100) NOT NULL
);

CREATE TABLE utilisateur (
    id                 SERIAL PRIMARY KEY,
    email              VARCHAR(255) NOT NULL UNIQUE,
    mot_de_passe_hash  VARCHAR(255) NOT NULL,
    nom                VARCHAR(100) NOT NULL,
    prenom             VARCHAR(100) NOT NULL,
    date_de_naissance  DATE,
    langue             VARCHAR(5)   NOT NULL DEFAULT 'fr',
    role               VARCHAR(20)  NOT NULL DEFAULT 'Utilisateur',
    actif              BOOLEAN      NOT NULL DEFAULT TRUE,
    date_inscription   TIMESTAMP    NOT NULL DEFAULT NOW(),
    adresse_id         INTEGER      REFERENCES adresse(id)
);

CREATE TABLE categorie (
    id   SERIAL PRIMARY KEY,
    nom  VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE objet (
    id               SERIAL PRIMARY KEY,
    nom              VARCHAR(150)  NOT NULL,
    description      VARCHAR(1000) NOT NULL,
    prix             NUMERIC(10,2) NOT NULL DEFAULT 0,
    remise           INTEGER       NOT NULL DEFAULT 0,
    dimension        VARCHAR(100)  NOT NULL,
    poids            NUMERIC(10,2) NOT NULL,
    photo            VARCHAR(255),
    date_debut       DATE          NOT NULL,
    date_fin         DATE          NOT NULL,
    actif            BOOLEAN       NOT NULL DEFAULT TRUE,
    categorie_id     INTEGER       NOT NULL REFERENCES categorie(id),
    proprietaire_id  INTEGER       NOT NULL REFERENCES utilisateur(id)
);

INSERT INTO categorie (nom) VALUES
    ('Outillage'),
    ('Matériel de jardinage'),
    ('Équipements de loisirs'),
    ('Appareils ménagers'),
    ('Matériel événementiel');

CREATE TABLE panier (
    id              SERIAL PRIMARY KEY,
    date_ajout      TIMESTAMP NOT NULL DEFAULT NOW(),
    utilisateur_id  INTEGER   NOT NULL UNIQUE REFERENCES utilisateur(id)
);

CREATE TABLE panier_objet (
    panier_id  INTEGER NOT NULL REFERENCES panier(id),
    objet_id   INTEGER NOT NULL REFERENCES objet(id),
    PRIMARY KEY (panier_id, objet_id)
);

CREATE TABLE commande (
    id            SERIAL PRIMARY KEY,
    date_debut    DATE          NOT NULL,
    date_fin      DATE          NOT NULL,
    montant       NUMERIC(10,2) NOT NULL,
    paiement      VARCHAR(100),
    statut        VARCHAR(20)   NOT NULL DEFAULT 'EnAttente',
    raison_refus  VARCHAR(500),
    objet_id      INTEGER       NOT NULL REFERENCES objet(id),
    locateur_id   INTEGER       NOT NULL REFERENCES utilisateur(id)
);

CREATE TABLE evaluation (
    id                 SERIAL PRIMARY KEY,
    note_objet         INTEGER   NOT NULL,
    commentaire_objet  VARCHAR(1000),
    date_evaluation    TIMESTAMP NOT NULL DEFAULT NOW(),
    objet_id           INTEGER   NOT NULL REFERENCES objet(id),
    commande_id        INTEGER   NOT NULL REFERENCES commande(id),
    auteur_id          INTEGER   NOT NULL REFERENCES utilisateur(id),
    UNIQUE (commande_id, auteur_id)
);

CREATE TABLE evaluation_proprietaire (
    id                        SERIAL PRIMARY KEY,
    note_proprietaire         INTEGER   NOT NULL,
    commentaire_proprietaire  VARCHAR(1000),
    date_evaluation           TIMESTAMP NOT NULL DEFAULT NOW(),
    proprietaire_id           INTEGER   NOT NULL REFERENCES utilisateur(id),
    commande_id               INTEGER   NOT NULL REFERENCES commande(id),
    auteur_id                 INTEGER   NOT NULL REFERENCES utilisateur(id),
    UNIQUE (commande_id, auteur_id)
);

CREATE TABLE signalement (
    id                SERIAL PRIMARY KEY,
    raison            VARCHAR(30) NOT NULL,
    commentaire       VARCHAR(1000),
    date_signalement  TIMESTAMP   NOT NULL DEFAULT NOW(),
    traite            BOOLEAN     NOT NULL DEFAULT FALSE,
    cible             VARCHAR(30) NOT NULL,
    cible_id          INTEGER     NOT NULL,
    auteur_id         INTEGER     NOT NULL REFERENCES utilisateur(id),
    UNIQUE (auteur_id, cible, cible_id)
);
