Imports System.Globalization

''' <summary>
''' M1 — Tableau de bord : la fenêtre principale.
''' En quelques secondes, l'étudiant voit sa moyenne, son prochain cours, ce qu'il doit rendre
''' et son budget du mois. Les cartes sont recalculées à chaque retour d'un autre module (F1.7).
''' </summary>
Public Class FrmAccueil

    Private Const HEURES_RAPPEL As Integer = 48
    Private ReadOnly culture As New CultureInfo("fr-FR")
    Private ReadOnly tachesDejaSignalees As New HashSet(Of Integer)

    ''' <summary>Vrai si l'utilisateur a choisi « Se déconnecter » (retour à l'écran de connexion).</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property Deconnexion As Boolean

    ''' <summary>Le tableau de bord fait défiler son propre panneau (pnlContenu) plutôt que toute la fenêtre.</summary>
    Protected Overrides ReadOnly Property DefilerSiTropPetit As Boolean
        Get
            Return False
        End Get
    End Property

    Public Sub New()
        InitializeComponent()
        ' Ordre d'empilement pour l'amarrage (Dock) : le contrôle d'indice le plus grand est placé en premier.
        ' Résultat de haut en bas : menu, bandeau Kente, barre d'outils, contenu ; barre d'état en bas.
        Controls.SetChildIndex(stsEtat, 4)
        Controls.SetChildIndex(mnuPrincipal, 3)
        Controls.SetChildIndex(pnlBandeau, 2)
        Controls.SetChildIndex(tlsAcces, 1)
        Controls.SetChildIndex(pnlContenu, 0)
    End Sub

    ' ==================================================================
    '  Ouverture et fermeture
    ' ==================================================================

    Private Sub FrmAccueil_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim u As Utilisateur = Session.UtilisateurConnecte
        lblUtilisateur.Text = $"Connecté(e) : {u.NomComplet}  •  {u.Filiere}  •  {u.Niveau}"
        mnuThemeSombre.Checked = Theme.Sombre
        icoNotification.Icon = If(Icon, SystemIcons.Information)
        AppliquerIcones()
        DisposerElements()
        ActualiserTableauDeBord()
        tmrHorloge.Start()
        tmrRappel.Start()
    End Sub

    Private Sub FrmAccueil_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        AfficherFenetreRappel()     ' F4.5 : rappel à la connexion
    End Sub

    Private Sub FrmAccueil_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmrRappel.Stop()
        tmrHorloge.Stop()
        icoNotification.Visible = False    ' sinon l'icône reste dans la barre des tâches
    End Sub

    Private Sub FrmAccueil_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.F5 Then ActualiserTableauDeBord()
    End Sub

    ''' <summary>Icônes Adinkra des menus et de la barre d'outils (dessinées, pas de fichiers image).</summary>
    Private Sub AppliquerIcones()
        Dim couleur As Color = If(Theme.Sombre, Theme.Dore, Theme.Noir)
        tsbNotes.Image = SymbolesAkan.CreerImage(SymboleAkan.MateMasie, 24, couleur)
        tsbEmploiDuTemps.Image = SymbolesAkan.CreerImage(SymboleAkan.Nkyinkyim, 24, couleur)
        tsbTaches.Image = SymbolesAkan.CreerImage(SymboleAkan.DameDame, 24, couleur)
        tsbBudget.Image = SymbolesAkan.CreerImage(SymboleAkan.BeseSaka, 24, couleur)
        tsbContacts.Image = SymbolesAkan.CreerImage(SymboleAkan.Nkonsonkonson, 24, couleur)
        tsbActualiser.Image = SymbolesAkan.CreerImage(SymboleAkan.Sankofa, 24, couleur)
        tsbAssistant.Image = SymbolesAkan.CreerImage(SymboleAkan.Nsoromma, 24, Theme.Dore)
        mnuAssistant.Image = SymbolesAkan.CreerImage(SymboleAkan.Nsoromma, 16, Theme.Dore)
        mnuConseilsIA.Image = mnuAssistant.Image
        mnuPlanRevision.Image = SymbolesAkan.CreerImage(SymboleAkan.Nkyinkyim, 16, Theme.Dore)
        mnuProfil.Image = SymbolesAkan.CreerImage(SymboleAkan.Akoma, 16, Theme.Rouge)
        mnuSauvegarder.Image = SymbolesAkan.CreerImage(SymboleAkan.Sankofa, 16, Theme.Vert)
        mnuMatieres.Image = SymbolesAkan.CreerImage(SymboleAkan.MateMasie, 16, Theme.Vert)
        mnuNotes.Image = mnuMatieres.Image
        mnuSimulateur.Image = SymbolesAkan.CreerImage(SymboleAkan.Aya, 16, Theme.Vert)
        mnuEmploiDuTemps.Image = SymbolesAkan.CreerImage(SymboleAkan.Nkyinkyim, 16, Theme.Vert)
        mnuTaches.Image = SymbolesAkan.CreerImage(SymboleAkan.DameDame, 16, Theme.Vert)
        mnuBudgetMois.Image = SymbolesAkan.CreerImage(SymboleAkan.BeseSaka, 16, Theme.Dore)
        mnuContacts.Image = SymbolesAkan.CreerImage(SymboleAkan.Nkonsonkonson, 16, Theme.Vert)
        mnuSymboles.Image = SymbolesAkan.CreerImage(SymboleAkan.Adinkrahene, 16, Theme.Dore)
        mnuAPropos.Image = SymbolesAkan.CreerImage(SymboleAkan.OsramNeNsoromma, 16, Theme.Dore)
    End Sub

    ' ==================================================================
    '  Mise en page : les cartes et graphiques suivent la taille de la fenêtre
    ' ==================================================================

    Private Sub pnlContenu_Resize(sender As Object, e As EventArgs) Handles pnlContenu.Resize
        DisposerElements()
    End Sub

    Private Sub DisposerElements()
        Const MARGE As Integer = 20, ECART As Integer = 15
        Dim largeur As Integer = Math.Max(900, pnlContenu.ClientSize.Width) - 2 * MARGE
        ' Ligne d'accueil : salutation à gauche, conseil de l'assistant IA à droite
        Dim largeurSalut As Integer = CInt(largeur * 0.48)
        lblSalutation.SetBounds(MARGE, 12, largeurSalut, 34)
        lblSymboleDuJour.SetBounds(MARGE + 2, 46, largeurSalut, 22)
        cnsConseil.SetBounds(MARGE + largeurSalut + ECART, 6, largeur - largeurSalut - ECART, 68)
        Dim largeurCarte As Integer = (largeur - 3 * ECART) \ 4
        Dim cartes As CarteIndicateur() = {crtMoyenne, crtProchainCours, crtARendre, crtBudget}
        For i As Integer = 0 To cartes.Length - 1
            cartes(i).SetBounds(MARGE + i * (largeurCarte + ECART), 80, largeurCarte, 150)
        Next
        Dim largeurGraphique As Integer = (largeur - ECART) \ 2
        Dim hauteurGraphique As Integer = Math.Max(260, pnlContenu.ClientSize.Height - 248 - MARGE)
        graDepenses.SetBounds(MARGE, 248, largeurGraphique, hauteurGraphique)
        graMoyennes.SetBounds(MARGE + largeurGraphique + ECART, 248, largeurGraphique, hauteurGraphique)
    End Sub

    ' ==================================================================
    '  Le tableau de bord (F1.2 à F1.8)
    ' ==================================================================

    Public Sub ActualiserTableauDeBord()
        Try
            AfficherSalutation()
            AfficherMoyenne()
            AfficherProchainCours()
            AfficherTaches()
            AfficherBudget()
            AfficherConseilsIA()
            lblDate.Text = Date.Now.ToString("dddd d MMMM yyyy  HH:mm", culture)
        Catch ex As Exception
            Journal.Signaler(ex, "Le tableau de bord n'a pas pu être mis à jour.")
        End Try
    End Sub

    ''' <summary>Bonus F1.8 : message selon l'heure + symbole Adinkra du jour.</summary>
    Private Sub AfficherSalutation()
        Dim salut As String = If(Date.Now.Hour < 18, "Bonjour", "Bonsoir")
        lblSalutation.Text = $"{salut} {Session.UtilisateurConnecte.Prenom}, Akwaaba !"
        Dim symboles = [Enum].GetValues(GetType(SymboleAkan)).Cast(Of SymboleAkan)().ToList()
        Dim symboleDuJour As SymboleAkan = symboles(Date.Today.DayOfYear Mod symboles.Count)
        lblSymboleDuJour.Text = $"Symbole du jour - {SymbolesAkan.Description(symboleDuJour)}"
    End Sub

    Private Sub AfficherMoyenne()
        Dim bilans As List(Of BilanMatiere) = CalculNotes.CalculerBilans(MatiereRepository.ListerTout(), NoteRepository.ListerToutes())
        Dim moyenne As Double? = CalculNotes.MoyenneGenerale(bilans)
        If Not moyenne.HasValue Then
            ' RG1.2 : un message d'invitation plutôt qu'une erreur
            crtMoyenne.Valeur = "-"
            crtMoyenne.CouleurValeur = Color.Empty
            crtMoyenne.Detail = "Ajoutez vos matières et vos notes pour voir votre moyenne."
        Else
            Dim notees = bilans.Where(Function(b) b.ANotes).ToList()
            crtMoyenne.Valeur = $"{moyenne.Value:F2} / 20"
            crtMoyenne.CouleurValeur = If(moyenne.Value >= 10, Theme.Vert, Theme.Rouge)
            crtMoyenne.Detail = $"Mention {CalculNotes.Mention(moyenne.Value)}{Environment.NewLine}" &
                                $"{notees.Where(Function(b) b.EstValidee).Count()} matière(s) sur {notees.Count} à 10 ou plus"
        End If
        crtMoyenne.CouleurAccent = Theme.Vert

        ' Graphique des moyennes par matière (couleur de chaque matière)
        graMoyennes.DefinirDonnees(bilans.Where(Function(b) b.ANotes).
            Select(Function(b) New ElementGraphique(b.Libelle, b.Moyenne.Value, b.Matiere.CouleurAffichage)))
    End Sub

    ''' <summary>RG1.1 : premier cours après maintenant ; sinon celui de la semaine suivante.</summary>
    Private Sub AfficherProchainCours()
        Dim maintenant As Date = Date.Now
        Dim cours As List(Of Cours) = CoursRepository.ListerTout()
        crtProchainCours.CouleurAccent = Color.FromArgb(46, 74, 139)
        If cours.Count = 0 Then
            crtProchainCours.Valeur = "-"
            crtProchainCours.Detail = "Ajoutez vos cours dans l'emploi du temps."
            Return
        End If
        Dim prochain As Cours = cours.OrderBy(Function(c) c.ProchaineOccurrence(maintenant)).First()
        Dim quand As Date = prochain.ProchaineOccurrence(maintenant)
        Dim ecart As Integer = (quand.Date - maintenant.Date).Days
        Dim jourTexte As String = If(ecart = 0, "Aujourd'hui", If(ecart = 1, "Demain", prochain.NomJour))
        crtProchainCours.Valeur = prochain.LibelleMatiere
        crtProchainCours.Detail = $"{jourTexte} de {prochain.HeureDebut} à {prochain.HeureFin}{Environment.NewLine}" &
                                  $"Salle : {If(prochain.Salle = "", "non précisée", prochain.Salle)}"
    End Sub

    Private Sub AfficherTaches()
        Dim taches As List(Of Tache) = TacheRepository.ListerTout()
        Dim aRendre As Integer = taches.Where(Function(t) Not t.EstTerminee AndAlso t.EstCetteSemaine).Count()
        Dim enRetard As Integer = taches.Where(Function(t) t.EstEnRetard).Count()
        If taches.Count = 0 Then
            crtARendre.Valeur = "-"
            crtARendre.CouleurValeur = Color.Empty
            crtARendre.CouleurAccent = Theme.Dore
            crtARendre.Detail = "Ajoutez vos devoirs et examens pour ne rien oublier."
            Return
        End If
        crtARendre.Valeur = $"{aRendre} cette semaine"
        crtARendre.Detail = If(enRetard > 0, $"{enRetard} tâche(s) EN RETARD !", "Aucune tâche en retard.")
        crtARendre.CouleurValeur = If(enRetard > 0, Theme.Rouge, Color.Empty)
        crtARendre.CouleurAccent = If(enRetard > 0, Theme.Rouge, Theme.Vert)
    End Sub

    Private Sub AfficherBudget()
        Dim u As Utilisateur = Session.UtilisateurConnecte
        Dim operations As List(Of Operation) = OperationRepository.ListerParMois(Date.Today.Year, Date.Today.Month)
        Dim bilan As BilanBudget = BudgetService.CalculerBilan(operations, u.BudgetMensuel)

        crtBudget.Valeur = $"{bilan.Depenses:N0} FCFA"
        If u.BudgetMensuel > 0 Then
            crtBudget.Detail = $"dépensés sur {u.BudgetMensuel:N0} ({bilan.Pourcentage:P0}){Environment.NewLine}Solde du mois : {bilan.Solde:N0}"
        Else
            crtBudget.Detail = "Définissez votre budget mensuel dans « Mon profil »."
        End If
        prgBudget.Value = CInt(Math.Min(100, bilan.Pourcentage * 100))
        Select Case bilan.Alerte
            Case NiveauAlerte.Depasse
                crtBudget.CouleurAccent = Theme.Rouge : crtBudget.CouleurValeur = Theme.Rouge
            Case NiveauAlerte.Attention
                crtBudget.CouleurAccent = Theme.Orange : crtBudget.CouleurValeur = Theme.Orange
            Case Else
                crtBudget.CouleurAccent = Theme.Dore : crtBudget.CouleurValeur = Color.Empty
        End Select

        Dim parCategorie = BudgetService.DepensesParCategorie(operations)
        graDepenses.TexteCentre = $"{bilan.Depenses:N0}{Environment.NewLine}FCFA"
        graDepenses.DefinirDonnees(parCategorie.Select(Function(kv) New ElementGraphique(kv.Key, CDbl(kv.Value))))
    End Sub

    ''' <summary>Conseils de l'assistant IA (analyse locale, instantanée et hors ligne).</summary>
    Private Sub AfficherConseilsIA()
        Try
            cnsConseil.DefinirConseils(Conseiller.Analyser(ContexteEtudiant.Charger()))
        Catch ex As Exception
            Journal.Ecrire(ex, "Conseils de l'assistant")
            cnsConseil.DefinirConseils(Nothing)
        End Try
    End Sub

    ' ==================================================================
    '  Rappels des tâches (F4.5)
    ' ==================================================================

    Private Sub AfficherFenetreRappel()
        Try
            Dim taches As List(Of Tache) = TacheRepository.ListerARendre(HEURES_RAPPEL)
            For Each t As Tache In taches
                tachesDejaSignalees.Add(t.Id)
            Next
            If taches.Count = 0 Then Return
            Using f As New FrmRappel()
                f.Remplir(taches)
                f.ShowDialog(Me)
            End Using
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible d'afficher les rappels.")
        End Try
    End Sub

    ''' <summary>Toutes les 30 minutes : notification pour les nouvelles tâches à rendre sous 48 h.</summary>
    Private Sub tmrRappel_Tick(sender As Object, e As EventArgs) Handles tmrRappel.Tick
        Try
            Dim taches As List(Of Tache) = TacheRepository.ListerARendre(HEURES_RAPPEL)
            Dim nouvelles = taches.Where(Function(t) Not tachesDejaSignalees.Contains(t.Id)).ToList()
            If taches.Count > 0 Then
                lblNotification.Text = $"Rappel ({Date.Now:HH:mm}) : {taches.Count} tâche(s) à rendre sous 48 h - {taches.First().Titre}"
            Else
                lblNotification.Text = ""
            End If
            If nouvelles.Count = 0 Then Return
            For Each t As Tache In nouvelles
                tachesDejaSignalees.Add(t.Id)
            Next
            icoNotification.Visible = True
            icoNotification.ShowBalloonTip(10000, "MonCampus ISGE : à rendre bientôt",
                                           String.Join(Environment.NewLine, nouvelles.Select(Function(t) $"{t.DateLimite:dd/MM} - {t.Titre}")),
                                           ToolTipIcon.Info)
        Catch ex As Exception
            Journal.Ecrire(ex, "Vérification des rappels")
        End Try
    End Sub

    Private Sub tmrHorloge_Tick(sender As Object, e As EventArgs) Handles tmrHorloge.Tick
        lblDate.Text = Date.Now.ToString("dddd d MMMM yyyy  HH:mm", culture)
        cnsConseil.Suivant()          ' un nouveau conseil chaque minute
        Try
            AfficherProchainCours()
        Catch ex As Exception
            Journal.Ecrire(ex, "Horloge du tableau de bord")
        End Try
    End Sub

    Private Sub icoNotification_BalloonTipClicked(sender As Object, e As EventArgs) Handles icoNotification.BalloonTipClicked, icoNotification.DoubleClick
        WindowState = FormWindowState.Normal
        Activate()
        OuvrirModule(New FrmTaches())
    End Sub

    ' ==================================================================
    '  Navigation vers les modules
    ' ==================================================================

    ''' <summary>Ouvre une fenêtre de module puis met à jour l'accueil à son retour (F1.7).</summary>
    Private Sub OuvrirModule(fenetre As Form)
        Using fenetre
            fenetre.ShowDialog(Me)
        End Using
        ActualiserTableauDeBord()
    End Sub

    Private Sub mnuMatieres_Click(sender As Object, e As EventArgs) Handles mnuMatieres.Click
        OuvrirModule(New FrmMatieres())
    End Sub

    Private Sub Notes_Click(sender As Object, e As EventArgs) Handles mnuNotes.Click, tsbNotes.Click
        OuvrirModule(New FrmNotes())
    End Sub

    Private Sub mnuSimulateur_Click(sender As Object, e As EventArgs) Handles mnuSimulateur.Click
        OuvrirModule(New FrmSimulateur())
    End Sub

    Private Sub mnuReleve_Click(sender As Object, e As EventArgs) Handles mnuReleve.Click
        Try
            Dim bilans = CalculNotes.CalculerBilans(MatiereRepository.ListerTout(), NoteRepository.ListerToutes())
            Impression.ApercuReleve(Me, bilans)
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible d'imprimer le relevé.")
        End Try
    End Sub

    Private Sub EmploiDuTemps_Click(sender As Object, e As EventArgs) Handles mnuEmploiDuTemps.Click, tsbEmploiDuTemps.Click
        OuvrirModule(New FrmEmploiDuTemps())
    End Sub

    Private Sub Taches_Click(sender As Object, e As EventArgs) Handles mnuTaches.Click, tsbTaches.Click
        OuvrirModule(New FrmTaches())
    End Sub

    Private Sub Budget_Click(sender As Object, e As EventArgs) Handles mnuBudgetMois.Click, tsbBudget.Click
        OuvrirModule(New FrmBudget())
    End Sub

    Private Sub mnuNouvelleOperation_Click(sender As Object, e As EventArgs) Handles mnuNouvelleOperation.Click
        OuvrirModule(New FrmOperation())
    End Sub

    Private Sub Contacts_Click(sender As Object, e As EventArgs) Handles mnuContacts.Click, tsbContacts.Click
        OuvrirModule(New FrmContacts())
    End Sub

    ' --- Assistant IA ---
    Private Sub Assistant_Click(sender As Object, e As EventArgs) Handles mnuAssistant.Click, tsbAssistant.Click, cnsConseil.OuvrirAssistant
        OuvrirModule(New FrmAssistant())
    End Sub

    Private Sub mnuConseilsIA_Click(sender As Object, e As EventArgs) Handles mnuConseilsIA.Click
        OuvrirModule(New FrmAssistant() With {.QuestionInitiale = "Mes conseils du jour"})
    End Sub

    Private Sub mnuPlanRevision_Click(sender As Object, e As EventArgs) Handles mnuPlanRevision.Click
        OuvrirModule(New FrmAssistant() With {.QuestionInitiale = "Fais-moi un plan de révision"})
    End Sub

    Private Sub tsbActualiser_Click(sender As Object, e As EventArgs) Handles tsbActualiser.Click
        ActualiserTableauDeBord()
    End Sub

    Private Sub mnuProfil_Click(sender As Object, e As EventArgs) Handles mnuProfil.Click
        OuvrirModule(New FrmProfil())
        lblUtilisateur.Text = $"Connecté(e) : {Session.UtilisateurConnecte.NomComplet}  •  {Session.UtilisateurConnecte.Filiere}  •  {Session.UtilisateurConnecte.Niveau}"
    End Sub

    Private Sub mnuSymboles_Click(sender As Object, e As EventArgs) Handles mnuSymboles.Click
        OuvrirModule(New FrmSymboles())
    End Sub

    Private Sub mnuAPropos_Click(sender As Object, e As EventArgs) Handles mnuAPropos.Click
        OuvrirModule(New FrmAPropos())
    End Sub

    ' ==================================================================
    '  Menu Fichier : sauvegarde, restauration, thème, déconnexion (M7, F0.6)
    ' ==================================================================

    ''' <summary>F7.1 : copie du fichier de base vers l'emplacement choisi.</summary>
    Private Sub mnuSauvegarder_Click(sender As Object, e As EventArgs) Handles mnuSauvegarder.Click
        dlgSauvegarder.FileName = $"moncampus_sauvegarde_{Date.Now:yyyy-MM-dd_HHmm}.db"
        If dlgSauvegarder.ShowDialog(Me) <> DialogResult.OK Then Return
        Try
            BaseDonnees.LibererFichier()      ' sinon la copie peut échouer
            IO.File.Copy(BaseDonnees.CheminBase, dlgSauvegarder.FileName, True)
            MessageBox.Show($"Sauvegarde réussie :{Environment.NewLine}{dlgSauvegarder.FileName}", "Sauvegarde",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            Journal.Signaler(ex, "La sauvegarde a échoué.")
        End Try
    End Sub

    ''' <summary>Bonus F7.2 : remplace la base par une sauvegarde puis redémarre l'application.</summary>
    Private Sub mnuRestaurer_Click(sender As Object, e As EventArgs) Handles mnuRestaurer.Click
        If dlgRestaurer.ShowDialog(Me) <> DialogResult.OK Then Return
        If Not Saisie.Confirmer("Restaurer cette sauvegarde ? Les données actuelles de TOUS les comptes seront remplacées." &
                                Environment.NewLine & "(Une copie de sécurité de la base actuelle sera conservée.)") Then Return
        Try
            If Not EstFichierSqlite(dlgRestaurer.FileName) Then
                MessageBox.Show("Ce fichier n'est pas une base MonCampus valide.", "Restauration",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            BaseDonnees.LibererFichier()
            IO.File.Copy(BaseDonnees.CheminBase, IO.Path.Combine(BaseDonnees.DossierApp, "moncampus_avant_restauration.db"), True)
            IO.File.Copy(dlgRestaurer.FileName, BaseDonnees.CheminBase, True)
            MessageBox.Show("Sauvegarde restaurée. L'application va redémarrer.", "Restauration",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Application.Restart()
        Catch ex As Exception
            Journal.Signaler(ex, "La restauration a échoué.")
        End Try
    End Sub

    ''' <summary>Un fichier SQLite commence toujours par « SQLite format 3 ».</summary>
    Private Function EstFichierSqlite(chemin As String) As Boolean
        Dim entete(15) As Byte
        Using flux As IO.FileStream = IO.File.OpenRead(chemin)
            If flux.Read(entete, 0, 16) < 16 Then Return False
        End Using
        Return System.Text.Encoding.ASCII.GetString(entete).StartsWith("SQLite format 3")
    End Function

    ''' <summary>Bonus F7.5 : thème clair / sombre, mémorisé pour le prochain lancement.</summary>
    Private Sub mnuThemeSombre_Click(sender As Object, e As EventArgs) Handles mnuThemeSombre.Click
        Theme.Sombre = mnuThemeSombre.Checked
        Preferences.Enregistrer()
        AppliquerTheme()
        AppliquerIcones()
    End Sub

    Private Sub mnuJournal_Click(sender As Object, e As EventArgs) Handles mnuJournal.Click
        If Not IO.File.Exists(Journal.CheminJournal) Then
            MessageBox.Show("Aucune erreur n'a été enregistrée : le journal est vide.", "Journal",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Try
            Process.Start(New ProcessStartInfo(Journal.CheminJournal) With {.UseShellExecute = True})
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible d'ouvrir le journal.")
        End Try
    End Sub

    ''' <summary>F0.6 : retour à l'écran de connexion sans quitter l'application.</summary>
    Private Sub mnuDeconnexion_Click(sender As Object, e As EventArgs) Handles mnuDeconnexion.Click
        Deconnexion = True
        Close()
    End Sub

    Private Sub mnuQuitter_Click(sender As Object, e As EventArgs) Handles mnuQuitter.Click
        Close()
    End Sub

End Class
