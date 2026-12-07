''' <summary>
''' Assistant IA : l'étudiant pose ses questions en français (« combien faut-il en Électronique pour avoir 12 ? »,
''' « qu'est-ce que je dois rendre ? », « plan de révision »…) et reçoit une réponse calculée sur SES données.
''' Le formulaire ne connaît que l'interface IAssistantIA : le moteur (local ou Ollama) est interchangeable.
''' </summary>
Public Class FrmAssistant

    Private assistant As IAssistantIA
    Private contexte As ContexteEtudiant
    Private enCours As Boolean
    Private chargementTermine As Boolean
    Private derniereQuestion As String = ""

    ''' <summary>Question posée automatiquement à l'ouverture (ex. depuis le menu « Mon plan de révision »).</summary>
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property QuestionInitiale As String = ""

    Private Shared ReadOnly SUGGESTIONS_DEPART As String() =
        {"Mes conseils du jour", "Plan de révision", "Quelle est ma moyenne ?", "Mon prochain cours", "Qu'est-ce que je dois rendre ?", "Combien il me reste ?"}

    ' ==================================================================
    '  Ouverture
    ' ==================================================================

    Private Sub FrmAssistant_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboMoteur.Items.AddRange({"Local - intégré, hors ligne", "Ollama - modèle installé sur ce PC"})
        cboMoteur.SelectedIndex = If(Preferences.MoteurIA = Preferences.MOTEUR_OLLAMA, 1, 0)
        txtModele.Text = Preferences.ModeleOllama
        txtModele.Enabled = cboMoteur.SelectedIndex = 1
        assistant = Preferences.CreerAssistant()
        Try
            contexte = ContexteEtudiant.Charger()
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger vos données pour l'assistant.")
        End Try
        MessageDAccueil()
        chargementTermine = True
        VerifierMoteurAsync()
    End Sub

    Private Async Sub FrmAssistant_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        txtQuestion.Focus()
        If QuestionInitiale <> "" Then Await EnvoyerAsync(QuestionInitiale)
    End Sub

    ''' <summary>Premier message : un résumé immédiat, calculé par l'analyse locale.</summary>
    Private Sub MessageDAccueil()
        Dim prenom As String = Session.UtilisateurConnecte.Prenom
        Dim texte As String = $"{If(Date.Now.Hour < 18, "Bonjour", "Bonsoir")} {prenom} ! Je suis votre assistant MonCampus."
        If contexte IsNot Nothing Then
            Dim important = Conseiller.Analyser(contexte).Where(Function(c) c.Niveau >= NiveauConseil.Attention).Take(2).ToList()
            If important.Count > 0 Then
                texte &= Environment.NewLine & "À surveiller aujourd'hui :"
                For Each c As Conseil In important
                    texte &= Environment.NewLine & $"• {c.Titre} - {c.Texte}"
                Next
            Else
                texte &= " Tout est sous contrôle aujourd'hui."
            End If
        End If
        texte &= Environment.NewLine & "Posez-moi une question ou cliquez sur une suggestion ci-dessous."
        filDiscussion.AjouterMessage(texte, False)
        AfficherSuggestions(SUGGESTIONS_DEPART)
    End Sub

    ' ==================================================================
    '  Envoi d'une question
    ' ==================================================================

    Private Async Sub btnEnvoyer_Click(sender As Object, e As EventArgs) Handles btnEnvoyer.Click
        Await EnvoyerAsync(txtQuestion.Text)
    End Sub

    Private Async Function EnvoyerAsync(question As String) As Task
        question = If(question, "").Trim()
        If question = "" OrElse enCours Then Return
        derniereQuestion = question
        enCours = True
        btnEnvoyer.Enabled = False
        txtQuestion.Clear()
        filDiscussion.AjouterMessage(question, True)
        filDiscussion.EnTrainDEcrire = True

        Dim reponse As ReponseIA = Nothing
        Try
            contexte = ContexteEtudiant.Charger()            ' données toujours à jour
            Dim tache As Task(Of ReponseIA) = assistant.RepondreAsync(question, contexte)
            Await Task.WhenAll(tache, Task.Delay(450))       ' petite pause : la réponse « s'écrit »
            reponse = Await tache
        Catch ex As Exception
            ' Le moteur Ollama n'est pas lancé ? On répond quand même avec le moteur local.
            Journal.Ecrire(ex, "Assistant IA")
            If TypeOf assistant Is AssistantLocal OrElse contexte Is Nothing Then
                reponse = New ReponseIA With {.Texte = "Désolé, une erreur s'est produite. Elle a été enregistrée dans le journal."}
            Else
                Dim secours As ReponseIA = New AssistantLocal().Repondre(question, contexte)
                secours.Texte = "(Le modèle Ollama ne répond pas : est-il lancé ? Je réponds avec l'assistant local.)" &
                                Environment.NewLine & secours.Texte
                reponse = secours
            End If
        Finally
            filDiscussion.EnTrainDEcrire = False
            enCours = False
            btnEnvoyer.Enabled = True
        End Try

        filDiscussion.AjouterMessage(reponse.Texte, False)
        AfficherSuggestions(If(reponse.Suggestions.Count > 0, reponse.Suggestions.ToArray(), SUGGESTIONS_DEPART))
        txtQuestion.Focus()
        If reponse.ModuleAOuvrir <> "" Then OuvrirModule(reponse.ModuleAOuvrir)
    End Function

    ''' <summary>Boutons de suggestions cliquables (comme dans les messageries modernes).</summary>
    Private Sub AfficherSuggestions(suggestions As IEnumerable(Of String))
        flpSuggestions.SuspendLayout()
        For Each ancien As Control In flpSuggestions.Controls.Cast(Of Control)().ToList()
            ancien.Dispose()
        Next
        flpSuggestions.Controls.Clear()
        For Each texte As String In suggestions.Take(5)
            Dim bouton As New Button With {
                .Text = texte, .AutoSize = True, .Height = 30, .FlatStyle = FlatStyle.Flat, .Cursor = Cursors.Hand,
                .BackColor = Theme.FondCarte, .ForeColor = Theme.Texte, .Font = New Font("Segoe UI", 9.0F),
                .Margin = New Padding(0, 2, 8, 2), .Tag = "garder", .TabStop = False}
            bouton.FlatAppearance.BorderColor = Theme.Dore
            bouton.FlatAppearance.MouseOverBackColor = Theme.DoreClair
            AddHandler bouton.Click, Async Sub(s, ev) Await EnvoyerAsync(DirectCast(s, Button).Text)
            flpSuggestions.Controls.Add(bouton)
        Next
        flpSuggestions.ResumeLayout()
    End Sub

    ''' <summary>L'assistant peut ouvrir un module (« ouvre le budget »). À la fermeture, les données sont relues.</summary>
    Private Sub OuvrirModule(cle As String)
        Dim fenetre As Form = CreerFenetreModule(cle)
        If fenetre Is Nothing Then Return
        Using fenetre
            fenetre.ShowDialog(Me)
        End Using
        Try
            contexte = ContexteEtudiant.Charger()
        Catch ex As Exception
            Journal.Ecrire(ex, "Rechargement des données de l'assistant")
        End Try
    End Sub

    Public Shared Function CreerFenetreModule(cle As String) As Form
        Select Case cle
            Case "Notes" : Return New FrmNotes()
            Case "Matieres" : Return New FrmMatieres()
            Case "Simulateur" : Return New FrmSimulateur()
            Case "EmploiDuTemps" : Return New FrmEmploiDuTemps()
            Case "Taches" : Return New FrmTaches()
            Case "Budget" : Return New FrmBudget()
            Case "Contacts" : Return New FrmContacts()
            Case Else : Return Nothing
        End Select
    End Function

    ' ==================================================================
    '  Choix du moteur (enregistré dans les préférences)
    ' ==================================================================

    Private Sub cboMoteur_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMoteur.SelectedIndexChanged
        If Not chargementTermine Then Return
        Preferences.MoteurIA = If(cboMoteur.SelectedIndex = 1, Preferences.MOTEUR_OLLAMA, Preferences.MOTEUR_LOCAL)
        Preferences.Enregistrer()
        txtModele.Enabled = cboMoteur.SelectedIndex = 1
        assistant = Preferences.CreerAssistant()
        filDiscussion.AjouterMessage($"Moteur sélectionné : {assistant.Nom}.", False)
        VerifierMoteurAsync()
    End Sub

    Private Sub txtModele_Leave(sender As Object, e As EventArgs) Handles txtModele.Leave
        Dim modele As String = txtModele.Text.Trim()
        If modele = "" OrElse modele = Preferences.ModeleOllama Then Return
        Preferences.ModeleOllama = modele
        Preferences.Enregistrer()
        assistant = Preferences.CreerAssistant()
        VerifierMoteurAsync()
    End Sub

    ''' <summary>Indique si Ollama répond sur ce PC (point vert / rouge).</summary>
    Private Async Sub VerifierMoteurAsync()
        Dim ollama As AssistantOllama = TryCast(assistant, AssistantOllama)
        If ollama Is Nothing Then
            lblEtatMoteur.ForeColor = Theme.Vert
            lblEtatMoteur.Text = "● prêt (aucune installation nécessaire)"
            Return
        End If
        lblEtatMoteur.ForeColor = Theme.TexteDiscret
        lblEtatMoteur.Text = "● vérification…"
        Dim disponible As Boolean = Await ollama.EstDisponibleAsync()
        If IsDisposed Then Return
        lblEtatMoteur.ForeColor = If(disponible, Theme.Vert, Theme.Rouge)
        lblEtatMoteur.Text = If(disponible, "● Ollama prêt", "● Ollama introuvable (repli sur le moteur local)")
    End Sub

    Private Sub btnEffacer_Click(sender As Object, e As EventArgs) Handles btnEffacer.Click
        filDiscussion.Effacer()
        assistant.Oublier()
        MessageDAccueil()
        txtQuestion.Focus()
    End Sub

    ''' <summary>Échap ferme la fenêtre ; flèche Haut rappelle la dernière question.</summary>
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Escape Then
            Close()
            Return True
        End If
        If keyData = Keys.Up AndAlso txtQuestion.Focused AndAlso txtQuestion.Text = "" AndAlso derniereQuestion <> "" Then
            txtQuestion.Text = derniereQuestion
            txtQuestion.SelectionStart = txtQuestion.Text.Length
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

End Class
