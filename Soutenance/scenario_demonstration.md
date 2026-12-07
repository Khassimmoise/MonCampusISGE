# Scénario de démonstration imposé (7 minutes) - aide-mémoire

Préparation : base de démonstration fraîche (supprimer `%LOCALAPPDATA%\MonCampusISGE\moncampus.db` la veille :
le compte demo est recréé au lancement, avec des dates calculées à partir du jour J).

| # | Action | Ce qu'on montre / dit |
|---|---|---|
| 1 | Lancer l'exe publié, taper `demo` / `faux1234`, puis `demo` / `Demo2026!` | « Il reste 2 essais » ; au 3e échec l'appli se ferme (F0.3). Fenêtre de rappel 48 h (F4.5) |
| 2 | Tableau de bord | 4 cartes + 2 graphiques ; symbole du jour ; barre d'état (utilisateur, date) |
| 3 | Notes > Électronique > Examen 14 > Ajouter | Moyenne 12,40, statut Validée, la moyenne générale bouge. Simulateur : objectif 12 → 13,33 (avant d'ajouter l'examen) |
| 4 | Emploi du temps > Ajouter > Lundi 09:00-11:00 | « Ce créneau chevauche le cours de Électronique (08:00-10:00) » |
| 5 | Budget > Ajouter une dépense de 4 000 | Alerte orange (≈ 82 %) puis une de 15 000 → rouge ; graphique mis à jour |
| 6 | Devoirs > filtre « En retard » | lignes rouges ; « Pour aujourd'hui » en orange |
| 7 | Annuaire > taper « oued » | 3 OUEDRAOGO ; Exporter CSV > ouvrir dans Excel (accents OK) |
| 8 | Études > Imprimer le relevé > Microsoft Print to PDF | PDF avec bande Kente et symbole Mate Masie |
| 9 | Opération : montant `-500` ; note `21` ; lettres dans le téléphone | Le « - », les lettres et le « 1 » de 21 sont refusés à la frappe (info-bulle) ; montant vide → ErrorProvider |
| 10 (bonus) | Ctrl+I : « combien faut-il en électronique pour avoir 12 » puis « et pour 14 ? », puis « plan de révision » | L'assistant IA, hors ligne, répond avec le calcul RG3.6 et place les séances dans les créneaux libres |

Astuce : dans le simulateur, faire la démo **avant** d'ajouter l'examen (après, il affiche « Examen déjà noté »).
