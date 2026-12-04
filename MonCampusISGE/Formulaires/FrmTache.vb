''' <summary>M4 — Saisie d'une tâche (F4.1). Règle RG4.1 : titre obligatoire ; pas de date passée à la création.</summary>
Public Class FrmTache

    Private Const SANS_MATIERE As String = "(Aucune)"

    ''' <summary>Nothing = nouvelle tâche.</summary>
    <DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)>
    Public Property TacheAModifier As Tache

    Private Sub FrmTache_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboTypeTache.Items.AddRange(Tache.TYPES)
        cboPriorite.Items.AddRange({"Basse", "Normale", "Haute"})
        cboMatiere.Items.Add(SANS_MATIERE)
        Dim matieres As List(Of Matiere) = MatiereRepository.ListerTout()
        cboMatiere.Items.AddRange(matieres.ToArray())

        If TacheAModifier Is Nothing Then
            TitreFenetre = "Nouvelle tâche"
            cboTypeTache.SelectedIndex = 0
            cboPriorite.SelectedIndex = 1
            cboMatiere.SelectedIndex = 0
            dtpDateLimite.MinDate = Date.Today        ' RG4.1
            dtpDateLimite.Value = Date.Today.AddDays(7)
            chkTerminee.Visible = False
        Else
            TitreFenetre = "Modifier la tâche"
            txtTitre.Text = TacheAModifier.Titre
            cboTypeTache.SelectedItem = TacheAModifier.TypeTache
            cboPriorite.SelectedIndex = TacheAModifier.Priorite - 1
            Dim indice As Integer = matieres.FindIndex(Function(m) TacheAModifier.MatiereId.HasValue AndAlso m.Id = TacheAModifier.MatiereId.Value)
            cboMatiere.SelectedIndex = indice + 1      ' -1 + 1 = 0 = « (Aucune) »
            dtpDateLimite.Value = TacheAModifier.DateLimite
            chkTerminee.Checked = TacheAModifier.EstTerminee
        End If
    End Sub

    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click
        errSaisie.Clear()
        If String.IsNullOrWhiteSpace(txtTitre.Text) Then
            errSaisie.SetError(txtTitre, "Le titre est obligatoire.")
            Return
        End If
        If TacheAModifier Is Nothing AndAlso dtpDateLimite.Value.Date < Date.Today Then
            errSaisie.SetError(dtpDateLimite, "La date limite ne peut pas être dans le passé.")
            Return
        End If
        Try
            Dim t As New Tache With {
                .Titre = txtTitre.Text,
                .TypeTache = cboTypeTache.Text,
                .Priorite = cboPriorite.SelectedIndex + 1,
                .DateLimite = dtpDateLimite.Value.Date,
                .EstTerminee = chkTerminee.Checked}
            Dim matiere = TryCast(cboMatiere.SelectedItem, Matiere)
            If matiere IsNot Nothing Then t.MatiereId = matiere.Id
            If TacheAModifier Is Nothing Then
                TacheRepository.Ajouter(t)
            Else
                t.Id = TacheAModifier.Id
                TacheRepository.Modifier(t)
            End If
            DialogResult = DialogResult.OK
        Catch ex As ArgumentException
            MessageBox.Show(ex.Message, "Tâche", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            Journal.Signaler(ex, "La tâche n'a pas pu être enregistrée.")
        End Try
    End Sub

    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        DialogResult = DialogResult.Cancel
    End Sub

End Class
