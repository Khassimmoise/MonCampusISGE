Imports System.Globalization
Imports System.Text

''' <summary>Importance d'un conseil (sert à trier et à choisir la couleur).</summary>
Public Enum NiveauConseil
    Bravo = 0
    Info = 1
    Attention = 2
    Urgent = 3
End Enum

''' <summary>Un conseil produit par l'analyse (Conseiller.Analyser).</summary>
Public Class Conseil
    Public Property Niveau As NiveauConseil = NiveauConseil.Info
    Public Property Titre As String = ""
    Public Property Texte As String = ""
    ''' <summary>Module à ouvrir pour agir : "Notes", "Taches", "Budget", "EmploiDuTemps" ou "".</summary>
    Public Property ModuleCible As String = ""

    Public ReadOnly Property Couleur As Color
        Get
            Select Case Niveau
                Case NiveauConseil.Urgent : Return Theme.Rouge
                Case NiveauConseil.Attention : Return Theme.Orange
                Case NiveauConseil.Bravo : Return Theme.Vert
                Case Else : Return Color.FromArgb(46, 74, 139)
            End Select
        End Get
    End Property

    Public Overrides Function ToString() As String
        Return $"{Titre} : {Texte}"
    End Function
End Class

''' <summary>Une séance du plan de révision proposé par l'assistant.</summary>
Public Class SeanceRevision
    Public Property Jour As Date
    Public Property Debut As String = ""
    Public Property Fin As String = ""
    Public Property Matiere As String = ""
    Public Property Raison As String = ""
End Class

''' <summary>
''' « Photographie » des données de l'étudiant connecté, chargée une fois via les repositories
''' (aucune requête SQL ici : on respecte l'architecture). L'assistant et le conseiller travaillent dessus.
''' </summary>
Public Class ContexteEtudiant

    Public Property Utilisateur As Utilisateur
    Public Property Maintenant As Date = Date.Now
    Public Property Bilans As New List(Of BilanMatiere)
    Public Property MoyenneGenerale As Double?
    Public Property Cours As New List(Of Cours)
    Public Property Taches As New List(Of Tache)
    Public Property OperationsDuMois As New List(Of Operation)
    Public Property OperationsMoisPrecedent As New List(Of Operation)
    Public Property Contacts As New List(Of Contact)
    Public Property Budget As BilanBudget

    Public Shared Function Charger() As ContexteEtudiant
        Dim ctx As New ContexteEtudiant With {.Utilisateur = Session.UtilisateurConnecte, .Maintenant = Date.Now}
        ctx.Bilans = CalculNotes.CalculerBilans(MatiereRepository.ListerTout(), NoteRepository.ListerToutes())
        ctx.MoyenneGenerale = CalculNotes.MoyenneGenerale(ctx.Bilans)
        ctx.Cours = CoursRepository.ListerTout()
        ctx.Taches = TacheRepository.ListerTout()
        Dim aujourdhui As Date = ctx.Maintenant.Date
        ctx.OperationsDuMois = OperationRepository.ListerParMois(aujourdhui.Year, aujourdhui.Month)
        Dim precedent As Date = aujourdhui.AddMonths(-1)
        ctx.OperationsMoisPrecedent = OperationRepository.ListerParMois(precedent.Year, precedent.Month)
        ctx.Contacts = ContactRepository.ListerTout()
        ctx.Budget = BudgetService.CalculerBilan(ctx.OperationsDuMois, ctx.Utilisateur.BudgetMensuel)
        Return ctx
    End Function

    ''' <summary>Matières notées, de la plus fragile (impact = coefficient × écart à 10) à la plus solide.</summary>
    Public Function MatieresFragiles() As List(Of BilanMatiere)
        Return Bilans.Where(Function(b) b.ANotes AndAlso b.Moyenne.Value < 10).
                      OrderByDescending(Function(b) b.Coefficient * (10 - b.Moyenne.Value)).ToList()
    End Function

    ''' <summary>Cours d'un jour donné (1 = lundi … 6 = samedi), dans l'ordre des heures.</summary>
    Public Function CoursDuJour(jour As Integer) As List(Of Cours)
        Return Cours.Where(Function(c) c.Jour = jour).OrderBy(Function(c) c.HeureDebut).ToList()
    End Function

    ''' <summary>
    ''' Résumé texte des données, envoyé au modèle de langage local (Ollama) pour qu'il réponde
    ''' avec les VRAIES données de l'étudiant. Rien ne sort de l'ordinateur.
    ''' </summary>
    Public Function ResumePourModele() As String
        Dim fr As CultureInfo = CultureInfo.GetCultureInfo("fr-FR")
        Dim sb As New StringBuilder()
        sb.AppendLine($"Étudiant : {Utilisateur.Prenom} {Utilisateur.Nom}, filière {Utilisateur.Filiere}, niveau {Utilisateur.Niveau}.")
        sb.AppendLine($"Date et heure actuelles : {Maintenant.ToString("dddd d MMMM yyyy HH:mm", fr)}.")
        sb.AppendLine(If(MoyenneGenerale.HasValue,
                         $"Moyenne générale : {MoyenneGenerale.Value.ToString("F2", fr)}/20 (mention {CalculNotes.Mention(MoyenneGenerale.Value)}).",
                         "Moyenne générale : pas encore de note."))
        sb.AppendLine("Matières (coefficient ; moyenne des devoirs ; examen ; moyenne ; statut ; poids de l'examen) :")
        For Each b As BilanMatiere In Bilans
            sb.AppendLine($"- {b.Libelle} (coef {b.Coefficient}) ; devoirs {b.DevoirsTexte} ; examen {b.ExamenTexte} ; moyenne {b.MoyenneTexte} ; {b.Statut} ; poids examen {b.Matiere.PoidsExamen:P0}")
        Next
        sb.AppendLine("Emploi du temps :")
        For Each c As Cours In Cours.OrderBy(Function(x) x.Jour).ThenBy(Function(x) x.HeureDebut)
            sb.AppendLine($"- {c.NomJour} {c.HeureDebut}-{c.HeureFin} : {c.LibelleMatiere} (salle {If(c.Salle = "", "?", c.Salle)})")
        Next
        sb.AppendLine("Tâches non terminées :")
        For Each t As Tache In Taches.Where(Function(x) Not x.EstTerminee).OrderBy(Function(x) x.DateLimite).Take(15)
            sb.AppendLine($"- {t.DateLimite.ToString("ddd dd/MM", fr)} : {t.Titre} ({t.TypeTache}, priorité {t.PrioriteTexte}) - {t.Statut}")
        Next
        sb.AppendLine($"Budget mensuel : {Utilisateur.BudgetMensuel.ToString("N0", fr)} FCFA ; dépensé ce mois : {Budget.Depenses.ToString("N0", fr)} FCFA ; revenus : {Budget.Revenus.ToString("N0", fr)} FCFA ; solde : {Budget.Solde.ToString("N0", fr)} FCFA.")
        For Each kv In BudgetService.DepensesParCategorie(OperationsDuMois)
            sb.AppendLine($"- {kv.Key} : {kv.Value.ToString("N0", fr)} FCFA")
        Next
        sb.AppendLine($"Annuaire : {Contacts.Count} contact(s).")
        Return sb.ToString()
    End Function

End Class
