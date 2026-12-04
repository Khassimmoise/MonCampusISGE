# Guide pour expliquer le code (préparation de la soutenance)

Le cahier des charges est clair : **une partie du code que le binôme ne sait pas expliquer n'est pas comptée**.
Lisez ce guide à deux, ouvrez chaque fichier cité et refaites chaque modification « en direct » au moins une fois.

## 1. Le trajet d'un clic (à savoir raconter)

Exemple : l'étudiant ajoute une note de 14 à l'examen d'Électronique.

1. `FrmNotes.btnAjouter_Click` est appelé (mot-clé `Handles btnAjouter.Click`).
2. `LireNoteSaisie()` lit la `TextBox` avec `Saisie.LireNombre` (virgule ou point acceptés) et vérifie 0 ≤ note ≤ 20. Sinon, l'`ErrorProvider` (`errSaisie`) affiche une icône rouge.
3. `ExamenEnDouble()` demande à `NoteRepository.ExamenExiste` s'il y a déjà un examen (RG3.2).
4. `NoteRepository.Ajouter` exécute un `INSERT` **paramétré** (`@m`, `@valeur`…).
5. `ActualiserRecapitulatif()` relit les notes, appelle `CalculNotes.CalculerBilans` puis `CalculNotes.MoyenneGenerale`, et réaffiche la grille.
6. À la fermeture, `FrmAccueil.OuvrirModule` appelle `ActualiserTableauDeBord()` : la carte « Ma moyenne » change (F1.7).

**Règle d'architecture** : formulaire → repository → base. Aucun formulaire ne contient de SQL.

## 2. Réponses aux questions types du jury

**« Où est calculée la moyenne générale ? Pourquoi seulement les matières notées ? »**
`Services/CalculNotes.vb`, fonction `MoyenneGenerale`. Elle filtre `bilans.Where(Function(b) b.ANotes)`.
Une matière sans note n'a pas de moyenne : la compter pour 0 ferait chuter la moyenne à tort (RG3.4).

**« Que se passe-t-il quand on supprime une matière ? Quelle ligne le garantit ? »**
Ses notes et ses cours sont supprimés automatiquement grâce à `ON DELETE CASCADE` dans `schema.sql`
(tables `Note` et `Cours`). Les tâches gardent leur titre mais perdent la matière : `ON DELETE SET NULL`.
Attention : les clés étrangères ne marchent que si `PRAGMA foreign_keys = ON;` est exécuté, ce que fait `BaseDonnees.OuvrirConnexion`.

**« Pourquoi des paramètres @nom dans les requêtes ? »**
Pour séparer le code SQL des valeurs. Sans paramètre, un utilisateur pourrait taper `' ; DROP TABLE Note; --`
dans un champ et modifier la requête (injection SQL). Les paramètres gèrent aussi les apostrophes (« Techniques d'expression »).

**« Où est le polymorphisme ? Ajoutez une catégorie de dépense. »**
`Operation` est `MustInherit` ; `Revenu` et `Depense` redéfinissent (`Overrides`) `MontantSigne` et `CategoriesPossibles`.
Le solde se calcule sans aucun `If` : `operations.Sum(Function(o) o.MontantSigne)` (`BudgetService.CalculerBilan`).
→ *Modification en direct* : ajouter `"Sport"` dans le tableau `CATEGORIES` de `Modeles/Depense.vb`. C'est tout.

**« Pourquoi le mot de passe est haché et pas chiffré ? Comment le vérifiez-vous ? »**
Un chiffrement se déchiffre avec une clé ; un hachage (SHA-256) est à sens unique : même en volant la base,
on ne retrouve pas le mot de passe. Pour vérifier, on hache ce que l'utilisateur tape et on compare les deux empreintes :
`Securite.VerifierMotDePasse`, appelée par `UtilisateurRepository.Authentifier`.

**« Passez le seuil d'alerte de 80 % à 75 %. »**
`Services/BudgetService.vb` : `Public Const SEUIL_ALERTE As Double = 0.8` → `0.75`. Une seule ligne.

**« Comment chaque étudiant ne voit-il que ses données ? »** (RG0.4)
Toutes les requêtes contiennent `UtilisateurId = @u` avec `Session.IdUtilisateur`. Pour les notes et les cours
(qui n'ont pas de colonne UtilisateurId), on passe par la matière : `MatiereId IN (SELECT Id FROM Matiere WHERE UtilisateurId = @u)`.

**« Comment détectez-vous un chevauchement de cours ? »** (RG2.2)
`CoursRepository.TrouverChevauchement` : deux cours se chevauchent si `début1 < fin2 ET fin1 > début2`.
Les heures sont du texte « HH:mm », et `'08:00' < '10:30'` est vrai en comparaison de texte : c'est pour cela que le format est imposé.

**« À quoi sert FrmBaseCampus ? »**
C'est le formulaire de base : bandeau Kente, titre, symbole. Toutes les fenêtres font `Inherits FrmBaseCampus`
(dans leur fichier `.Designer.vb`). Changer le bandeau à un seul endroit le change partout.

**« Que se passe-t-il si une erreur imprévue arrive ? »**
`Programme.vb` branche `Application.ThreadException` : l'erreur est écrite dans `journal.txt` (`Journal.Ecrire`)
et un message poli s'affiche (`Journal.Signaler`). Les accès à la base et aux fichiers sont aussi dans des `Try…Catch`.

## 3. Modifications « en direct » à savoir faire

| Demande possible | Où | Quoi |
|---|---|---|
| Seuil d'alerte 75 % | `BudgetService.vb` | `SEUIL_ALERTE = 0.75` |
| Nouvelle catégorie de dépense | `Depense.vb` | ajouter au tableau `CATEGORIES` |
| Rappel à 72 h au lieu de 48 h | `FrmAccueil.vb` | `HEURES_RAPPEL = 72` |
| 5 essais de connexion | `FrmConnexion.vb` | `NB_ESSAIS_MAX = 5` |
| Mot de passe de 10 caractères minimum | `Securite.vb` | `LONGUEUR_MIN_MDP = 10` |
| Mention « Excellent » à partir de 18 | `CalculNotes.Mention` | ajouter `Case Is >= 18 : Return "Excellent"` en premier |
| Ajouter une filière | `Referentiels.vb` | ajouter au tableau `FILIERES` |
| Timer de rappel toutes les 10 min | Concepteur de `FrmAccueil`, `tmrRappel.Interval` | `600000` |

## 4. Les symboles Adinkra (originalité)

`Services/SymbolesAkan.vb` dessine chaque symbole avec GDI+ dans un carré de 100 × 100 que l'on agrandit
(`TranslateTransform` + `ScaleTransform`). Le motif Kente (`DessinerKente`) est une boucle `For … Step 28`
qui alterne quatre couleurs. Le contrôle `SymboleAdinkra` appelle simplement `SymbolesAkan.Dessiner` dans `OnPaint`.

| Module | Symbole | Signification |
|---|---|---|
| Accueil, logo | Adinkrahene | grandeur, leadership |
| Connexion | Eban (la clôture) | sécurité, protection |
| Profil | Akoma (le cœur) | patience, tolérance |
| Notes | Mate Masie | sagesse, connaissance |
| Simulateur | Aya (la fougère) | endurance, persévérance |
| Emploi du temps | Nkyinkyim | initiative, adaptabilité |
| Devoirs | Dame-Dame | intelligence, stratégie |
| Budget | Bese Saka | abondance |
| Annuaire | Nkonsonkonson (la chaîne) | unité, relations humaines |
| Sauvegarde | Sankofa | apprendre du passé |
| À propos | Osram ne Nsoromma | harmonie (le binôme) |

Les dessins sont des versions **stylisées** : dites-le au jury si on vous interroge sur leur fidélité.
