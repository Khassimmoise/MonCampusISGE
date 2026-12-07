Imports System.Globalization

''' <summary>
''' M2 — Emploi du temps en grille (F2.2) : une colonne par jour, une ligne par heure (07:00 → 20:00).
''' Chaque case occupée prend la couleur de sa matière (F2.3) ; double-clic = modifier (F2.4) ;
''' colonne du jour surlignée (bonus F2.5) ; impression (bonus F2.6).
''' </summary>
Public Class FrmEmploiDuTemps

    Private Const PREMIERE_HEURE As Integer = 7
    Private Const NB_CRENEAUX As Integer = 13        ' 07:00 → 20:00
    Private listeCours As New List(Of Cours)

    Private Sub FrmEmploiDuTemps_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurerGrille()
        Remplir()
    End Sub

    Private Sub ConfigurerGrille()
        dgvEmploiDuTemps.AutoGenerateColumns = False
        dgvEmploiDuTemps.ReadOnly = True
        dgvEmploiDuTemps.AllowUserToResizeColumns = False
        dgvEmploiDuTemps.DefaultCellStyle.WrapMode = DataGridViewTriState.True
        dgvEmploiDuTemps.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        Dim colHeure As New DataGridViewTextBoxColumn With {
            .Name = "colHeure", .HeaderText = "Heure", .FillWeight = 8,
            .Frozen = True, .AutoSizeMode = DataGridViewAutoSizeColumnMode.None}
        colHeure.DefaultCellStyle.Font = Theme.PoliceGras
        dgvEmploiDuTemps.Columns.Add(colHeure)
        For jour As Integer = 1 To 6
            dgvEmploiDuTemps.Columns.Add(New DataGridViewTextBoxColumn With {
                .Name = $"colJour{jour}", .HeaderText = Cours.NOMS_JOURS(jour), .FillWeight = 15.3F,
                .SortMode = DataGridViewColumnSortMode.NotSortable})
        Next
        colHeure.SortMode = DataGridViewColumnSortMode.NotSortable
        For h As Integer = 0 To NB_CRENEAUX - 1
            Dim indice As Integer = dgvEmploiDuTemps.Rows.Add()
            dgvEmploiDuTemps.Rows(indice).Cells(0).Value = $"{PREMIERE_HEURE + h:00}:00"
        Next
        AjusterHauteurLignes()
    End Sub

    Private Sub dgvEmploiDuTemps_Resize(sender As Object, e As EventArgs) Handles dgvEmploiDuTemps.Resize
        AjusterHauteurLignes()
    End Sub

    Private Sub AjusterHauteurLignes()
        If dgvEmploiDuTemps.Rows.Count = 0 Then Return
        Dim hauteur As Integer = Math.Max(34, (dgvEmploiDuTemps.ClientSize.Height - dgvEmploiDuTemps.ColumnHeadersHeight - 2) \ NB_CRENEAUX)
        For Each ligne As DataGridViewRow In dgvEmploiDuTemps.Rows
            ligne.Height = hauteur
        Next
    End Sub

    ''' <summary>Vide la grille puis place chaque cours dans les cases (créneaux d'une heure) qu'il occupe.</summary>
    Private Sub Remplir()
        Try
            listeCours = CoursRepository.ListerTout()
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger l'emploi du temps.")
            Return
        End Try

        Dim jourActuel As Integer = CInt(Date.Today.DayOfWeek)     ' 1 = lundi … 6 = samedi (0 = dimanche)
        For Each ligne As DataGridViewRow In dgvEmploiDuTemps.Rows
            For jour As Integer = 1 To 6
                Dim cellule As DataGridViewCell = ligne.Cells(jour)
                cellule.Value = ""
                cellule.Tag = Nothing
                cellule.ToolTipText = ""
                Dim fondDuJour As Color = If(Theme.Sombre, Color.FromArgb(58, 52, 36), Color.FromArgb(252, 244, 220))
                Dim fond As Color = If(jour = jourActuel, fondDuJour, Theme.FondCarte)
                cellule.Style.BackColor = fond
                cellule.Style.SelectionBackColor = ControlPaint.Dark(fond, 0.05F)
                cellule.Style.ForeColor = Theme.Texte
                cellule.Style.SelectionForeColor = Theme.Texte
            Next
        Next
        ' Bonus F2.5 : en-tête du jour actuel en or
        For jour As Integer = 1 To 6
            Dim entete As DataGridViewColumnHeaderCell = dgvEmploiDuTemps.Columns(jour).HeaderCell
            entete.Style.BackColor = If(jour = jourActuel, Theme.Dore, Theme.Noir)
            entete.Style.ForeColor = If(jour = jourActuel, Theme.Noir, Theme.Dore)
            entete.Value = If(jour = jourActuel, $"{Cours.NOMS_JOURS(jour)} (aujourd'hui)", Cours.NOMS_JOURS(jour))
        Next

        For Each c As Cours In listeCours
            Dim debut As Integer = EnMinutes(c.HeureDebut)
            Dim fin As Integer = EnMinutes(c.HeureFin)
            Dim couleur As Color = ColorTranslator.FromHtml(c.CouleurMatiere)
            For h As Integer = 0 To NB_CRENEAUX - 1
                Dim debutCreneau As Integer = (PREMIERE_HEURE + h) * 60
                ' Le cours occupe ce créneau s'il commence avant sa fin et finit après son début
                If debut < debutCreneau + 60 AndAlso fin > debutCreneau Then
                    Dim cellule As DataGridViewCell = dgvEmploiDuTemps.Rows(h).Cells(c.Jour)
                    cellule.Value = $"{c.LibelleMatiere}{Environment.NewLine}{c.Salle}"
                    cellule.Tag = c
                    cellule.ToolTipText = $"{c.LibelleMatiere}{Environment.NewLine}{c.NomJour} {c.HeureDebut} - {c.HeureFin}{Environment.NewLine}Salle : {c.Salle}"
                    cellule.Style.BackColor = couleur
                    cellule.Style.SelectionBackColor = ControlPaint.Dark(couleur, 0.1F)
                    cellule.Style.ForeColor = Theme.CouleurTexteSur(couleur)
                    cellule.Style.SelectionForeColor = Theme.CouleurTexteSur(couleur)
                End If
            Next
        Next
        dgvEmploiDuTemps.ClearSelection()
    End Sub

    Private Function EnMinutes(heure As String) As Integer
        Dim t As TimeSpan = TimeSpan.ParseExact(heure, "hh\:mm", CultureInfo.InvariantCulture)
        Return CInt(t.TotalMinutes)
    End Function

    Private Function CoursSelectionne() As Cours
        If dgvEmploiDuTemps.CurrentCell Is Nothing Then Return Nothing
        Return TryCast(dgvEmploiDuTemps.CurrentCell.Tag, Cours)
    End Function

    ''' <summary>Ouvre la fenêtre de saisie ; renvoie True si quelque chose a été enregistré.</summary>
    Private Function OuvrirSaisie(coursAModifier As Cours, Optional jour As Integer = 0, Optional heure As Integer = 0) As Boolean
        Using f As New FrmCours()
            f.CoursAModifier = coursAModifier
            f.JourInitial = jour
            f.HeureInitiale = heure
            If f.ShowDialog(Me) = DialogResult.OK Then
                Remplir()
                Notification.Afficher(Me, If(coursAModifier Is Nothing, "Cours ajouté à l'emploi du temps.", "Cours modifié."))
                Return True
            End If
        End Using
        Return False
    End Function

    ''' <summary>F2.4 : double-clic sur un cours = modification ; sur une case vide = nouveau cours à ce créneau.</summary>
    Private Sub dgvEmploiDuTemps_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmploiDuTemps.CellDoubleClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 1 Then Return
        Dim c = TryCast(dgvEmploiDuTemps.Rows(e.RowIndex).Cells(e.ColumnIndex).Tag, Cours)
        If c IsNot Nothing Then
            OuvrirSaisie(c)
        Else
            OuvrirSaisie(Nothing, e.ColumnIndex, PREMIERE_HEURE + e.RowIndex)
        End If
    End Sub

    Private Sub btnAjouterCours_Click(sender As Object, e As EventArgs) Handles btnAjouterCours.Click
        OuvrirSaisie(Nothing)
    End Sub

    Private Sub btnModifierCours_Click(sender As Object, e As EventArgs) Handles btnModifierCours.Click
        Dim c As Cours = CoursSelectionne()
        If c Is Nothing Then
            MessageBox.Show("Cliquez d'abord sur un cours dans la grille.", "Emploi du temps", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        OuvrirSaisie(c)
    End Sub

    Private Sub btnSupprimerCours_Click(sender As Object, e As EventArgs) Handles btnSupprimerCours.Click
        Dim c As Cours = CoursSelectionne()
        If c Is Nothing Then
            MessageBox.Show("Cliquez d'abord sur un cours dans la grille.", "Emploi du temps", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        If Not Saisie.Confirmer($"Supprimer le cours « {c.LibelleMatiere} » du {c.NomJour} ({c.HeureDebut}-{c.HeureFin}) ?") Then Return
        Try
            CoursRepository.Supprimer(c.Id)
            Remplir()
            Notification.Afficher(Me, "Cours supprimé.", TypeNotification.Info)
        Catch ex As Exception
            Journal.Signaler(ex, "Le cours n'a pas pu être supprimé.")
        End Try
    End Sub

    Private Sub btnImprimer_Click(sender As Object, e As EventArgs) Handles btnImprimer.Click
        Try
            Impression.ApercuEmploiDuTemps(Me, listeCours)
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible d'imprimer l'emploi du temps.")
        End Try
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
