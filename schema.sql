-- Schema minimal pour demarrer. A completer depuis le MLD.

CREATE TABLE categorie (
    id   SERIAL PRIMARY KEY,
    nom  VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE utilisateur (
    id                 SERIAL PRIMARY KEY,
    email              VARCHAR(255) NOT NULL UNIQUE,
    mot_de_passe_hash  VARCHAR(255) NOT NULL,
    nom                VARCHAR(100) NOT NULL,
    prenom             VARCHAR(100) NOT NULL,
    date_de_naissance  DATE,
    langue             VARCHAR(5)   NOT NULL DEFAULT 'fr',
    role               VARCHAR(20)  NOT NULL DEFAULT 'utilisateur'
);

CREATE TABLE objet (
    id              SERIAL PRIMARY KEY,
    nom             VARCHAR(150)  NOT NULL,
    description     TEXT,
    prix            NUMERIC(10,2) NOT NULL DEFAULT 0,
    caution         NUMERIC(10,2),
    dimension       VARCHAR(100),
    poids           NUMERIC(10,2),
    photo           VARCHAR(255),
    actif           BOOLEAN       NOT NULL DEFAULT TRUE,
    categorie_id    INTEGER       NOT NULL REFERENCES categorie(id),
    proprietaire_id INTEGER       NOT NULL REFERENCES utilisateur(id)
);

INSERT INTO categorie (nom) VALUES
    ('Outillage'),
    ('Materiel de jardinage'),
    ('Equipement de loisirs'),
    ('Appareil menager'),
    ('Materiel evenementiel');
