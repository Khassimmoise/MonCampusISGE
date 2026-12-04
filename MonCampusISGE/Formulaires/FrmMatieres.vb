''' <summary>M3 — Gestion des matières (F3.1) : libellé, coefficient, poids de l'examen, enseignant, couleur.</summary>
Public Class FrmMatieres

    Private matieres As New List(Of Matiere)
    Private matiereSelectionnee As Matiere = Nothing      ' Nothing = on saisit une nouvelle matière
    Private couleurChoisie As Color = ColorTranslator.FromHtml(Matiere.COULEUR_DEFAUT)
    Private chargementEnCours As Boolean = False

    Private Sub FrmMatieres_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurerGrille()
        ChargerMatieres()
        PreparerNouvelleMatiere()
    End Sub

    Private Sub ConfigurerGrille()
        dgvMatieres.AutoGenerateColumns = False
        dgvMatieres.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colLibelle", .HeaderText = "Matière", .DataPropertyName = "Libelle", .FillWeight = 40})
        dgvMatieres.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colCoefficient", .HeaderText = "Coef.", .DataPropertyName = "Coefficient", .FillWeight = 12})
        Dim colPoids As New DataGridViewTextBoxColumn With {.Name = "colPoids", .HeaderText = "Poids examen", .DataPropertyName = "PoidsExamen", .FillWeight = 18}
        colPoids.DefaultCellStyle.Format = "P0"
        dgvMatieres.Columns.Add(colPoids)
        dgvMatieres.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colEnseignant", .HeaderText = "Enseignant", .DataPropertyName = "Enseignant", .FillWeight = 25})
        dgvMatieres.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colCouleur", .HeaderText = "Couleur", .DataPropertyName = "Couleur", .FillWeight = 12})
    End Sub

    Private Sub ChargerMatieres()
        Try
            chargementEnCours = True
            matieres = MatiereRepository.ListerTout()
            dgvMatieres.DataSource = Nothing
            dgvMatieres.DataSource = matieres
            dgvMatieres.ClearSelection()
            lblNombre.Text = $"{matieres.Count} matière(s)  •  total des coefficients : {matieres.Sum(Function(m) m.Coefficient)}"
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger les matières.")
        Finally
            chargementEnCours = False
        End Try
    End Sub

    ''' <summary>La colonne Couleur affiche un carré de la couleur de la matière.</summary>
    Private Sub dgvMatieres_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvMatieres.CellFormatting
        If e.RowIndex < 0 OrElse dgvMatieres.Columns(e.ColumnIndex).Name <> "colCouleur" Then Return
        Dim m = TryCast(dgvMatieres.Rows(e.RowIndex).DataBoundItem, Matiere)
        If m Is Nothing Then Return
        e.CellStyle.BackColor = m.CouleurAffichage
        e.CellStyle.SelectionBackColor = m.CouleurAffichage
        e.Value = ""
        e.FormattingApplied = True
    End Sub

    Private Sub dgvMatieres_SelectionChanged(sender As Object, e As EventArgs) Handles dgvMatieres.SelectionChanged
        If chargementEnCours OrElse dgvMatieres.CurrentRow Is Nothing OrElse Not dgvMatieres.CurrentRow.Selected Then Return
        Dim m = TryCast(dgvMatieres.CurrentRow.DataBoundItem, Matiere)
        If m IsNot Nothing Then AfficherMatiere(m)
    End Sub

    Private Sub AfficherMatiere(m As Matiere)
        matiereSelectionnee = m
        errSaisie.Clear()
        txtLibelle.Text = m.Libelle
        nudCoefficient.Value = m.Coefficient
        nudPoidsExamen.Value = CDec(Math.Round(m.PoidsExamen * 100))
        txtEnseignant.Text = m.Enseignant
        couleurChoisie = m.CouleurAffichage
        pnlCouleur.BackColor = couleurChoisie
        grpMatiere.Text = $"Modifier : {m.Libelle}"
        btnSupprimer.Enabled = True
    End Sub

    Private Sub PreparerNouvelleMatiere()
        matiereSelectionnee = Nothing
        errSaisie.Clear()
        txtLibelle.Clear()
        nudCoefficient.Value = 1
        nudPoidsExamen.Value = CDec(Matiere.POIDS_EXAMEN_DEFAUT * 100)
        txtEnseignant.Clear()
        ' Une couleur différente de la palette pour chaque nouvelle matière
        couleurChoisie = Theme.PaletteGraphique(matieres.Count Mod Theme.PaletteGraphique.Length)
        pnlCouleur.BackColor = couleurChoisie
        grpMatiere.Text = "Nouvelle matière"
        btnSupprimer.Enabled = False
        dgvMatieres.ClearSelection()
        txtLibelle.Focus()
    End Sub

    Private Function FormulaireValide() As Boolean
        errSaisie.Clear()
        Dim idExclu As Integer = If(matiereSelectionnee Is Nothing, 0, matiereSelectionnee.Id)
        If String.IsNullOrWhiteSpace(txtLibelle.Text) Then
            errSaisie.SetError(txtLibelle, "Le libellé est obligatoire.")
            Return False
        End If
        If MatiereRepository.LibelleExiste(txtLibelle.Text, idExclu) Then
            errSaisie.SetError(txtLibelle, "Vous avez déjà une matière avec ce libellé.")     ' RG3.2
            Return False
        End If
        Return True
    End Function

    Private Sub btnEnregistrer_Click(sender As Object, e As EventArgs) Handles btnEnregistrer.Click
        Try
            If Not FormulaireValide() Then Return
            Dim m As New Matiere With {
                .Libelle = txtLibelle.Text,
                .Coefficient = CInt(nudCoefficient.Value),
                .PoidsExamen = CDbl(nudPoidsExamen.Value) / 100,
                .Enseignant = txtEnseignant.Text.Trim(),
                .Couleur = $"#{couleurChoisie.R:X2}{couleurChoisie.G:X2}{couleurChoisie.B:X2}"}
            If matiereSelectionnee Is Nothing Then
                MatiereRepository.Ajouter(m)
            Else
                m.Id = matiereSelectionnee.Id
                MatiereRepository.Modifier(m)
            End If
            ChargerMatieres()
            PreparerNouvelleMatiere()
        Catch ex As ArgumentException
            MessageBox.Show(ex.Message, "Matière", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            Journal.Signaler(ex, "La matière n'a pas pu être enregistrée.")
        End Try
    End Sub

    ''' <summary>RG2.4 : la suppression entraîne celle des notes et des cours (ON DELETE CASCADE), après confirmation.</summary>
    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        If matiereSelectionnee Is Nothing Then Return
        If Not Saisie.Confirmer($"Supprimer la matière « {matiereSelectionnee.Libelle} » ?{Environment.NewLine}" &
                                "Toutes ses notes et tous ses cours seront aussi supprimés.") Then Return
        Try
            MatiereRepository.Supprimer(matiereSelectionnee.Id)
            ChargerMatieres()
            PreparerNouvelleMatiere()
        Catch ex As Exception
            Journal.Signaler(ex, "La matière n'a pas pu être supprimée.")
        End Try
    End Sub

    Private Sub btnCouleur_Click(sender As Object, e As EventArgs) Handles btnCouleur.Click
        dlgCouleur.Color = couleurChoisie
        If dlgCouleur.ShowDialog(Me) = DialogResult.OK Then
            couleurChoisie = dlgCouleur.Color
            pnlCouleur.BackColor = couleurChoisie
        End If
    End Sub

    Private Sub btnNouveau_Click(sender As Object, e As EventArgs) Handles btnNouveau.Click
        PreparerNouvelleMatiere()
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
