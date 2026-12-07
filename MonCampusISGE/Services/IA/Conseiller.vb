Imports System.Globalization

''' <summary>
''' L'« intelligence » de MonCampus : des règles d'expert appliquées aux données de l'étudiant.
''' Tout est calculé sur l'ordinateur (aucune connexion) et chaque conseil s'explique par un calcul
''' déjà vu dans le projet (moyennes RG3.3, simulateur RG3.6, budget RG5.4, retards RG4.2).
''' </summary>
Public Module Conseiller

    Private ReadOnly fr As CultureInfo = CultureInfo.GetCultureInfo("fr-FR")

    ''' <summary>Tous les conseils du moment, du plus urgent au plus encourageant.</summary>
    Public Function Analyser(ctx As ContexteEtudiant) As List(Of Conseil)
        Dim conseils As New List(Of Conseil)
        AnalyserTaches(ctx, conseils)
        AnalyserNotes(ctx, conseils)
        AnalyserBudget(ctx, conseils)
        AnalyserEmploiDuTemps(ctx, conseils)
        If conseils.Count = 0 Then
            conseils.Add(New Conseil With {.Niveau = NiveauConseil.Info, .Titre = "Bienvenue",
                         .Texte = "Ajoutez vos matières, vos cours et vos dépenses : je pourrai alors vous conseiller."})
        End If
        Return conseils.OrderByDescending(Function(c) c.Niveau).ToList()
    End Function

    ' ------------------------------------------------------------------
    '  Tâches : retards et échéances proches
    ' ------------------------------------------------------------------

    Private Sub AnalyserTaches(ctx As ContexteEtudiant, conseils As List(Of Conseil))
        Dim enRetard = ctx.Taches.Where(Function(t) t.EstEnRetard).OrderByDescending(Function(t) t.Priorite).ThenBy(Function(t) t.DateLimite).ToList()
        If enRetard.Count > 0 Then
            conseils.Add(New Conseil With {
                .Niveau = NiveauConseil.Urgent, .ModuleCible = "Taches",
                .Titre = $"{TexteIA.Pluriel(enRetard.Count, "tâche")} en retard",
                .Texte = $"Commencez par « {enRetard(0).Titre} » ({enRetard(0).Statut.ToLower(fr)}), puis marquez-la comme terminée."})
        End If

        Dim bientot = ctx.Taches.Where(Function(t) Not t.EstTerminee AndAlso Not t.EstEnRetard AndAlso
                                           t.DateLimite.Date <= ctx.Maintenant.Date.AddDays(2)).
                                 OrderBy(Function(t) t.DateLimite).ToList()
        If bientot.Count > 0 Then
            Dim t As Tache = bientot(0)
            conseils.Add(New Conseil With {
                .Niveau = NiveauConseil.Attention, .ModuleCible = "Taches",
                .Titre = "À rendre très bientôt",
                .Texte = $"« {t.Titre} » est à rendre {QuandTexte(t.DateLimite, ctx.Maintenant)}" &
                         If(bientot.Count > 1, $" (et {TexteIA.Pluriel(bientot.Count - 1, "autre tâche", "autres tâches")} sous 48 h).", ".")})
        End If

        ' Examen proche dans une matière fragile : on dit quelle note viser.
        For Each t As Tache In ctx.Taches.Where(Function(x) Not x.EstTerminee AndAlso x.TypeTache = "Examen" AndAlso x.MatiereId.HasValue AndAlso
                                                    x.DateLimite.Date >= ctx.Maintenant.Date AndAlso x.DateLimite.Date <= ctx.Maintenant.Date.AddDays(14))
            Dim tache As Tache = t
            Dim bilan As BilanMatiere = ctx.Bilans.FirstOrDefault(Function(b) b.Matiere.Id = tache.MatiereId.Value)
            If bilan Is Nothing OrElse bilan.NoteExamen.HasValue Then Continue For
            Dim sim As ResultatSimulation = CalculNotes.SimulerObjectif(bilan, 10)
            If sim.Etat = EtatObjectif.Atteignable AndAlso sim.NoteNecessaire >= 8 Then
                conseils.Add(New Conseil With {
                    .Niveau = NiveauConseil.Attention, .ModuleCible = "Notes",
                    .Titre = $"Examen de {bilan.Libelle} {QuandTexte(t.DateLimite, ctx.Maintenant)}",
                    .Texte = $"Il vous faut au moins {sim.NoteNecessaire.ToString("F2", fr)}/20 pour valider : prévoyez des séances de révision dès maintenant."})
            End If
        Next
    End Sub

    ' ------------------------------------------------------------------
    '  Notes : matières à risque, marge de sécurité, mention suivante
    ' ------------------------------------------------------------------

    Private Sub AnalyserNotes(ctx As ContexteEtudiant, conseils As List(Of Conseil))
        If Not ctx.MoyenneGenerale.HasValue Then
            If ctx.Bilans.Count > 0 Then
                conseils.Add(New Conseil With {.Niveau = NiveauConseil.Info, .ModuleCible = "Notes", .Titre = "Pas encore de note",
                             .Texte = "Saisissez vos premières notes : je calculerai votre moyenne et la note à viser à chaque examen."})
            End If
            Return
        End If

        For Each b As BilanMatiere In ctx.MatieresFragiles().Take(2)
            If b.NoteExamen.HasValue Then
                conseils.Add(New Conseil With {.Niveau = NiveauConseil.Attention, .ModuleCible = "Notes",
                             .Titre = $"{b.Libelle} non validée",
                             .Texte = $"Moyenne définitive {b.Moyenne.Value.ToString("F2", fr)}/20 (coef. {b.Coefficient}) : renseignez-vous sur la session de rattrapage."})
                Continue For
            End If
            Dim sim As ResultatSimulation = CalculNotes.SimulerObjectif(b, 10)
            Select Case sim.Etat
                Case EtatObjectif.Atteignable
                    conseils.Add(New Conseil With {.Niveau = NiveauConseil.Attention, .ModuleCible = "Notes",
                                 .Titre = $"Priorité : {b.Libelle}",
                                 .Texte = $"{b.Moyenne.Value.ToString("F2", fr)} de moyenne (coef. {b.Coefficient}). Visez au moins {sim.NoteNecessaire.ToString("F2", fr)}/20 à l'examen pour valider."})
                Case EtatObjectif.Impossible
                    conseils.Add(New Conseil With {.Niveau = NiveauConseil.Urgent, .ModuleCible = "Notes",
                                 .Titre = $"{b.Libelle} en danger",
                                 .Texte = $"Même avec 20 à l'examen, la moyenne plafonnerait à {sim.MeilleureMoyenne.ToString("F2", fr)}. Parlez-en vite à votre enseignant."})
            End Select
        Next

        ' Matières « justes » : validées mais sans marge de sécurité
        Dim justes = ctx.Bilans.Where(Function(b) b.ANotes AndAlso Not b.NoteExamen.HasValue AndAlso
                                          b.Moyenne.Value >= 10 AndAlso b.Moyenne.Value < 11).ToList()
        If justes.Count > 0 Then
            Dim b As BilanMatiere = justes.OrderByDescending(Function(x) x.Coefficient).First()
            Dim sim As ResultatSimulation = CalculNotes.SimulerObjectif(b, 12)
            If sim.Etat = EtatObjectif.Atteignable Then
                conseils.Add(New Conseil With {.Niveau = NiveauConseil.Info, .ModuleCible = "Notes",
                             .Titre = $"{b.Libelle} : peu de marge",
                             .Texte = $"Moyenne provisoire {b.Moyenne.Value.ToString("F2", fr)}. Avec {sim.NoteNecessaire.ToString("F2", fr)} à l'examen, vous assurez 12."})
            End If
        End If

        ' Mention suivante (simulateur global, bonus F3.8)
        Dim m As Double = ctx.MoyenneGenerale.Value
        Dim seuils As Double() = {10, 12, 14, 16}
        Dim prochain As Double = seuils.FirstOrDefault(Function(s) s > m)
        If prochain > 0 Then
            Dim sim As ResultatSimulation = CalculNotes.SimulerObjectifGeneral(ctx.Bilans, prochain)
            If sim.Etat = EtatObjectif.Atteignable Then
                conseils.Add(New Conseil With {.Niveau = If(m < 10, NiveauConseil.Attention, NiveauConseil.Info), .ModuleCible = "Notes",
                             .Titre = If(m < 10, "Objectif : la moyenne", $"Objectif : mention {CalculNotes.Mention(prochain)}"),
                             .Texte = $"Moyenne actuelle {m.ToString("F2", fr)}. Il faudrait {sim.NoteNecessaire.ToString("F2", fr)}/20 de moyenne aux examens restants pour atteindre {prochain}."})
            End If
        End If
        If m >= 12 Then
            Dim validees As Integer = ctx.Bilans.Where(Function(b) b.EstValidee).Count()
            conseils.Add(New Conseil With {.Niveau = NiveauConseil.Bravo, .ModuleCible = "Notes", .Titre = "Bravo !",
                         .Texte = $"Mention {CalculNotes.Mention(m)} avec {m.ToString("F2", fr)} de moyenne et {validees} matière(s) validée(s). Continuez ainsi."})
        End If
    End Sub

    ' ------------------------------------------------------------------
    '  Budget : projection de fin de mois, reste à vivre, catégorie en hausse
    ' ------------------------------------------------------------------

    Private Sub AnalyserBudget(ctx As ContexteEtudiant, conseils As List(Of Conseil))
        Dim budget As Decimal = ctx.Utilisateur.BudgetMensuel
        If budget <= 0 Then Return
        Dim aujourdhui As Date = ctx.Maintenant.Date
        Dim depenses As Decimal = ctx.Budget.Depenses
        Dim joursRestants As Integer = Date.DaysInMonth(aujourdhui.Year, aujourdhui.Month) - aujourdhui.Day + 1
        Dim reste As Decimal = budget - depenses

        If reste < 0 Then
            conseils.Add(New Conseil With {.Niveau = NiveauConseil.Urgent, .ModuleCible = "Budget", .Titre = "Budget dépassé",
                         .Texte = $"Vous avez dépassé votre budget de {(-reste).ToString("N0", fr)} FCFA. Limitez-vous à l'essentiel (transport, repas) jusqu'à la fin du mois."})
        Else
            Dim proj = ProjectionFinDeMois(ctx)
            Dim parJour As Decimal = Math.Floor(reste / joursRestants / 25D) * 25D       ' arrondi à 25 FCFA
            If proj.FinDeMois > budget AndAlso aujourdhui.Day >= 5 Then
                conseils.Add(New Conseil With {.Niveau = NiveauConseil.Attention, .ModuleCible = "Budget", .Titre = "Attention au rythme des dépenses",
                             .Texte = $"À {proj.MoyenneJour.ToString("N0", fr)} FCFA par jour (hors loyer), vous finiriez le mois à {proj.FinDeMois.ToString("N0", fr)} FCFA. " &
                                      $"Pour tenir, ne dépassez pas {parJour.ToString("N0", fr)} FCFA par jour."})
            Else
                conseils.Add(New Conseil With {.Niveau = NiveauConseil.Bravo, .ModuleCible = "Budget", .Titre = "Budget sous contrôle",
                             .Texte = $"Il vous reste {reste.ToString("N0", fr)} FCFA, soit {parJour.ToString("N0", fr)} FCFA par jour jusqu'à la fin du mois."})
            End If
        End If

        ' Catégorie qui dépasse déjà le total du mois précédent
        Dim precedent = BudgetService.DepensesParCategorie(ctx.OperationsMoisPrecedent).ToDictionary(Function(kv) kv.Key, Function(kv) kv.Value)
        For Each kv In BudgetService.DepensesParCategorie(ctx.OperationsDuMois)
            Dim avant As Decimal
            If precedent.TryGetValue(kv.Key, avant) AndAlso avant > 0 AndAlso kv.Value > avant * 1.2D AndAlso kv.Value - avant >= 2000D Then
                conseils.Add(New Conseil With {.Niveau = NiveauConseil.Info, .ModuleCible = "Budget", .Titre = $"Dépenses « {kv.Key} » en hausse",
                             .Texte = $"{kv.Value.ToString("N0", fr)} FCFA ce mois-ci contre {avant.ToString("N0", fr)} FCFA le mois dernier (+{(kv.Value / avant - 1D).ToString("P0", fr)})."})
                Exit For
            End If
        Next
    End Sub

    ''' <summary>
    ''' Projection « intelligente » de fin de mois : les dépenses fixes payées une fois par mois (loyer)
    ''' ne sont pas multipliées par le nombre de jours, contrairement aux dépenses courantes (repas, transport…).
    ''' </summary>
    Public Function ProjectionFinDeMois(ctx As ContexteEtudiant) As (MoyenneJour As Decimal, FinDeMois As Decimal)
        Return BudgetService.Projection(ctx.OperationsDuMois, ctx.Maintenant.Date, ctx.Maintenant.Date)
    End Function

    ' ------------------------------------------------------------------
    '  Emploi du temps : créneau libre aujourd'hui
    ' ------------------------------------------------------------------

    Private Sub AnalyserEmploiDuTemps(ctx As ContexteEtudiant, conseils As List(Of Conseil))
        If ctx.Cours.Count = 0 Then Return
        Dim jour As Integer = CInt(ctx.Maintenant.DayOfWeek)
        If jour = 0 Then
            conseils.Add(New Conseil With {.Niveau = NiveauConseil.Info, .Titre = "Dimanche : préparez la semaine",
                         .Texte = "Demandez-moi « plan de révision » : je place vos séances dans les créneaux libres de la semaine."})
            Return
        End If
        Dim debutMin As String = If(ctx.Maintenant.Hour >= 8, ctx.Maintenant.AddMinutes(30 - ctx.Maintenant.Minute Mod 30).ToString("HH:mm"), "08:00")
        Dim libre = CreneauxLibres(ctx, jour, debutMin, "19:00").FirstOrDefault(Function(c) Minutes(c.Fin) - Minutes(c.Debut) >= 90)
        If libre.Debut Is Nothing Then Return
        Dim fragile As BilanMatiere = ctx.MatieresFragiles().FirstOrDefault()
        conseils.Add(New Conseil With {.Niveau = NiveauConseil.Info, .ModuleCible = "EmploiDuTemps", .Titre = "Créneau libre aujourd'hui",
                     .Texte = $"Vous êtes libre de {libre.Debut} à {libre.Fin}" &
                              If(fragile IsNot Nothing, $" : idéal pour réviser {fragile.Libelle}.", " : un bon moment pour avancer vos devoirs.")})
    End Sub

    ' ------------------------------------------------------------------
    '  Plan de révision de la semaine
    ' ------------------------------------------------------------------

    ''' <summary>
    ''' Répartit des séances d'une heure dans les créneaux libres des 7 prochains jours.
    ''' Priorité d'une matière = coefficient × (écart à 12 + 1), augmentée si un examen approche :
    ''' plus une matière est fragile et importante, plus elle reçoit de séances.
    ''' </summary>
    Public Function PlanRevision(ctx As ContexteEtudiant, Optional heuresSemaine As Integer = 8) As List(Of SeanceRevision)
        Dim plan As New List(Of SeanceRevision)
        If ctx.Bilans.Count = 0 Then Return plan

        ' 1. Priorité de chaque matière
        Dim priorites As New Dictionary(Of BilanMatiere, Double)
        For Each b As BilanMatiere In ctx.Bilans
            Dim bilan As BilanMatiere = b
            Dim score As Double = b.Coefficient * If(b.ANotes, Math.Max(0, 12 - b.Moyenne.Value) + 1, 2)
            If b.NoteExamen.HasValue Then score *= If(b.EstValidee, 0.2, 0.6)    ' examen passé : validé, ou rattrapage à préparer
            Dim examenProche As Boolean = ctx.Taches.Any(Function(t) Not t.EstTerminee AndAlso t.MatiereId.HasValue AndAlso
                                                                t.MatiereId.Value = bilan.Matiere.Id AndAlso
                                                                t.DateLimite.Date >= ctx.Maintenant.Date AndAlso
                                                                t.DateLimite.Date <= ctx.Maintenant.Date.AddDays(10))
            If examenProche Then score *= 1.6
            priorites(b) = score
        Next
        Dim total As Double = priorites.Values.Sum()
        If total <= 0 Then Return plan

        ' 2. Nombre de séances par matière (proportionnel à la priorité)
        Dim restantes As Dictionary(Of BilanMatiere, Double) = priorites.ToDictionary(Function(kv) kv.Key, Function(kv) kv.Value / total * heuresSemaine)

        ' 3. Placement dans les créneaux libres (au plus 2 séances par jour, jamais la même matière deux fois de suite)
        Dim premierJour As Date = If(ctx.Maintenant.Hour < 16, ctx.Maintenant.Date, ctx.Maintenant.Date.AddDays(1))
        For d As Integer = 0 To 6
            Dim jourDate As Date = premierJour.AddDays(d)
            Dim numJour As Integer = CInt(jourDate.DayOfWeek)
            Dim heureMin As String = If(jourDate = ctx.Maintenant.Date, ctx.Maintenant.AddHours(1).ToString("HH:00"), "08:00")
            Dim seancesDuJour As Integer = 0
            Dim derniere As BilanMatiere = Nothing
            Dim creneaux = If(numJour = 0,
                              {("09:00", "12:00"), ("15:00", "18:00")}.Where(Function(c) String.CompareOrdinal(c.Item1, heureMin) >= 0).Select(Function(c) (Debut:=c.Item1, Fin:=c.Item2)).ToList(),
                              CreneauxLibres(ctx, numJour, heureMin, "20:00"))
            For Each creneau In creneaux
                Dim debut As Integer = Minutes(creneau.Debut)
                While debut + 60 <= Minutes(creneau.Fin) AndAlso seancesDuJour < 2 AndAlso plan.Count < heuresSemaine
                    If debut < 14 * 60 AndAlso debut + 60 > 12 * 60 Then      ' pause déjeuner (12 h - 14 h) respectée
                        debut = 14 * 60
                        Continue While
                    End If
                    Dim dernierePrise As BilanMatiere = derniere
                    Dim choix = restantes.Where(Function(kv) kv.Value > 0.25 AndAlso kv.Key IsNot dernierePrise).
                                          OrderByDescending(Function(kv) kv.Value).FirstOrDefault()
                    If choix.Key Is Nothing Then Exit While
                    plan.Add(New SeanceRevision With {
                        .Jour = jourDate, .Debut = HeureTexte(debut), .Fin = HeureTexte(debut + 60),
                        .Matiere = choix.Key.Libelle, .Raison = RaisonPriorite(choix.Key)})
                    restantes(choix.Key) -= 1
                    derniere = choix.Key
                    seancesDuJour += 1
                    debut += 90        ' 1 h de travail + 30 min de pause
                End While
            Next
        Next
        Return plan
    End Function

    Private Function RaisonPriorite(b As BilanMatiere) As String
        If Not b.ANotes Then Return $"pas encore de note, coef. {b.Coefficient}"
        Return $"moyenne {b.Moyenne.Value.ToString("F2", fr)}, coef. {b.Coefficient}"
    End Function

    ' ------------------------------------------------------------------
    '  Outils sur les heures « HH:mm »
    ' ------------------------------------------------------------------

    ''' <summary>Créneaux sans cours d'un jour, entre deux heures.</summary>
    Public Function CreneauxLibres(ctx As ContexteEtudiant, jour As Integer, debut As String, fin As String) As List(Of (Debut As String, Fin As String))
        Dim libres As New List(Of (Debut As String, Fin As String))
        Dim curseur As Integer = Minutes(debut)
        For Each c As Cours In ctx.CoursDuJour(jour)
            If Minutes(c.HeureFin) <= curseur Then Continue For
            If Minutes(c.HeureDebut) > curseur Then libres.Add((HeureTexte(curseur), c.HeureDebut))
            curseur = Math.Max(curseur, Minutes(c.HeureFin))
        Next
        If curseur < Minutes(fin) Then libres.Add((HeureTexte(curseur), fin))
        Return libres
    End Function

    Public Function Minutes(heure As String) As Integer
        Dim parties As String() = heure.Split(":"c)
        Return CInt(parties(0)) * 60 + CInt(parties(1))
    End Function

    Public Function HeureTexte(minutes As Integer) As String
        Return $"{minutes \ 60:00}:{minutes Mod 60:00}"
    End Function

    ''' <summary>« aujourd'hui », « demain », « mardi 09/12 ».</summary>
    Public Function QuandTexte(d As Date, maintenant As Date) As String
        Dim ecart As Integer = (d.Date - maintenant.Date).Days
        If ecart = 0 Then Return "aujourd'hui"
        If ecart = 1 Then Return "demain"
        If ecart = -1 Then Return "hier"
        Return d.ToString("dddd dd/MM", fr)
    End Function

End Module
