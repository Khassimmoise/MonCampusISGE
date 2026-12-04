# Base de démonstration

Le cahier des charges demande le fichier `moncampus.db` avec le compte **demo / Demo2026!** dans ce dossier.

L'application crée ce compte **automatiquement** au premier lancement (module `Donnees/DonneesDemo.vb`) :
8 matières, 26 notes, 16 cours, 13 tâches (dont 2 en retard et 5 cette semaine), 40 opérations sur 2 mois, 16 contacts.
Les dates sont calculées à partir du jour du lancement.

Pour déposer la base :
1. Lancer l'application une fois (F5 dans Visual Studio).
2. Fermer l'application.
3. Copier `%LOCALAPPDATA%\MonCampusISGE\moncampus.db` dans ce dossier `Demo/`.

(Tapez `%LOCALAPPDATA%\MonCampusISGE` dans la barre d'adresse de l'Explorateur Windows.)
