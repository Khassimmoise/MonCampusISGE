''' <summary>
''' M3 — Notes et moyennes : saisie des notes (F3.2), moyennes calculées (F3.3),
''' tableau récapitulatif avec lignes rouges (F3.4), mention et matières extrêmes (F3.6),
''' relevé imprimé (F3.7).
''' </summary>
Public Class FrmNotes

    Private matieres As New List(Of Matiere)
    Private notesMatiere As New List(Of Note)
    Private bilans As New List(Of BilanMatiere)
    Private noteSelectionnee As Note = Nothing
    Private chargementEnCours As Boolean = False

    Private ReadOnly Property MatiereCourante As Matiere
        Get
            Return TryCast(cboMatiere.SelectedItem, Matiere)
        End Get
    End Property

    Private Sub FrmNotes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurerGrilles()
        Try
            matieres = MatiereRepository.ListerTout()
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger les matières.")
        End Try
        If matieres.Count = 0 Then
            grpSaisie.Enabled = False
            lblRecap.Text = "Ajoutez d'abord vos matières (menu Études > Matières)."
        Else
            cboMatiere.Items.AddRange(matieres.ToArray())
            cboMatiere.SelectedIndex = 0
        End If
        dtpDateNote.MaxDate = Date.Today
        ActualiserRecapitulatif()
    End Sub

    Private Sub ConfigurerGrilles()
        dgvNotes.AutoGenerateColumns = False
        dgvNotes.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Type", .DataPropertyName = "TypeNote", .FillWeight = 20})
        Dim colValeur As New DataGridViewTextBoxColumn With {.HeaderText = "Note", .DataPropertyName = "Valeur", .FillWeight = 15}
        colValeur.DefaultCellStyle.Format = "F2"
        dgvNotes.Columns.Add(colValeur)
        Dim colDate As New DataGridViewTextBoxColumn With {.HeaderText = "Date", .DataPropertyName = "DateNote", .FillWeight = 20}
        colDate.DefaultCellStyle.Format = "dd/MM/yyyy"
        dgvNotes.Columns.Add(colDate)
        dgvNotes.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Commentaire", .DataPropertyName = "Commentaire", .FillWeight = 45})

        dgvRecap.AutoGenerateColumns = False
        dgvRecap.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Matière", .DataPropertyName = "Libelle", .FillWeight = 34})
        dgvRecap.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Coef.", .DataPropertyName = "Coefficient", .FillWeight = 9})
        dgvRecap.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Moy. devoirs", .DataPropertyName = "DevoirsTexte", .FillWeight = 15})
        dgvRecap.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Examen", .DataPropertyName = "ExamenTexte", .FillWeight = 13})
        dgvRecap.Columns.Add(New DataGridViewTextBoxColumn With {.HeaderText = "Moyenne", .DataPropertyName = "MoyenneTexte", .FillWeight = 13})
        dgvRecap.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatut", .HeaderText = "Statut", .DataPropertyName = "Statut", .FillWeight = 16})
    End Sub

    ' ------------------------------------------------------------------
    '  Notes de la matière choisie
    ' ------------------------------------------------------------------

    Private Sub cboMatiere_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboMatiere.SelectedIndexChanged
        ChargerNotes()
        PreparerNouvelleNote()
    End Sub

    Private Sub ChargerNotes()
        If MatiereCourante Is Nothing Then Return
        Try
            chargementEnCours = True
            notesMatiere = NoteRepository.ListerParMatiere(MatiereCourante.Id)
            dgvNotes.DataSource = Nothing
            dgvNotes.DataSource = notesMatiere
            dgvNotes.ClearSelection()
            grpSaisie.Text = $"Saisir une note - {MatiereCourante.Libelle} (examen : {MatiereCourante.PoidsExamen:P0})"
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger les notes.")
        Finally
            chargementEnCours = False
        End Try
    End Sub

    Private Sub dgvNotes_SelectionChanged(sender As Object, e As EventArgs) Handles dgvNotes.SelectionChanged
        If chargementEnCours OrElse dgvNotes.CurrentRow Is Nothing OrElse Not dgvNotes.CurrentRow.Selected Then Return
        Dim n = TryCast(dgvNotes.CurrentRow.DataBoundItem, Note)
        If n Is Nothing Then Return
        noteSelectionnee = n
        rdoExamen.Checked = n.EstExamen
        rdoDevoir.Checked = Not n.EstExamen
        txtValeur.Text = n.Valeur.ToString("0.##")
        dtpDateNote.Value = If(n.DateNote > dtpDateNote.MaxDate, dtpDateNote.MaxDate, n.DateNote)
        txtCommentaire.Text = n.Commentaire
        btnModifier.Enabled = True
        btnSupprimer.Enabled = True
    End Sub

    Private Sub PreparerNouvelleNote()
        noteSelectionnee = Nothing
        errSaisie.Clear()
        rdoDevoir.Checked = True
        txtValeur.Clear()
        dtpDateNote.Value = Date.Today
        txtCommentaire.Clear()
        btnModifier.Enabled = False
        btnSupprimer.Enabled = False
        dgvNotes.ClearSelection()
    End Sub

    ''' <summary>Lit et valide la saisie (RG3.1). Renvoie Nothing si elle est incorrecte.</summary>
    Private Function LireNoteSaisie() As Note
        errSaisie.Clear()
        Dim valeur As Double
        If Not Saisie.LireNombre(txtValeur.Text, valeur) OrElse valeur < 0 OrElse valeur > 20 Then
            errSaisie.SetError(txtValeur, "La note doit être un nombre compris entre 0 et 20.")
            Return Nothing
        End If
        Return New Note With {
            .MatiereId = MatiereCourante.Id,
            .TypeNote = If(rdoExamen.Checked, Note.TYPE_EXAMEN, Note.TYPE_DEVOIR),
            .Valeur = Math.Round(valeur, 2),
            .DateNote = dtpDateNote.Value.Date,
            .Commentaire = txtCommentaire.Text.Trim()}
    End Function

    ''' <summary>RG3.2 : au plus un examen par matière.</summary>
    Private Function ExamenEnDouble(n As Note, idExclu As Integer) As Boolean
        If n.EstExamen AndAlso NoteRepository.ExamenExiste(n.MatiereId, idExclu) Then
            errSaisie.SetError(rdoExamen, "Cette matière a déjà une note d'examen.")
            MessageBox.Show("Cette matière a déjà une note d'examen.", "Notes", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return True
        End If
        Return False
    End Function

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        If MatiereCourante Is Nothing Then Return
        Try
            Dim n As Note = LireNoteSaisie()
            If n Is Nothing OrElse ExamenEnDouble(n, 0) Then Return
            NoteRepository.Ajouter(n)
            ApresModification()
            Notification.Afficher(Me, $"Note {n.Valeur:0.##}/20 ajoutée en {MatiereCourante.Libelle}.")
        Catch ex As Exception
            Journal.Signaler(ex, "La note n'a pas pu être ajoutée.")
        End Try
    End Sub

    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        If noteSelectionnee Is Nothing Then Return
        Try
            Dim n As Note = LireNoteSaisie()
            If n Is Nothing Then Return
            n.Id = noteSelectionnee.Id
            If ExamenEnDouble(n, n.Id) Then Return
            NoteRepository.Modifier(n)
            ApresModification()
            Notification.Afficher(Me, "Note modifiée.")
        Catch ex As Exception
            Journal.Signaler(ex, "La note n'a pas pu être modifiée.")
        End Try
    End Sub

    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        If noteSelectionnee Is Nothing Then Return
        If Not Saisie.Confirmer($"Supprimer la note {noteSelectionnee} ?") Then Return
        Try
            NoteRepository.Supprimer(noteSelectionnee.Id)
            ApresModification()
            Notification.Afficher(Me, "Note supprimée.", TypeNotification.Info)
        Catch ex As Exception
            Journal.Signaler(ex, "La note n'a pas pu être supprimée.")
        End Try
    End Sub

    Private Sub btnNouvelle_Click(sender As Object, e As EventArgs) Handles btnNouvelle.Click
        PreparerNouvelleNote()
    End Sub

    Private Sub ApresModification()
        ChargerNotes()
        PreparerNouvelleNote()
        ActualiserRecapitulatif()
    End Sub

    ' ------------------------------------------------------------------
    '  Récapitulatif, moyenne générale, mention (F3.3, F3.4, F3.6)
    ' ------------------------------------------------------------------

    Private Sub ActualiserRecapitulatif()
        Try
            bilans = CalculNotes.CalculerBilans(MatiereRepository.ListerTout(), NoteRepository.ListerToutes())
            dgvRecap.DataSource = Nothing
            dgvRecap.DataSource = bilans
            dgvRecap.ClearSelection()

            Dim moyenne As Double? = CalculNotes.MoyenneGenerale(bilans)
            Dim notees = bilans.Where(Function(b) b.ANotes).ToList()
            If moyenne.HasValue Then
                lblMoyenneGenerale.Text = $"Moyenne générale : {moyenne.Value:F2} / 20"
                lblMoyenneGenerale.ForeColor = If(moyenne.Value >= 10, Theme.Vert, Theme.Rouge)
                lblMention.Text = $"Mention : {CalculNotes.Mention(moyenne.Value)}"
                Dim plusForte As BilanMatiere = notees.OrderByDescending(Function(b) b.Moyenne.Value).First()
                Dim plusFaible As BilanMatiere = notees.OrderBy(Function(b) b.Moyenne.Value).First()
                lblForteFaible.Text = $"Matière la plus forte : {plusForte.Libelle} ({plusForte.MoyenneTexte})   •   " &
                                      $"la plus faible : {plusFaible.Libelle} ({plusFaible.MoyenneTexte})"
            Else
                lblMoyenneGenerale.Text = "Moyenne générale : -"
                lblMoyenneGenerale.ForeColor = Theme.Texte
                lblMention.Text = ""
                lblForteFaible.Text = "Saisissez des notes pour voir votre moyenne."
            End If
            graMoyennes.DefinirDonnees(notees.Select(Function(b) New ElementGraphique(b.Libelle, b.Moyenne.Value, b.Matiere.CouleurAffichage)))
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de calculer les moyennes.")
        End Try
    End Sub

    ''' <summary>F3.4 : lignes non validées en rouge ; statut validé en vert, provisoire en italique.</summary>
    Private Sub dgvRecap_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvRecap.CellFormatting
        If e.RowIndex < 0 Then Return
        Dim b = TryCast(dgvRecap.Rows(e.RowIndex).DataBoundItem, BilanMatiere)
        If b Is Nothing Then Return
        Select Case b.Statut
            Case BilanMatiere.STATUT_NON_VALIDEE
                e.CellStyle.ForeColor = Theme.Rouge
                e.CellStyle.SelectionForeColor = Theme.Rouge
                If Not Theme.Sombre Then e.CellStyle.BackColor = Color.FromArgb(253, 235, 235)
            Case BilanMatiere.STATUT_VALIDEE
                If dgvRecap.Columns(e.ColumnIndex).Name = "colStatut" Then e.CellStyle.ForeColor = Theme.Vert
            Case BilanMatiere.STATUT_PROVISOIRE
                If dgvRecap.Columns(e.ColumnIndex).Name = "colStatut" Then e.CellStyle.ForeColor = Theme.Orange
        End Select
    End Sub

    Private Sub btnSimulateur_Click(sender As Object, e As EventArgs) Handles btnSimulateur.Click
        Using f As New FrmSimulateur()
            If MatiereCourante IsNot Nothing Then f.MatiereInitialeId = MatiereCourante.Id
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnImprimerReleve_Click(sender As Object, e As EventArgs) Handles btnImprimerReleve.Click
        Try
            Impression.ApercuReleve(Me, bilans)
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible d'imprimer le relevé.")
        End Try
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
