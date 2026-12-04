# Maquettes et charte graphique (étape 1)

Le cahier des charges demande des maquettes dessinées (papier ou outil) photographiées dans ce dossier.
Ajoutez vos photos ici (`maquette_connexion.jpg`, `maquette_accueil.jpg`…). Repères pour les dessiner :

## Charte « Kente / Adinkra »
| Rôle | Couleur | Code |
|---|---|---|
| Or (accent, en-têtes de grilles) | | `#D4A017` |
| Vert (boutons principaux, réussite) | | `#1B7F3B` |
| Rouge (suppression, retard, échec) | | `#B22222` |
| Noir (bandeau, en-têtes) | | `#1C1C1C` |
| Crème (fond clair) | | `#FBF7EF` |

Police : Segoe UI 9,75 pt (titres : Segoe UI Semibold). Logo : symbole **Adinkrahene** (trois cercles) en or sur noir.

## FrmConnexion
```
┌──────────────────────────────────────────┐
│ ▓▓ BANDEAU NOIR  [Eban]  Connexion       │
│ ▒▒▒▒▒▒▒▒▒▒ motif Kente ▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒▒ │
│              ( ◎ logo )                  │
│     Akwaaba ! Bienvenue sur MonCampus    │
│  Identifiant   [_____________________]   │
│  Mot de passe  [_____________________]   │
│  [ ] Afficher le mot de passe            │
│  [        Se connecter        ]          │
│  message d'erreur (rouge)                │
│  Pas encore de compte ? Créer un compte  │
└──────────────────────────────────────────┘
```

## FrmAccueil
```
┌ Fichier  Études  Organisation  Budget  Promotion  Aide ───────────────┐
│ ▓▓ [Adinkrahene] Tableau de bord                    signification ▓▓ │
│ [Notes] [Emploi du temps] [Devoirs] [Budget] [Annuaire] | [Actualiser]│
│ Bonjour Awa, Akwaaba !        Symbole du jour : …                     │
│ ┌Ma moyenne─┐ ┌Prochain cours┐ ┌À rendre────┐ ┌Budget du mois─┐      │
│ │13,12 / 20 │ │Électronique  │ │5 semaine   │ │45 000 FCFA    │      │
│ │Assez bien │ │Lundi 08:00   │ │2 en retard │ │[■■■■■■■□□] 75%│      │
│ └───────────┘ └──────────────┘ └────────────┘ └───────────────┘      │
│ ┌ Dépenses par catégorie (anneau) ┐ ┌ Moyennes par matière (barres) ┐ │
│ └─────────────────────────────────┘ └───────────────────────────────┘ │
│ Connecté(e) : SAWADOGO Awa • …                     vendredi 4 déc. … │
└───────────────────────────────────────────────────────────────────────┘
```

## FrmNotes, FrmEmploiDuTemps, FrmBudget
Voir les fenêtres réelles dans le Concepteur (fichiers `.Designer.vb`) : les maquettes ont servi de base à leur disposition.
