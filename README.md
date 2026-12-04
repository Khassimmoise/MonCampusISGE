# MonCampus ISGE

Application Windows d'organisation pour les étudiants de l'ISGE-BF (projet IC3, VB.NET).
Emploi du temps • Notes et objectifs • Devoirs et examens • Budget • Annuaire de la promotion.

Charte graphique « Kente » (or, vert, rouge, noir) et symboles **Adinkra** du peuple akan :
chaque module a son symbole, dessiné en GDI+ (aucune image externe). Voir *Aide > Lexique des symboles Adinkra*.

## Binôme
- NOM Prénom (Membre A - Données et logique)
- NOM Prénom (Membre B - Interface et expérience)

> À compléter aussi dans `Formulaires/FrmAPropos.vb` (constantes `MEMBRE_A`, `MEMBRE_B`).

## Captures d'écran
(une capture par fenêtre principale : à placer dans `Conception/captures/`)

## Ouvrir le projet dans Visual Studio
1. Décompresser le dossier, puis double-cliquer sur **`MonCampusISGE.sln`** (Visual Studio 2022 ou 2026, charge « Développement .NET Desktop »).
2. Visual Studio restaure automatiquement le paquet NuGet **Microsoft.Data.Sqlite** (connexion internet nécessaire **la première fois seulement**).
3. **Générer la solution** (Ctrl+Maj+B) **avant** d'ouvrir les fenêtres dans le Concepteur : toutes les fenêtres héritent de `FrmBaseCampus` et utilisent des contrôles du dossier `Controles/`, que le Concepteur ne peut afficher qu'une fois compilés.
4. F5 pour lancer. Au premier lancement, la base `moncampus.db` et le compte de démonstration sont créés automatiquement dans `%LOCALAPPDATA%\MonCampusISGE\`.

## Installation et lancement (version publiée)
1. Télécharger `MonCampusISGE.zip` dans les Releases et le décompresser
2. Lancer `MonCampusISGE.exe`
3. Compte de démonstration : **demo / Demo2026!**

Pour publier : clic droit sur le projet > **Publier** > profil `FolderProfile` (déjà réglé : win-x64, autonome, fichier unique).
Le résultat est dans `MonCampusISGE/bin/Publication/MonCampusISGE/` ; compresser ce dossier **avec son sous-dossier `Donnees`**.

## Fonctionnalités réalisées
- [x] **M0** Base créée au 1er lancement (F0.1), inscription (F0.2), connexion 3 essais (F0.3), session + barre d'état (F0.4), profil et mot de passe (F0.5), déconnexion (F0.6)
- [x] **Bonus F0.7** « Afficher le mot de passe » + indicateur de force (faible / moyen / fort)
- [x] **M1** Menus, barre d'outils, barre d'état (F1.1), cartes Moyenne / Prochain cours / À rendre / Budget (F1.2 à F1.5), 2 graphiques (F1.6), mise à jour au retour (F1.7)
- [x] **Bonus F1.8** « Bonjour / Bonsoir Awa » + symbole Adinkra du jour
- [x] **M2** CRUD des cours (F2.1), grille hebdomadaire (F2.2), couleurs des matières (F2.3), double-clic (F2.4)
- [x] **Bonus F2.5 / F2.6** colonne du jour surlignée, impression de l'emploi du temps ; double-clic sur une case vide = nouveau cours à ce créneau
- [x] **M3** Matières (F3.1), notes (F3.2), moyennes (F3.3), récapitulatif avec lignes rouges (F3.4), simulateur (F3.5), mention et matières extrêmes (F3.6), relevé imprimé (F3.7)
- [x] **Bonus F3.8** simulateur global (moyenne visée aux examens restants)
- [x] **M4** CRUD des tâches (F4.1), case « Fait » (F4.2), couleurs (F4.3), filtres + recherche (F4.4), fenêtre de rappel + Timer 30 min + NotifyIcon (F4.5)
- [x] **Bonus F4.6** taux de tâches rendues à temps
- [x] **M5** CRUD des opérations (F5.1), choix du mois (F5.2), totaux et catégories (F5.3), alertes 80 % / 100 % (F5.4), graphique (F5.5), export CSV (F5.6)
- [x] **Bonus F5.7** comparaison avec le mois précédent, dépense moyenne par jour, projection fin de mois
- [x] **M6** CRUD des contacts (F6.1), recherche instantanée (F6.2), export CSV (F6.3)
- [x] **Bonus F6.4** import CSV avec contrôle des doublons et rapport
- [x] **M7** Sauvegarde (F7.1), À propos (F7.3), gestion globale des erreurs + `journal.txt` (F7.4)
- [x] **Bonus F7.2 / F7.5** restauration + redémarrage, thème clair / sombre mémorisé

## Architecture

```
MonCampusISGE/
├── Programme.vb            Sub Main : erreurs globales, création de la base, boucle Connexion → Accueil
├── Modeles/                Classes métier aux propriétés validées
│   ├── Utilisateur, Matiere, Note, Cours, Tache, Contact
│   ├── Operation (MustInherit) → Revenu, Depense        ← HÉRITAGE + POLYMORPHISME
│   ├── IExportableCsv (Operation, Contact, Tache)        ← INTERFACE
│   └── BilanMatiere, ResultatSimulation                  (résultats de calcul)
├── Donnees/                TOUT l'accès SQLite (aucune requête SQL dans les formulaires)
│   ├── schema.sql, BaseDonnees.vb
│   ├── *Repository.vb      (Utilisateur, Matiere, Note, Cours, Tache, Operation, Contact)
│   └── DonneesDemo.vb      compte demo / Demo2026! créé automatiquement
├── Services/               Calculs et fonctions réutilisables
│   ├── Session, Securite (SHA-256), CalculNotes, BudgetService
│   ├── ExportCsv, Impression, Journal, Saisie, Referentiels, Preferences
│   ├── Theme (charte Kente)  et  SymbolesAkan (dessin des symboles Adinkra)
├── Controles/              Contrôles personnalisés (visibles dans la Boîte à outils après compilation)
│   ├── SymboleAdinkra, BandeauKente, CarteIndicateur
│   └── GraphiqueBase (MustInherit) → GraphiqueBarres, GraphiqueAnneau   ← 2e héritage
└── Formulaires/            FrmBaseCampus (hérité par TOUTES les fenêtres) + 19 fenêtres
```

**Où sont les notions du cours ?**

| Notion | Où la montrer |
|---|---|
| Héritage | `Operation` → `Revenu` / `Depense` ; `FrmBaseCampus` → toutes les fenêtres ; `GraphiqueBase` → graphiques |
| Polymorphisme | `BudgetService.CalculerBilan` : `operations.Sum(Function(o) o.MontantSigne)` ; `CategoriesPossibles` dans `FrmOperation.RemplirCategories` |
| Interface | `IExportableCsv` utilisée par `ExportCsv.Exporter` (budget ET annuaire) |
| Encapsulation | propriétés validées (`Note.Valeur` 0-20, `Operation.Montant` > 0, `Contact.Telephone` 8 chiffres…) |
| Requêtes paramétrées | tous les `*Repository.vb` (`@u`, `@id`…) ; aucune concaténation de saisie |
| LINQ | `CalculNotes`, `BudgetService`, filtres de `FrmTaches` et `FrmContacts` |
| Événements / sender | `Sens_CheckedChanged` (2 RadioButton, 1 procédure), `Filtres_Changed`, `Notes_Click` (menu + bouton) |
| Timer | `tmrRappel` (30 min) et `tmrHorloge` dans `FrmAccueil` |
| ErrorProvider | toutes les fenêtres de saisie (`errSaisie`) |
| Try…Catch + journal | `Journal.Signaler` partout ; `Application.ThreadException` dans `Programme.vb` |

## Plan de tests

| N° | Scénario | Résultat attendu | Résultat obtenu |
|---|---|---|---|
| 1 | Premier lancement sur un PC neuf (application publiée) | Base créée automatiquement, écran de connexion | |
| 2 | Inscription avec un identifiant existant (`demo`) | Refus avec message clair | |
| 3 | 3 mots de passe faux | Fermeture de l'application | |
| 4 | Deux étudiants sur le même PC | Chacun ne voit que ses données | |
| 5 | Cours lundi 09:00-11:00 (demo a Électronique 08:00-10:00) | « Ce créneau chevauche le cours de Électronique (08:00-10:00) » | |
| 6 | Note 21, 2e examen dans une matière | Refus | |
| 7 | Simulateur : Électronique (devoirs 9 et 11), objectif 12, poids 60 % | 13,33 | |
| 8 | Moyenne générale : 12 (coef. 4) et 15 (coef. 2) | 13,00 - Assez bien | |
| 9 | Tâche en retard | En rouge, comptée sur l'accueil | |
| 10 | Rappel des tâches à 48 h | Fenêtre de rappel à la connexion | |
| 11 | Dépenses à 83 % puis 108 % du budget | Alerte orange puis rouge | |
| 12 | Montant négatif ou date future dans le budget | Refus | |
| 13 | Recherche « oued » dans l'annuaire | Filtrage instantané (3 OUEDRAOGO) | |
| 14 | Export CSV puis ouverture dans Excel | Colonnes correctes, accents lisibles | |
| 15 | Impression du relevé vers Microsoft Print to PDF | PDF propre et lisible | |
| 16 | Exporter un CSV alors que le même fichier est ouvert dans Excel | Message poli, pas de plantage, erreur écrite dans journal.txt | |

Les calculs des tests 7, 8, 11 et 12 (et T3.4, T3.5) ont été vérifiés par un programme de test : 13,33 ; 12,40 Validée ; 23,33 / 14,00 ; 13,00 Assez bien ; 83 % ; 108 %.

## Répartition du travail
| Étape | Membre A | Membre B |
|---|---|---|
| 1. Conception | Schéma de la base, classes métier | Maquettes, charte Kente / Adinkra |
| 2. Fondations | BaseDonnees, Securite, Session, UtilisateurRepository | FrmBaseCampus, FrmConnexion, FrmInscription, FrmAccueil |
| 3. Cœur des études | Repositories Matiere / Note / Cours, CalculNotes | FrmMatieres, FrmNotes, FrmSimulateur, FrmEmploiDuTemps, FrmCours |
| 4. Organisation et budget | Repositories Tache / Operation / Contact, BudgetService | FrmTaches, FrmBudget, FrmContacts, graphiques, cartes |
| 5. Finitions | Export CSV, sauvegarde, journal, données de démo | Impression, thème sombre, ergonomie, diaporama |

## Difficultés rencontrées et solutions
- *Fichier de base verrouillé pendant la sauvegarde* → `SqliteConnection.ClearAllPools()` avant la copie.
- *Superposition des contrôles amarrés (Dock) dans l'accueil* → ordre fixé avec `Controls.SetChildIndex`.
- *Accents illisibles dans Excel* → CSV en UTF-8 **avec BOM** et séparateur « ; ».
- (à compléter)

## Usage d'assistants d'IA
(À compléter honnêtement : parties concernées et usage fait. Le cahier des charges exige de savoir expliquer tout le code :
voir `GUIDE_EXPLICATIONS.md` pour se préparer aux questions du jury.)
