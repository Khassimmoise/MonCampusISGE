-- =====================================================================
--  MonCampus ISGE : script de création de la base (cahier des charges § 3.2)
--  Exécuté à chaque démarrage par BaseDonnees.Initialiser().
--  Grâce à IF NOT EXISTS, les tables ne sont créées que la première fois.
-- =====================================================================

CREATE TABLE IF NOT EXISTS Utilisateur (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nom TEXT NOT NULL,
    Prenom TEXT NOT NULL,
    Filiere TEXT NOT NULL,
    Niveau TEXT NOT NULL,
    Identifiant TEXT NOT NULL UNIQUE,
    MotDePasseHache TEXT NOT NULL,
    BudgetMensuel INTEGER NOT NULL DEFAULT 0 CHECK (BudgetMensuel >= 0),
    DateCreation TEXT NOT NULL DEFAULT (date('now'))
);

CREATE TABLE IF NOT EXISTS Matiere (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UtilisateurId INTEGER NOT NULL REFERENCES Utilisateur(Id) ON DELETE CASCADE,
    Libelle TEXT NOT NULL,
    Coefficient INTEGER NOT NULL CHECK (Coefficient BETWEEN 1 AND 10),
    PoidsExamen REAL NOT NULL DEFAULT 0.6 CHECK (PoidsExamen BETWEEN 0 AND 1),
    Enseignant TEXT,
    Couleur TEXT NOT NULL DEFAULT '#1E5BC6',
    UNIQUE (UtilisateurId, Libelle)
);

CREATE TABLE IF NOT EXISTS Note (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MatiereId INTEGER NOT NULL REFERENCES Matiere(Id) ON DELETE CASCADE,
    TypeNote TEXT NOT NULL CHECK (TypeNote IN ('Devoir', 'Examen')),
    Valeur REAL NOT NULL CHECK (Valeur BETWEEN 0 AND 20),
    DateNote TEXT NOT NULL, -- format 'yyyy-MM-dd'
    Commentaire TEXT
);

-- Au plus un examen par matière (index partiel)
CREATE UNIQUE INDEX IF NOT EXISTS UX_Note_Examen ON Note(MatiereId) WHERE TypeNote = 'Examen';

CREATE TABLE IF NOT EXISTS Cours (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    MatiereId INTEGER NOT NULL REFERENCES Matiere(Id) ON DELETE CASCADE,
    Jour INTEGER NOT NULL CHECK (Jour BETWEEN 1 AND 6), -- 1 = lundi ... 6 = samedi
    HeureDebut TEXT NOT NULL, -- format 'HH:mm'
    HeureFin TEXT NOT NULL,
    Salle TEXT,
    CHECK (HeureFin > HeureDebut)
);

CREATE TABLE IF NOT EXISTS Tache (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UtilisateurId INTEGER NOT NULL REFERENCES Utilisateur(Id) ON DELETE CASCADE,
    MatiereId INTEGER REFERENCES Matiere(Id) ON DELETE SET NULL,
    Titre TEXT NOT NULL,
    TypeTache TEXT NOT NULL CHECK (TypeTache IN ('Devoir', 'Examen', 'Exposé', 'Projet', 'Autre')),
    DateLimite TEXT NOT NULL, -- format 'yyyy-MM-dd'
    Priorite INTEGER NOT NULL CHECK (Priorite BETWEEN 1 AND 3),
    EstTerminee INTEGER NOT NULL DEFAULT 0 -- 0 = non, 1 = oui
);

CREATE TABLE IF NOT EXISTS Operation (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UtilisateurId INTEGER NOT NULL REFERENCES Utilisateur(Id) ON DELETE CASCADE,
    DateOp TEXT NOT NULL, -- format 'yyyy-MM-dd'
    Sens TEXT NOT NULL CHECK (Sens IN ('Revenu', 'Depense')),
    Categorie TEXT NOT NULL,
    Libelle TEXT NOT NULL,
    Montant INTEGER NOT NULL CHECK (Montant > 0) -- en FCFA
);

CREATE TABLE IF NOT EXISTS Contact (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UtilisateurId INTEGER NOT NULL REFERENCES Utilisateur(Id) ON DELETE CASCADE,
    Nom TEXT NOT NULL,
    Prenom TEXT,
    Telephone TEXT NOT NULL,
    Email TEXT,
    Filiere TEXT,
    UNIQUE (UtilisateurId, Telephone)
);
