Imports System.Globalization
Imports System.Text

''' <summary>
''' Assistant intégré, 100 % hors ligne. Il fonctionne en 3 étapes, faciles à expliquer au jury :
'''  1. COMPRENDRE : la question est normalisée (TexteIA) puis on cherche son INTENTION par mots-clés
'''     (moyenne, budget, cours, tâches…) ;
'''  2. RECONNAÎTRE les éléments utiles : une matière, un contact, un nombre, un jour, une catégorie
'''     (avec tolérance aux fautes de frappe grâce à la distance de Levenshtein) ;
'''  3. RÉPONDRE avec les vrais calculs du projet (CalculNotes, BudgetService, Conseiller…).
''' Il garde en mémoire la dernière matière citée : « et pour avoir 14 ? » fonctionne après une question sur une matière.
''' </summary>
Public Class AssistantLocal
    Implements IAssistantIA

    Private ReadOnly fr As CultureInfo = CultureInfo.GetCultureInfo("fr-FR")
    Private derniereMatiere As BilanMatiere

    Public ReadOnly Property Nom As String Implements IAssistantIA.Nom
        Get
            Return "Assistant local (hors ligne)"
        End Get
    End Property

    Public Sub Oublier() Implements IAssistantIA.Oublier
        derniereMatiere = Nothing
    End Sub

    Public Function RepondreAsync(question As String, contexte As ContexteEtudiant) As Task(Of ReponseIA) Implements IAssistantIA.RepondreAsync
        Return Task.FromResult(Repondre(question, contexte))
    End Function

    ' ==================================================================
    '  1. Comprendre l'intention
    ' ==================================================================

    Public Function Repondre(question As String, ctx As ContexteEtudiant) As ReponseIA
        Dim q As String = TexteIA.Normaliser(question)
        If q = "" Then Return Aide()

        Dim matiere As BilanMatiere = TrouverMatiere(q, ctx)
        Dim nombre As Double? = TexteIA.ExtraireNombre(q)
        Dim questionGenerale As Boolean = TexteIA.ContientUn(q, "generale", "general", "globale", "toutes les matieres", "examens restants")
        If questionGenerale Then matiere = Nothing
        Dim suiteDeConversation As Boolean = matiere Is Nothing AndAlso Not questionGenerale AndAlso derniereMatiere IsNot Nothing AndAlso
                                             nombre.HasValue AndAlso TexteIA.Mots(q).Length <= 6 AndAlso
                                             TexteIA.ContientUn(q, "et ", "pour ", "si ", "avoir", "obtenir", "viser")
        If suiteDeConversation Then matiere = ctx.Bilans.FirstOrDefault(Function(b) b.Matiere.Id = derniereMatiere.Matiere.Id)
        If matiere IsNot Nothing Then derniereMatiere = matiere

        ' L'ordre compte : des intentions précises vers les plus générales.
        If TexteIA.ContientUn(q, "merci", "super", "parfait", "genial", "top") AndAlso q.Split(" "c).Length <= 4 Then
            Return Texte("Avec plaisir ! Je reste disponible si vous avez une autre question.", "Mes conseils du jour", "Plan de révision")
        End If
        If TexteIA.ContientUn(q, "aide", "que sais tu", "que peux tu", "tu sais faire", "comment ca marche", "fonctionnalite") Then Return Aide()
        If EstSalutation(q) Then Return Salutation(ctx)

        Dim moduleDemande As String = ModuleCite(q)
        If moduleDemande <> "" AndAlso TexteIA.ContientUn(q, "ouvr", "affich", "montre", "va ", "aller", "lance", "acceder") Then
            Return New ReponseIA With {.Texte = $"J'ouvre « {NomModule(moduleDemande)} » pour vous.", .ModuleAOuvrir = moduleDemande}
        End If

        If TexteIA.ContientUn(q, "plan", "planning", "programme de revision", "organiser", "quand reviser", "emploi du temps de revision", "reviser") AndAlso
           Not TexteIA.ContientUn(q, "prochain cours") Then
            Return PlanDeRevision(ctx)
        End If
        If TexteIA.ContientUn(q, "conseil", "analyse", "que dois je faire", "quoi faire", "priorite", "comment je vais", "bilan",
                              "situation", "resume", "recommand", "ameliorer", "progresser", "risque") Then
            Return ReponseConseils(ctx)
        End If
        If nombre.HasValue AndAlso nombre.Value <= 20 AndAlso
           TexteIA.ContientUn(q, "combien", "quelle note", "faut", "viser", "objectif", "avoir", "obtenir", "pour valider", "atteindre", "et pour", "si je veux") Then
            Return If(matiere IsNot Nothing, SimulationMatiere(matiere, nombre.Value), SimulationGenerale(ctx, nombre.Value))
        End If
        If TexteIA.ContientUn(q, "numero", "telephone", "tel ", "contact", "joindre", "appeler", "mail", "e mail", "email", "camarade") Then
            Return RechercheContact(q, ctx)
        End If
        If TexteIA.ContientUn(q, "cours", "emploi du temps", "salle", "classe", "amphi", "horaire") Then
            Return ReponseCours(q, ctx)
        End If
        If TexteIA.ContientUn(q, "rendre", "devoir", "tache", "expose", "projet", "retard", "echeance", "deadline", "a faire", "oubli") Then
            Return ReponseTaches(q, ctx)
        End If
        If TexteIA.ContientUn(q, "budget", "depens", "argent", "solde", "fcfa", "reste", "economi", "achat", "cout", "revenu", "bourse") OrElse
           CategorieCitee(q) <> "" Then
            Return ReponseBudget(q, ctx)
        End If
        If TexteIA.ContientUn(q, "moyenne", "note", "mention", "valid", "resultat", "matiere", "examen", "faible", "fort", "meilleur", "pire") Then
            Return If(matiere IsNot Nothing, DetailMatiere(matiere), ReponseMoyenne(ctx))
        End If
        If matiere IsNot Nothing Then Return DetailMatiere(matiere)
        Dim contact As Contact = TrouverContact(q, ctx)
        If contact IsNot Nothing Then Return FicheContact(contact)

        Return Texte("Je n'ai pas bien compris. Je peux vous parler de vos notes, de votre emploi du temps, de vos devoirs, " &
                     "de votre budget ou de vos camarades. Essayez par exemple :",
                     "Quelle est ma moyenne ?", "Combien faut-il en Électronique pour avoir 12 ?", "Qu'est-ce que je dois rendre ?", "Combien j'ai dépensé en transport ?")
    End Function

    ' ==================================================================
    '  2. Reconnaître les éléments de la question
    ' ==================================================================

    ''' <summary>La matière dont les mots ressemblent le plus aux mots de la question.</summary>
    Private Function TrouverMatiere(q As String, ctx As ContexteEtudiant) As BilanMatiere
        Dim motsQuestion As List(Of String) = TexteIA.MotsUtiles(q)
        Dim meilleure As BilanMatiere = Nothing
        Dim meilleurScore As Integer = 0
        For Each b As BilanMatiere In ctx.Bilans
            Dim motsMatiere = TexteIA.Mots(TexteIA.Normaliser(b.Libelle)).Where(Function(m) m.Length >= 2 AndAlso m <> "de" AndAlso m <> "des" AndAlso m <> "et").ToList()
            Dim score As Integer = motsQuestion.Where(Function(mq) motsMatiere.Any(Function(mm) TexteIA.Ressemble(mq, mm))).Count()
            If score > meilleurScore Then
                meilleurScore = score
                meilleure = b
            End If
        Next
        Return meilleure
    End Function

    Private Function TrouverContact(q As String, ctx As ContexteEtudiant) As Contact
        Dim motsQuestion As List(Of String) = TexteIA.MotsUtiles(q).Where(Function(m) m.Length >= 3).ToList()
        If motsQuestion.Count = 0 Then Return Nothing
        Return ctx.Contacts.
            Select(Function(c) New With {.Contact = c, .Score = motsQuestion.Where(Function(mq)
                                                                                       Return TexteIA.Mots(TexteIA.Normaliser(c.Nom & " " & c.Prenom)).Any(Function(mc) mc.Length >= 3 AndAlso TexteIA.Ressemble(mq, mc))
                                                                                   End Function).Count()}).
            Where(Function(x) x.Score > 0).OrderByDescending(Function(x) x.Score).Select(Function(x) x.Contact).FirstOrDefault()
    End Function

    ''' <summary>Catégorie de dépense citée (« moto », « taxi » → Transport ; « crédit » → Internet / crédit…).</summary>
    Private Function CategorieCitee(q As String) As String
        Dim dictionnaire As New Dictionary(Of String, String()) From {
            {"Transport", {"transport", "moto", "taxi", "essence", "carburant", "bus", "zemidjan", "deplacement"}},
            {"Repas", {"repas", "manger", "nourriture", "restaurant", "resto", "cantine", "dejeuner", "diner"}},
            {"Logement", {"logement", "loyer", "chambre", "maison", "electricite", "eau"}},
            {"Internet / crédit", {"internet", "credit", "data", "forfait", "connexion", "mega", "unite"}},
            {"Fournitures / photocopies", {"fourniture", "photocopie", "cahier", "livre", "stylo", "impression"}},
            {"Santé", {"sante", "medicament", "pharmacie", "hopital", "medecin"}},
            {"Loisirs", {"loisir", "sortie", "cinema", "sport", "fete"}},
            {"Famille", {"famille", "parents"}}}
        For Each kv In dictionnaire
            If TexteIA.ContientUn(q, kv.Value) Then Return kv.Key
        Next
        Return ""
    End Function

    Private Function ModuleCite(q As String) As String
        If TexteIA.ContientUn(q, "simulateur") Then Return "Simulateur"
        If TexteIA.ContientUn(q, "matieres") Then Return "Matieres"
        If TexteIA.ContientUn(q, "note", "moyenne", "releve") Then Return "Notes"
        If TexteIA.ContientUn(q, "emploi du temps", "cours", "planning") Then Return "EmploiDuTemps"
        If TexteIA.ContientUn(q, "tache", "devoir", "examen") Then Return "Taches"
        If TexteIA.ContientUn(q, "budget", "depense", "operation") Then Return "Budget"
        If TexteIA.ContientUn(q, "annuaire", "contact", "promotion") Then Return "Contacts"
        Return ""
    End Function

    Private Shared Function NomModule(cle As String) As String
        Select Case cle
            Case "Simulateur" : Return "Simulateur d'objectif"
            Case "Matieres" : Return "Mes matières"
            Case "Notes" : Return "Notes et moyennes"
            Case "EmploiDuTemps" : Return "Emploi du temps"
            Case "Taches" : Return "Devoirs et examens"
            Case "Budget" : Return "Budget"
            Case "Contacts" : Return "Annuaire"
            Case Else : Return cle
        End Select
    End Function

    Private Shared Function EstSalutation(q As String) As Boolean
        Dim salutations As String() = {"bonjour", "bonsoir", "salut", "hello", "coucou", "akwaaba", "yo", "hey", "cc", "ca va"}
        Return q.Split(" "c).Length <= 4 AndAlso salutations.Any(Function(s) (" " & q & " ").Contains(" " & s & " "))
    End Function

    ' ==================================================================
    '  3. Répondre avec les calculs du projet
    ' ==================================================================

    Private Function Aide() As ReponseIA
        Return Texte("Je suis votre assistant MonCampus. Je fonctionne sans internet, avec vos propres données. Je peux :" & Environment.NewLine &
                     "• calculer votre moyenne et la note à viser à un examen ;" & Environment.NewLine &
                     "• vous dire votre prochain cours ou vos cours d'un jour ;" & Environment.NewLine &
                     "• lister ce que vous devez rendre et vos retards ;" & Environment.NewLine &
                     "• suivre votre budget et vos dépenses par catégorie ;" & Environment.NewLine &
                     "• retrouver le numéro d'un camarade ;" & Environment.NewLine &
                     "• analyser votre situation et vous proposer un plan de révision.",
                     "Mes conseils du jour", "Plan de révision", "Mon prochain cours", "Combien il me reste ?")
    End Function

    Private Function Salutation(ctx As ContexteEtudiant) As ReponseIA
        Dim salut As String = If(ctx.Maintenant.Hour < 18, "Bonjour", "Bonsoir")
        Dim conseils As List(Of Conseil) = Conseiller.Analyser(ctx)
        Dim sb As New StringBuilder($"{salut} {ctx.Utilisateur.Prenom} ! ")
        Dim urgents = conseils.Where(Function(c) c.Niveau >= NiveauConseil.Attention).ToList()
        If urgents.Count = 0 Then
            sb.Append("Tout est sous contrôle aujourd'hui. Que puis-je faire pour vous ?")
        Else
            sb.Append($"Point important : {urgents(0).Titre.ToLower(fr)}. {urgents(0).Texte}")
        End If
        Return Texte(sb.ToString(), "Mes conseils du jour", "Mon prochain cours", "Qu'est-ce que je dois rendre ?")
    End Function

    Private Function ReponseConseils(ctx As ContexteEtudiant) As ReponseIA
        Dim liste As List(Of Conseil) = Conseiller.Analyser(ctx)
        Dim sb As New StringBuilder("Voici mon analyse de votre situation :")
        For Each c As Conseil In liste.Take(6)
            Dim marque As String = If(c.Niveau = NiveauConseil.Urgent, "⚠ ", If(c.Niveau = NiveauConseil.Bravo, "✔ ", "• "))
            sb.AppendLine().Append($"{marque}{c.Titre} - {c.Texte}")
        Next
        Return Texte(sb.ToString(), "Plan de révision", "Quelle est ma moyenne ?", "Combien il me reste ?")
    End Function

    Private Function PlanDeRevision(ctx As ContexteEtudiant) As ReponseIA
        Dim plan As List(Of SeanceRevision) = Conseiller.PlanRevision(ctx, 8)
        If plan.Count = 0 Then
            Return Texte("Je ne peux pas encore préparer de plan : ajoutez vos matières (et idéalement vos notes et votre emploi du temps).")
        End If
        Dim sb As New StringBuilder($"Voici un plan de {TexteIA.Pluriel(plan.Count, "séance")} d'une heure pour les 7 prochains jours, placées dans vos créneaux libres " &
                                    "(les matières fragiles et à fort coefficient passent en premier) :")
        For Each groupe In plan.GroupBy(Function(s) s.Jour)
            sb.AppendLine().Append($"{groupe.Key.ToString("dddd dd/MM", fr)} :")
            For Each s As SeanceRevision In groupe
                sb.AppendLine().Append($"   • {s.Debut}-{s.Fin}  {s.Matiere}  ({s.Raison})")
            Next
        Next
        sb.AppendLine().AppendLine().Append("Astuce : faites une pause de 30 minutes entre deux séances et terminez par 10 minutes d'exercices sans le cours.")
        Return Texte(sb.ToString(), "Mes conseils du jour", "Qu'est-ce que je dois rendre ?")
    End Function

    Private Function ReponseMoyenne(ctx As ContexteEtudiant) As ReponseIA
        If Not ctx.MoyenneGenerale.HasValue Then
            Return New ReponseIA With {.Texte = "Vous n'avez pas encore de note. Ajoutez vos matières puis vos notes : je calculerai votre moyenne.", .ModuleAOuvrir = ""}
        End If
        Dim m As Double = ctx.MoyenneGenerale.Value
        Dim notees = ctx.Bilans.Where(Function(b) b.ANotes).OrderByDescending(Function(b) b.Moyenne.Value).ToList()
        Dim sb As New StringBuilder($"Votre moyenne générale est de {m.ToString("F2", fr)}/20 : mention {CalculNotes.Mention(m)}.")
        sb.Append($" {notees.Where(Function(b) b.EstValidee).Count()} matière(s) validée(s) sur {notees.Count}.")
        If notees.Count >= 2 Then
            sb.AppendLine().Append($"Point fort : {notees.First().Libelle} ({notees.First().Moyenne.Value.ToString("F2", fr)}). ")
            sb.Append($"Point faible : {notees.Last().Libelle} ({notees.Last().Moyenne.Value.ToString("F2", fr)}).")
        End If
        Dim provisoires As Integer = notees.Where(Function(b) Not b.NoteExamen.HasValue).Count()
        If provisoires > 0 Then sb.AppendLine().Append($"Attention : {provisoires} moyenne(s) sont provisoires (examen pas encore noté).")
        Return Texte(sb.ToString(), $"Combien faut-il en {notees.Last().Libelle} pour avoir 10 ?", "Mes conseils du jour", "Plan de révision")
    End Function

    Private Function DetailMatiere(b As BilanMatiere) As ReponseIA
        If Not b.ANotes Then
            Return Texte($"{b.Libelle} (coef. {b.Coefficient}) n'a pas encore de note. L'examen compte pour {b.Matiere.PoidsExamen.ToString("P0", fr)} de la moyenne.")
        End If
        Dim sb As New StringBuilder($"{b.Libelle} (coef. {b.Coefficient}) : devoirs {b.DevoirsTexte}, examen {b.ExamenTexte}.")
        sb.AppendLine().Append($"Moyenne : {b.Moyenne.Value.ToString("F2", fr)}/20 - {b.Statut}.")
        If Not b.NoteExamen.HasValue Then
            Dim pour10 As ResultatSimulation = CalculNotes.SimulerObjectif(b, 10)
            Dim pour12 As ResultatSimulation = CalculNotes.SimulerObjectif(b, 12)
            sb.AppendLine().Append($"Pour valider (10) : {TexteSimulation(pour10)}")
            sb.AppendLine().Append($"Pour 12 : {TexteSimulation(pour12)}")
        End If
        Return Texte(sb.ToString(), $"Et pour avoir 14 ?", "Plan de révision", "Ouvre mes notes")
    End Function

    Private Function SimulationMatiere(b As BilanMatiere, objectif As Double) As ReponseIA
        Dim sim As ResultatSimulation = CalculNotes.SimulerObjectif(b, objectif)
        Dim calcul As String = ""
        If sim.Etat = EtatObjectif.Atteignable AndAlso b.MoyenneDevoirs.HasValue Then
            Dim p As Double = b.Matiere.PoidsExamen
            calcul = $"{Environment.NewLine}Calcul (RG3.6) : ({objectif.ToString("0.##", fr)} − {(1 - p).ToString("0.##", fr)} × {b.MoyenneDevoirs.Value.ToString("F2", fr)}) ÷ {p.ToString("0.##", fr)} = {sim.NoteNecessaire.ToString("F2", fr)}"
        End If
        Return Texte($"{b.Libelle}, objectif {objectif.ToString("0.##", fr)} : {sim.Message}{calcul}",
                     $"Et pour avoir {Math.Min(20, objectif + 2).ToString("0", fr)} ?", "Plan de révision", "Ouvre le simulateur")
    End Function

    Private Function SimulationGenerale(ctx As ContexteEtudiant, objectif As Double) As ReponseIA
        Dim sim As ResultatSimulation = CalculNotes.SimulerObjectifGeneral(ctx.Bilans, objectif)
        Return Texte($"Objectif de moyenne générale {objectif.ToString("0.##", fr)} : {sim.Message}" & Environment.NewLine &
                     "(Précisez une matière pour un calcul matière par matière, ex. « combien en Électronique pour 12 ».)",
                     "Mes conseils du jour", "Plan de révision")
    End Function

    Private Function TexteSimulation(sim As ResultatSimulation) As String
        Select Case sim.Etat
            Case EtatObjectif.DejaAssure : Return "déjà assuré."
            Case EtatObjectif.Impossible : Return $"impossible (maximum atteignable {sim.MeilleureMoyenne.ToString("F2", fr)})."
            Case Else : Return $"au moins {sim.NoteNecessaire.ToString("F2", fr)}/20 à l'examen."
        End Select
    End Function

    Private Function ReponseCours(q As String, ctx As ContexteEtudiant) As ReponseIA
        If ctx.Cours.Count = 0 Then
            Return New ReponseIA With {.Texte = "Votre emploi du temps est vide. Je l'ouvre pour que vous ajoutiez vos cours.", .ModuleAOuvrir = "EmploiDuTemps"}
        End If
        ' Un jour précis ?
        Dim jours As String() = {"", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi"}
        Dim jour As Integer = -1
        Dim libelleJour As String = ""
        If TexteIA.ContientUn(q, "aujourd hui", "ce jour", "today") Then
            jour = CInt(ctx.Maintenant.DayOfWeek) : libelleJour = "aujourd'hui"
        ElseIf TexteIA.ContientUn(q, "apres demain") Then
            jour = CInt(ctx.Maintenant.AddDays(2).DayOfWeek) : libelleJour = "après-demain"
        ElseIf TexteIA.ContientUn(q, "demain") Then
            jour = CInt(ctx.Maintenant.AddDays(1).DayOfWeek) : libelleJour = "demain"
        Else
            For i As Integer = 1 To 6
                If TexteIA.ContientUn(q, jours(i)) Then jour = i : libelleJour = $"le {jours(i)}"
            Next
        End If

        If jour >= 0 Then
            Dim liste As List(Of Cours) = ctx.CoursDuJour(jour)
            If liste.Count = 0 Then Return Texte($"Aucun cours {libelleJour}. Profitez-en pour réviser !", "Plan de révision")
            Dim sb As New StringBuilder($"Vos cours {libelleJour} :")
            For Each c As Cours In liste
                sb.AppendLine().Append($"• {c.HeureDebut}-{c.HeureFin}  {c.LibelleMatiere}  (salle {If(c.Salle = "", "non précisée", c.Salle)})")
            Next
            Return Texte(sb.ToString(), "Mon prochain cours", "Plan de révision")
        End If

        ' Sinon : le prochain cours (RG1.1)
        Dim prochain As Cours = ctx.Cours.OrderBy(Function(c) c.ProchaineOccurrence(ctx.Maintenant)).First()
        Dim quand As Date = prochain.ProchaineOccurrence(ctx.Maintenant)
        Dim dans As TimeSpan = quand - ctx.Maintenant
        Dim delai As String = If(dans.TotalHours < 1, $"dans {CInt(dans.TotalMinutes)} min",
                              If(dans.TotalHours < 24, $"dans {CInt(Math.Floor(dans.TotalHours))} h {dans.Minutes:00}", Conseiller.QuandTexte(quand, ctx.Maintenant)))
        Return Texte($"Votre prochain cours : {prochain.LibelleMatiere}, {Conseiller.QuandTexte(quand, ctx.Maintenant)} de {prochain.HeureDebut} à {prochain.HeureFin}, " &
                     $"salle {If(prochain.Salle = "", "non précisée", prochain.Salle)} ({delai}).",
                     "Mes cours demain", "Qu'est-ce que je dois rendre ?")
    End Function

    Private Function ReponseTaches(q As String, ctx As ContexteEtudiant) As ReponseIA
        Dim aFaire = ctx.Taches.Where(Function(t) Not t.EstTerminee).OrderBy(Function(t) t.DateLimite).ToList()
        If aFaire.Count = 0 Then Return Texte("Aucune tâche en attente : bravo, vous êtes à jour !", "Plan de révision")
        Dim retards = aFaire.Where(Function(t) t.EstEnRetard).ToList()
        Dim semaine = aFaire.Where(Function(t) t.EstCetteSemaine).ToList()
        Dim sb As New StringBuilder()
        If TexteIA.ContientUn(q, "retard") Then
            If retards.Count = 0 Then Return Texte("Aucune tâche en retard. Continuez comme ça !", "Qu'est-ce que je dois rendre ?")
            sb.Append($"{TexteIA.Pluriel(retards.Count, "tâche")} en retard :")
            For Each t As Tache In retards
                sb.AppendLine().Append($"• {t.Titre} ({t.TypeTache}) - prévue {t.DateLimite.ToString("dddd dd/MM", fr)}")
            Next
            Return New ReponseIA With {.Texte = sb.ToString(), .Suggestions = New List(Of String) From {"Ouvre mes tâches", "Plan de révision"}}
        End If
        sb.Append($"Cette semaine : {TexteIA.Pluriel(semaine.Count, "tâche")} à rendre")
        sb.Append(If(retards.Count > 0, $", et {retards.Count} en retard (à traiter en premier) :", " :"))
        For Each t As Tache In retards.Concat(semaine).Take(8)
            sb.AppendLine().Append($"• {Conseiller.QuandTexte(t.DateLimite, ctx.Maintenant)} - {t.Titre} ({t.TypeTache}{If(t.LibelleMatiere <> "", ", " & t.LibelleMatiere, "")}) - priorité {t.PrioriteTexte.ToLower(fr)}")
        Next
        If semaine.Count = 0 AndAlso retards.Count = 0 Then
            Dim suivante As Tache = aFaire.First()
            sb.Clear().Append($"Rien à rendre cette semaine. Prochaine échéance : « {suivante.Titre} » le {suivante.DateLimite.ToString("dddd d MMMM", fr)}.")
        End If
        Return Texte(sb.ToString(), "Mes tâches en retard", "Plan de révision", "Ouvre mes tâches")
    End Function

    Private Function ReponseBudget(q As String, ctx As ContexteEtudiant) As ReponseIA
        Dim categorie As String = CategorieCitee(q)
        If categorie <> "" Then
            Dim total As Decimal = ctx.OperationsDuMois.OfType(Of Depense)().Where(Function(o) o.Categorie = categorie).Sum(Function(o) o.Montant)
            Dim avant As Decimal = ctx.OperationsMoisPrecedent.OfType(Of Depense)().Where(Function(o) o.Categorie = categorie).Sum(Function(o) o.Montant)
            Dim part As String = If(ctx.Budget.Depenses > 0, $", soit {(total / ctx.Budget.Depenses).ToString("P0", fr)} de vos dépenses", "")
            Return Texte($"Ce mois-ci, vous avez dépensé {total.ToString("N0", fr)} FCFA en « {categorie} »{part}. " &
                         $"Le mois dernier : {avant.ToString("N0", fr)} FCFA.", "Combien il me reste ?", "Mes conseils du jour")
        End If
        Dim u As Utilisateur = ctx.Utilisateur
        Dim b As BilanBudget = ctx.Budget
        Dim sb As New StringBuilder($"Ce mois-ci : {b.Depenses.ToString("N0", fr)} FCFA de dépenses et {b.Revenus.ToString("N0", fr)} FCFA de revenus (solde {b.Solde.ToString("N0", fr)} FCFA).")
        If u.BudgetMensuel > 0 Then
            Dim reste As Decimal = u.BudgetMensuel - b.Depenses
            Dim aujourdhui As Date = ctx.Maintenant.Date
            Dim joursRestants As Integer = Date.DaysInMonth(aujourdhui.Year, aujourdhui.Month) - aujourdhui.Day + 1
            sb.AppendLine().Append($"Budget : {u.BudgetMensuel.ToString("N0", fr)} FCFA, utilisé à {b.Pourcentage.ToString("P0", fr)}. ")
            If reste >= 0 Then
                sb.Append($"Il reste {reste.ToString("N0", fr)} FCFA, soit environ {(reste / joursRestants).ToString("N0", fr)} FCFA par jour pendant {joursRestants} jour(s).")
            Else
                sb.Append($"Budget dépassé de {(-reste).ToString("N0", fr)} FCFA.")
            End If
            Dim proj = Conseiller.ProjectionFinDeMois(ctx)
            sb.AppendLine().Append($"Projection fin de mois au rythme actuel (loyer compté une seule fois) : {proj.FinDeMois.ToString("N0", fr)} FCFA.")
        Else
            sb.AppendLine().Append("Astuce : définissez un budget mensuel dans « Mon profil » pour recevoir des alertes.")
        End If
        Dim top = BudgetService.DepensesParCategorie(ctx.OperationsDuMois).FirstOrDefault()
        If top.Key IsNot Nothing Then sb.AppendLine().Append($"Plus gros poste : {top.Key} ({top.Value.ToString("N0", fr)} FCFA).")
        Return Texte(sb.ToString(), "Combien j'ai dépensé en transport ?", "Mes conseils du jour", "Ouvre le budget")
    End Function

    Private Function RechercheContact(q As String, ctx As ContexteEtudiant) As ReponseIA
        Dim c As Contact = TrouverContact(q, ctx)
        If c IsNot Nothing Then Return FicheContact(c)
        If ctx.Contacts.Count = 0 Then Return New ReponseIA With {.Texte = "Votre annuaire est vide. Je l'ouvre pour que vous ajoutiez vos camarades.", .ModuleAOuvrir = "Contacts"}
        Return Texte($"Je n'ai pas trouvé ce camarade parmi vos {ctx.Contacts.Count} contacts. Donnez-moi son nom ou son prénom, ex. « numéro de Ouédraogo ».", "Ouvre l'annuaire")
    End Function

    Private Function FicheContact(c As Contact) As ReponseIA
        Dim sb As New StringBuilder($"{c.NomComplet} : {c.TelephoneAffiche}")
        If c.Email <> "" Then sb.Append($" - {c.Email}")
        If c.Filiere <> "" Then sb.Append($" ({c.Filiere})")
        Return Texte(sb.ToString() & ".", "Ouvre l'annuaire")
    End Function

    Private Shared Function Texte(contenu As String, ParamArray suggestions As String()) As ReponseIA
        Return New ReponseIA With {.Texte = contenu, .Suggestions = suggestions.ToList()}
    End Function

End Class
