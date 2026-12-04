# Schéma de la base (étape 1)

Diagramme lisible directement sur GitHub (Mermaid). Script complet : `MonCampusISGE/Donnees/schema.sql`.

```mermaid
erDiagram
    Utilisateur ||--o{ Matiere : "possède"
    Utilisateur ||--o{ Tache : "doit rendre"
    Utilisateur ||--o{ Operation : "dépense / reçoit"
    Utilisateur ||--o{ Contact : "connaît"
    Matiere ||--o{ Note : "a (CASCADE)"
    Matiere ||--o{ Cours : "a (CASCADE)"
    Matiere |o--o{ Tache : "concerne (SET NULL)"

    Utilisateur {
        int Id PK
        text Nom
        text Prenom
        text Filiere
        text Niveau
        text Identifiant UK
        text MotDePasseHache "SHA-256, 64 car."
        int BudgetMensuel ">= 0"
        text DateCreation
    }
    Matiere {
        int Id PK
        int UtilisateurId FK
        text Libelle "unique par étudiant"
        int Coefficient "1 à 10"
        real PoidsExamen "0 à 1"
        text Enseignant
        text Couleur "#RRGGBB"
    }
    Note {
        int Id PK
        int MatiereId FK
        text TypeNote "Devoir | Examen (1 max)"
        real Valeur "0 à 20"
        text DateNote "yyyy-MM-dd"
        text Commentaire
    }
    Cours {
        int Id PK
        int MatiereId FK
        int Jour "1 lundi ... 6 samedi"
        text HeureDebut "HH:mm"
        text HeureFin "HH:mm"
        text Salle
    }
    Tache {
        int Id PK
        int UtilisateurId FK
        int MatiereId FK "facultatif"
        text Titre
        text TypeTache
        text DateLimite "yyyy-MM-dd"
        int Priorite "1 à 3"
        int EstTerminee "0 / 1"
    }
    Operation {
        int Id PK
        int UtilisateurId FK
        text DateOp
        text Sens "Revenu | Depense"
        text Categorie
        text Libelle
        int Montant "> 0 FCFA"
    }
    Contact {
        int Id PK
        int UtilisateurId FK
        text Nom
        text Prenom
        text Telephone "8 chiffres, unique"
        text Email
        text Filiere
    }
```

## Classes métier

```mermaid
classDiagram
    class IExportableCsv {
        <<interface>>
        +VersLigneCsv() String
    }
    class Operation {
        <<MustInherit>>
        +DateOp, Categorie, Libelle
        +Montant : Decimal (validé > 0)
        +Sens* : String
        +MontantSigne* : Decimal
        +CategoriesPossibles* : String()
    }
    Operation <|-- Revenu
    Operation <|-- Depense
    IExportableCsv <|.. Operation
    IExportableCsv <|.. Contact
    IExportableCsv <|.. Tache
    class GraphiqueBase {
        <<MustInherit>>
        #DessinerDonnees()*
    }
    GraphiqueBase <|-- GraphiqueBarres
    GraphiqueBase <|-- GraphiqueAnneau
    Form <|-- FrmBaseCampus
    FrmBaseCampus <|-- FrmAccueil
    FrmBaseCampus <|-- FrmNotes
    FrmBaseCampus <|-- FrmBudget
```
