# MonCampus ISGE

Application Windows d'organisation pour les étudiants de l'ISGE-BF (projet IC3, VB.NET).
Emploi du temps • Notes et objectifs • Devoirs et examens • Budget • Annuaire de la promotion • **Assistant IA**.

## Nouveautés de la version 2.0

| Domaine | Amélioration | Où dans le code |
|---|---|---|
| Plateforme | **.NET 11** (`net11.0-windows`), **Visual Studio 2026**, Microsoft.Data.Sqlite 11, profil de publication corrigé (il visait encore .NET 8) | `MonCampusISGE.vbproj`, `FolderProfile.pubxml` |
| Saisie des nombres | Nouveau contrôle **`ZoneNumerique`** (hérite de `TextBox`) : seuls les chiffres passent, **au clavier ET au collage** ; virgule seulement si `Decimales > 0` ; impossible de taper au-delà du `Maximum` (ex. 21 pour une note) ; info-bulle qui explique le refus ; milliers groupés (« 150 000 ») | `Controles/ZoneNumerique.vb` ; montant (opération), note, téléphone |
| Saisie des nombres | Tous les `NumericUpDown` refusent les lettres dès la frappe ; séparateur de milliers pour les budgets | `Saisie.FiltrerNumericUpDown`, branché par `Theme.Appliquer` |
| Saisie du texte | Noms et prénoms : lettres seulement ; identifiant : sans espace ; longueur maximale des champs ; textes d'aide (placeholder) | `Saisie.LettresSeulement`, `Saisie.SansEspace` |
| Fenêtres | Toutes s'ouvrent à une **taille moyenne** adaptée à l'écran (au plus 85 %), centrées ; les fenêtres de saisie deviennent **redimensionnables** (champs qui s'élargissent, boutons collés en bas) ; **F11** ou double-clic sur le bandeau = plein écran ; défilement automatique sur petit écran (1366 × 768) | `FrmBaseCampus.AdapterALEcran`, `AncrerAutomatiquement` |
| Ergonomie | Champ actif surligné en doré ; notifications discrètes (« Contact ajouté ») qui s'effacent seules au lieu de MessageBox à valider | `Theme.BrancherSurbrillance`, `Controles/Notification.vb` |
| Budget | Projection de fin de mois plus juste : le loyer n'est compté qu'une fois | `BudgetService.Projection` |
| **IA** | **Assistant conversationnel** hors ligne (questions en français), **conseils personnalisés** sur l'accueil, **plan de révision** automatique, moteur optionnel **Ollama** (LLM local) | `Services/IA/`, `FrmAssistant`, `CarteConseil`, `FilDiscussion` |

### L'assistant IA en bref
- **Menu Assistant IA** (Ctrl+I), bouton « Assistant IA » de la barre d'outils, ou clic sur le bandeau de conseil de l'accueil.
- Exemples de questions : « Quelle est ma moyenne ? », « Combien faut-il en Électronique pour avoir 12 ? » puis « et pour 14 ? »,
  « Mes cours demain », « Qu'est-ce que je dois rendre ? », « Combien j'ai dépensé en transport ? », « Numéro de Ouédraogo »,
  « Mes conseils du jour », « Plan de révision » (Ctrl+R), « Ouvre le budget ».
- **Moteur local (par défaut)** : 100 % hors ligne, rien à installer. Il comprend la question par mots-clés, reconnaît la matière,
  le contact ou la catégorie même avec des fautes de frappe (distance de Levenshtein), puis répond avec les calculs du projet
  (RG3.3, RG3.6, RG5.4…). Les conseils viennent de règles d'expert (`Conseiller.vb`) : retards, matières à risque, note à viser,
  mention suivante, rythme des dépenses, créneaux libres.
- **Moteur Ollama (optionnel)** : un grand modèle de langage installé sur le PC ([ollama.com](https://ollama.com), puis
  `ollama pull llama3.2`). L'application ne parle qu'à `localhost` : elle reste **hors ligne**. Si Ollama ne répond pas,
  l'assistant local prend le relais automatiquement.
- **Architecture** : interface `IAssistantIA` implémentée par `AssistantLocal` et `AssistantOllama` (**polymorphisme**) ;
  `ContexteEtudiant` charge les données via les repositories (aucun SQL dans l'IA).

Charte graphique « Kente » (or, vert, rouge, noir) et symboles **Adinkra** du peuple akan :
chaque module a son symbole, dessiné en GDI+ (aucune image externe). Voir *Aide > Lexique des symboles Adinkra*.

## Binôme
- NOM Prénom (Membre A - Données et logique)
- NOM Prénom (Membre B - Interface et expérience)

> À compléter aussi dans `Formulaires/FrmAPropos.vb` (constantes `MEMBRE_A`, `MEMBRE_B`).

## Captures d'écran
(une capture par fenêtre principale : à placer dans `Conception/captures/`)

## Ouvrir le projet dans Visual Studio
1. Décompresser le dossier, puis double-cliquer sur **`MonCampusISGE.sln`** (**Visual Studio 2026**, charge « Développement .NET Desktop », SDK **.NET 11**).
   *Pas encore de SDK .NET 11 ?* Dans `MonCampusISGE.vbproj`, remplacer `net11.0-windows` par `net10.0-windows` et la version du paquet Sqlite `11.0.*` par `10.0.*` (idem dans `Properties/PublishProfiles/FolderProfile.pubxml`).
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
│   └── IA/                 Assistant IA hors ligne
│       ├── IAssistantIA (interface) → AssistantLocal, AssistantOllama   ← 3e polymorphisme
│       ├── ContexteEtudiant (données chargées via les repositories), Conseiller (conseils + plan de révision)
│       └── TexteIA (normalisation du français, distance de Levenshtein)
├── Controles/              Contrôles personnalisés (visibles dans la Boîte à outils après compilation)
│   ├── SymboleAdinkra, BandeauKente, CarteIndicateur
│   ├── GraphiqueBase (MustInherit) → GraphiqueBarres, GraphiqueAnneau   ← 2e héritage
│   ├── ZoneNumerique (hérite de TextBox : chiffres seulement)
│   └── CarteConseil, FilDiscussion (assistant IA), Notification (toast)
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
| 6 | Note 21 (impossible à taper, ou à coller), 2e examen dans une matière | Refus (info-bulle / message) | |
| 7 | Simulateur : Électronique (devoirs 9 et 11), objectif 12, poids 60 % | 13,33 | |
| 8 | Moyenne générale : 12 (coef. 4) et 15 (coef. 2) | 13,00 - Assez bien | |
| 9 | Tâche en retard | En rouge, comptée sur l'accueil | |
| 10 | Rappel des tâches à 48 h | Fenêtre de rappel à la connexion | |
| 11 | Dépenses à 83 % puis 108 % du budget | Alerte orange puis rouge | |
| 12 | Montant négatif (le « - » est refusé à la frappe) ou date future dans le budget | Refus | |
| 13 | Recherche « oued » dans l'annuaire | Filtrage instantané (3 OUEDRAOGO) | |
| 14 | Export CSV puis ouverture dans Excel | Colonnes correctes, accents lisibles | |
| 15 | Impression du relevé vers Microsoft Print to PDF | PDF propre et lisible | |
| 16 | Exporter un CSV alors que le même fichier est ouvert dans Excel | Message poli, pas de plantage, erreur écrite dans journal.txt | |
| 17 | Taper des lettres dans le téléphone, le montant ou un budget ; coller « 70 a1-22 33 44 » | Lettres refusées ; seuls les chiffres collés sont gardés | |
| 18 | Ouvrir chaque fenêtre sur un écran 1366 × 768, puis l'agrandir (bouton, F11) | Taille moyenne à l'ouverture, rien de coupé, champs élargis | |
| 19 | Assistant : « combien faut-il en électronique pour avoir 12 » puis « et pour 14 ? » | 13,33 puis 16,67 avec le détail du calcul | |
| 20 | Assistant : moteur Ollama choisi alors qu'Ollama n'est pas lancé | « Ollama introuvable », réponse de l'assistant local | |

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
La version 2.0 (passage à .NET 11, contrôle `ZoneNumerique`, adaptation des fenêtres à l'écran, notifications, module
`Services/IA` et `FrmAssistant`) a été réalisée avec l'aide de l'assistant Claude (Anthropic).
(À compléter honnêtement par le binôme. Le cahier des charges exige de savoir expliquer tout le code :
voir `GUIDE_EXPLICATIONS.md`, partie 4, pour se préparer aux questions du jury sur ces nouveautés.)
