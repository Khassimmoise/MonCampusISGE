''' <summary>
''' M4 — Devoirs et examens : liste triée par date limite (F4.3) avec couleurs
''' (retard = rouge, aujourd'hui = orange, terminée = gris), filtres et recherche (F4.4),
''' case « terminée » (F4.2) et statistique de ponctualité (bonus F4.6).
''' </summary>
Public Class FrmTaches

    Private Const FILTRE_TOUTES As String = "Toutes"
    Private Const FILTRE_A_FAIRE As String = "À faire"
    Private Const FILTRE_SEMAINE As String = "Cette semaine"
    Private Const FILTRE_RETARD As String = "En retard"
    Private Const FILTRE_TERMINEES As String = "Terminées"

    Private taches As New List(Of Tache)

    Private Sub FrmTaches_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurerGrille()
        cboFiltre.Items.AddRange({FILTRE_TOUTES, FILTRE_A_FAIRE, FILTRE_SEMAINE, FILTRE_RETARD, FILTRE_TERMINEES})
        cboFiltre.SelectedIndex = 0       ' déclenche le premier chargement
    End Sub

    Private Sub ConfigurerGrille()
        dgvTaches.AutoGenerateColumns = False
        dgvTaches.Columns.Add(New DataGridViewCheckBoxColumn With {.Name = "colTerminee", .HeaderText = "Fait", .FillWeight = 6})
        dgvTaches.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colTitre", .HeaderText = "Titre", .FillWeight = 34})
        dgvTaches.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colType", .HeaderText = "Type", .FillWeight = 10})
        dgvTaches.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMatiere", .HeaderText = "Matière", .FillWeight = 20})
        dgvTaches.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colDateLimite", .HeaderText = "Date limite", .FillWeight = 12})
        dgvTaches.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colPriorite", .HeaderText = "Priorité", .FillWeight = 9})
        dgvTaches.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatut", .HeaderText = "Statut", .FillWeight = 14})
    End Sub

    Private Sub ChargerTaches()
        Try
            taches = TacheRepository.ListerTout()
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger les tâches.")
        End Try
        AfficherTaches()
        AfficherStatistiques()
    End Sub

    ''' <summary>Applique le filtre (RG4.2, RG4.3) et la recherche, puis remplit la grille.</summary>
    Private Sub AfficherTaches()
        Dim selection As IEnumerable(Of Tache) = taches
        Select Case cboFiltre.Text
            Case FILTRE_A_FAIRE : selection = selection.Where(Function(t) Not t.EstTerminee)
            Case FILTRE_SEMAINE : selection = selection.Where(Function(t) Not t.EstTerminee AndAlso t.EstCetteSemaine)
            Case FILTRE_RETARD : selection = selection.Where(Function(t) t.EstEnRetard)
            Case FILTRE_TERMINEES : selection = selection.Where(Function(t) t.EstTerminee)
        End Select
        Dim mot As String = txtRecherche.Text.Trim()
        If mot <> "" Then
            selection = selection.Where(Function(t) t.Titre.IndexOf(mot, StringComparison.CurrentCultureIgnoreCase) >= 0)
        End If

        dgvTaches.Rows.Clear()
        For Each t As Tache In selection.OrderBy(Function(x) x.DateLimite).ThenByDescending(Function(x) x.Priorite)
            Dim indice As Integer = dgvTaches.Rows.Add(t.EstTerminee, t.Titre, t.TypeTache,
                                                       If(t.LibelleMatiere = "", "-", t.LibelleMatiere),
                                                       t.DateLimite.ToString("ddd dd/MM/yyyy"), t.PrioriteTexte, t.Statut)
            Dim ligne As DataGridViewRow = dgvTaches.Rows(indice)
            ligne.Tag = t
            ColorerLigne(ligne, t)
        Next
        dgvTaches.ClearSelection()
    End Sub

    ''' <summary>F4.3 : rouge = en retard ; orange = pour aujourd'hui ; gris barré = terminée.</summary>
    Private Sub ColorerLigne(ligne As DataGridViewRow, t As Tache)
        If t.EstTerminee Then
            ligne.DefaultCellStyle.ForeColor = Theme.Gris
            ligne.DefaultCellStyle.Font = New Font(Theme.PoliceNormale, FontStyle.Strikeout)
        ElseIf t.EstEnRetard Then
            ligne.DefaultCellStyle.ForeColor = Theme.Rouge
            ligne.DefaultCellStyle.Font = Theme.PoliceGras
            If Not Theme.Sombre Then ligne.DefaultCellStyle.BackColor = Color.FromArgb(253, 235, 235)
        ElseIf t.EstPourAujourdhui Then
            ligne.DefaultCellStyle.ForeColor = Theme.Orange
            ligne.DefaultCellStyle.Font = Theme.PoliceGras
            If Not Theme.Sombre Then ligne.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 226)
        End If
        If t.Priorite = 3 AndAlso Not t.EstTerminee Then ligne.Cells("colPriorite").Style.ForeColor = Theme.Rouge
    End Sub

    ''' <summary>Bonus F4.6 : part des tâches échues qui ont été rendues (terminées).</summary>
    Private Sub AfficherStatistiques()
        Dim terminees As Integer = taches.Where(Function(t) t.EstTerminee).Count()
        Dim enRetard As Integer = taches.Where(Function(t) t.EstEnRetard).Count()
        Dim texte As String = $"{taches.Count} tâche(s)  •  {terminees} terminée(s)  •  {enRetard} en retard"
        If terminees + enRetard > 0 Then
            texte &= $"  •  rendues à temps : {terminees / (terminees + enRetard):P0}"
        End If
        lblStatistiques.Text = texte
    End Sub

    Private Sub Filtres_Changed(sender As Object, e As EventArgs) Handles cboFiltre.SelectedIndexChanged
        ChargerTaches()
    End Sub

    Private Sub txtRecherche_TextChanged(sender As Object, e As EventArgs) Handles txtRecherche.TextChanged
        AfficherTaches()
    End Sub

    Private Function TacheSelectionnee() As Tache
        If dgvTaches.CurrentRow Is Nothing OrElse Not dgvTaches.CurrentRow.Selected Then Return Nothing
        Return TryCast(dgvTaches.CurrentRow.Tag, Tache)
    End Function

    ''' <summary>F4.2 : un clic dans la case « Fait » coche / décoche la tâche.</summary>
    Private Sub dgvTaches_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTaches.CellContentClick
        If e.RowIndex < 0 OrElse dgvTaches.Columns(e.ColumnIndex).Name <> "colTerminee" Then Return
        Dim t = TryCast(dgvTaches.Rows(e.RowIndex).Tag, Tache)
        If t IsNot Nothing Then BasculerTerminee(t)
    End Sub

    Private Sub BasculerTerminee(t As Tache)
        Try
            TacheRepository.MarquerTerminee(t.Id, Not t.EstTerminee)
            ChargerTaches()
        Catch ex As Exception
            Journal.Signaler(ex, "La tâche n'a pas pu être mise à jour.")
        End Try
    End Sub

    Private Sub dgvTaches_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTaches.CellDoubleClick
        If e.RowIndex < 0 OrElse dgvTaches.Columns(e.ColumnIndex).Name = "colTerminee" Then Return
        Dim t = TryCast(dgvTaches.Rows(e.RowIndex).Tag, Tache)
        If t IsNot Nothing Then OuvrirSaisie(t)
    End Sub

    Private Sub OuvrirSaisie(t As Tache)
        Using f As New FrmTache()
            f.TacheAModifier = t
            If f.ShowDialog(Me) = DialogResult.OK Then
                ChargerTaches()
                Notification.Afficher(Me, If(t Is Nothing, "Tâche ajoutée.", "Tâche modifiée."))
            End If
        End Using
    End Sub

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        OuvrirSaisie(Nothing)
    End Sub

    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        Dim t As Tache = TacheSelectionnee()
        If t Is Nothing Then
            MessageBox.Show("Sélectionnez d'abord une tâche.", "Tâches", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        OuvrirSaisie(t)
    End Sub

    Private Sub btnTerminer_Click(sender As Object, e As EventArgs) Handles btnTerminer.Click
        Dim t As Tache = TacheSelectionnee()
        If t IsNot Nothing Then BasculerTerminee(t)
    End Sub

    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        Dim t As Tache = TacheSelectionnee()
        If t Is Nothing Then Return
        If Not Saisie.Confirmer($"Supprimer la tâche « {t.Titre} » ?") Then Return
        Try
            TacheRepository.Supprimer(t.Id)
            ChargerTaches()
            Notification.Afficher(Me, "Tâche supprimée.", TypeNotification.Info)
        Catch ex As Exception
            Journal.Signaler(ex, "La tâche n'a pas pu être supprimée.")
        End Try
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
