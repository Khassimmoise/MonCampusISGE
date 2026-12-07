''' <summary>
''' M5 — Budget du mois : opérations (F5.1, F5.2), totaux et dépenses par catégorie (F5.3),
''' alerte à 80 % / 100 % (F5.4), graphique (F5.5), export CSV (F5.6),
''' comparaison avec le mois précédent et projection (bonus F5.7).
''' </summary>
Public Class FrmBudget

    Private operations As New List(Of Operation)

    Private ReadOnly Property MoisAffiche As Date
        Get
            Return New Date(dtpMois.Value.Year, dtpMois.Value.Month, 1)
        End Get
    End Property

    Private Sub FrmBudget_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigurerGrille()
        crtRevenus.CouleurAccent = Theme.Vert
        crtDepenses.CouleurAccent = Theme.Rouge
        crtSolde.CouleurAccent = Theme.Dore
        dtpMois.Value = Date.Today
        ChargerMois()
    End Sub

    Private Sub ConfigurerGrille()
        dgvOperations.AutoGenerateColumns = False
        dgvOperations.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colDate", .HeaderText = "Date", .FillWeight = 13})
        dgvOperations.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSens", .HeaderText = "Sens", .FillWeight = 12})
        dgvOperations.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colCategorie", .HeaderText = "Catégorie", .FillWeight = 22})
        dgvOperations.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colLibelle", .HeaderText = "Libellé", .FillWeight = 33})
        Dim colMontant As New DataGridViewTextBoxColumn With {.Name = "colMontant", .HeaderText = "Montant (FCFA)", .FillWeight = 20}
        colMontant.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colMontant.DefaultCellStyle.Font = Theme.PoliceGras
        dgvOperations.Columns.Add(colMontant)
    End Sub

    Private Sub ChargerMois()
        Try
            operations = OperationRepository.ListerParMois(MoisAffiche.Year, MoisAffiche.Month)
            AfficherOperations()
            AfficherBilan()
        Catch ex As Exception
            Journal.Signaler(ex, "Impossible de charger le budget.")
        End Try
    End Sub

    Private Sub AfficherOperations()
        dgvOperations.Rows.Clear()
        For Each op As Operation In operations.OrderByDescending(Function(o) o.DateOp).ThenByDescending(Function(o) o.Id)
            Dim indice As Integer = dgvOperations.Rows.Add(op.DateOp.ToString("dd/MM/yyyy"), op.SensAffiche, op.Categorie,
                                                           op.Libelle, op.MontantSigne.ToString("+#,##0;-#,##0"))
            Dim ligne As DataGridViewRow = dgvOperations.Rows(indice)
            ligne.Tag = op
            ligne.Cells("colMontant").Style.ForeColor = If(TypeOf op Is Revenu, Theme.Vert, Theme.Rouge)
        Next
        dgvOperations.ClearSelection()
    End Sub

    Private Sub AfficherBilan()
        Dim u As Utilisateur = Session.UtilisateurConnecte
        Dim bilan As BilanBudget = BudgetService.CalculerBilan(operations, u.BudgetMensuel)

        lblBudgetMensuel.Text = $"Budget mensuel : {u.BudgetMensuel:N0} FCFA  (modifiable dans « Mon profil »)"
        crtRevenus.Valeur = $"{bilan.Revenus:N0} FCFA"
        crtRevenus.Detail = $"{operations.OfType(Of Revenu)().Count()} revenu(s)"
        crtDepenses.Valeur = $"{bilan.Depenses:N0} FCFA"
        crtDepenses.Detail = $"{operations.OfType(Of Depense)().Count()} dépense(s)"
        crtSolde.Valeur = $"{bilan.Solde:+#,##0;-#,##0;0} FCFA"
        crtSolde.CouleurValeur = If(bilan.Solde < 0, Theme.Rouge, Theme.Vert)
        crtSolde.Detail = "Revenus - dépenses du mois"

        ' F5.4 : alerte orange à 80 %, rouge au-delà de 100 %
        prgBudget.Value = CInt(Math.Min(100, bilan.Pourcentage * 100))
        lblTitreAlerte.Text = $"Budget utilisé : {bilan.Pourcentage:P0}"
        lblAlerte.Text = BudgetService.MessageAlerte(bilan)
        Select Case bilan.Alerte
            Case NiveauAlerte.Depasse : lblAlerte.ForeColor = Theme.Rouge
            Case NiveauAlerte.Attention : lblAlerte.ForeColor = Theme.Orange
            Case Else : lblAlerte.ForeColor = Theme.Vert
        End Select

        ' F5.3 + F5.5 : dépenses par catégorie
        Dim parCategorie = BudgetService.DepensesParCategorie(operations)
        graDepenses.Titre = $"Dépenses par catégorie - {MoisAffiche:MMMM yyyy}"
        graDepenses.TexteCentre = $"{bilan.Depenses:N0}{Environment.NewLine}FCFA"
        graDepenses.DefinirDonnees(parCategorie.Select(Function(kv) New ElementGraphique(kv.Key, CDbl(kv.Value))))

        ' Bonus F5.7 : projection et comparaison
        Dim projection = BudgetService.Projection(operations, MoisAffiche, Date.Today)
        lblProjection.Text = If(projection.MoyenneJour > 0,
            $"Dépense moyenne (hors loyer) : {projection.MoyenneJour:N0} FCFA/jour{Environment.NewLine}Projection fin de mois : {projection.FinDeMois:N0} FCFA",
            "")
        Dim moisPrecedent As Date = MoisAffiche.AddMonths(-1)
        Dim depensesPrecedentes As Decimal = OperationRepository.ListerParMois(moisPrecedent.Year, moisPrecedent.Month).
            OfType(Of Depense)().Sum(Function(o) o.Montant)
        If depensesPrecedentes > 0 Then
            Dim variation As Double = CDbl((bilan.Depenses - depensesPrecedentes) / depensesPrecedentes)
            lblComparaison.Text = $"Mois précédent ({moisPrecedent:MMMM}) : {depensesPrecedentes:N0} FCFA de dépenses  •  " &
                                  $"ce mois-ci : {variation:+0%;-0%;0%} pour l'instant"
        Else
            lblComparaison.Text = "Aucune dépense le mois précédent."
        End If
    End Sub

    Private Sub dtpMois_ValueChanged(sender As Object, e As EventArgs) Handles dtpMois.ValueChanged
        ChargerMois()
    End Sub

    Private Sub btnMoisPrecedent_Click(sender As Object, e As EventArgs) Handles btnMoisPrecedent.Click
        dtpMois.Value = MoisAffiche.AddMonths(-1)
    End Sub

    Private Sub btnMoisSuivant_Click(sender As Object, e As EventArgs) Handles btnMoisSuivant.Click
        dtpMois.Value = MoisAffiche.AddMonths(1)
    End Sub

    Private Function OperationSelectionnee() As Operation
        If dgvOperations.CurrentRow Is Nothing OrElse Not dgvOperations.CurrentRow.Selected Then Return Nothing
        Return TryCast(dgvOperations.CurrentRow.Tag, Operation)
    End Function

    Private Sub OuvrirSaisie(op As Operation)
        Using f As New FrmOperation()
            f.OperationAModifier = op
            ' Date proposée : aujourd'hui pour le mois en cours, sinon le dernier jour du mois affiché
            Dim finDuMois As Date = MoisAffiche.AddMonths(1).AddDays(-1)
            f.DateInitiale = If(finDuMois < Date.Today, finDuMois, Date.Today)
            If f.ShowDialog(Me) = DialogResult.OK Then
                ChargerMois()
                Notification.Afficher(Me, If(op Is Nothing, "Opération ajoutée.", "Opération modifiée."))
            End If
        End Using
    End Sub

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        OuvrirSaisie(Nothing)
    End Sub

    Private Sub btnModifier_Click(sender As Object, e As EventArgs) Handles btnModifier.Click
        Dim op As Operation = OperationSelectionnee()
        If op Is Nothing Then
            MessageBox.Show("Sélectionnez d'abord une opération.", "Budget", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        OuvrirSaisie(op)
    End Sub

    Private Sub dgvOperations_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvOperations.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Dim op = TryCast(dgvOperations.Rows(e.RowIndex).Tag, Operation)
        If op IsNot Nothing Then OuvrirSaisie(op)
    End Sub

    Private Sub btnSupprimer_Click(sender As Object, e As EventArgs) Handles btnSupprimer.Click
        Dim op As Operation = OperationSelectionnee()
        If op Is Nothing Then Return
        If Not Saisie.Confirmer($"Supprimer l'opération « {op.Libelle} » ({op.Montant:N0} FCFA) ?") Then Return
        Try
            OperationRepository.Supprimer(op.Id)
            ChargerMois()
            Notification.Afficher(Me, "Opération supprimée.", TypeNotification.Info)
        Catch ex As Exception
            Journal.Signaler(ex, "L'opération n'a pas pu être supprimée.")
        End Try
    End Sub

    ''' <summary>F5.6 : export CSV grâce à l'interface IExportableCsv.</summary>
    Private Sub btnExporterCsv_Click(sender As Object, e As EventArgs) Handles btnExporterCsv.Click
        If operations.Count = 0 Then
            MessageBox.Show("Aucune opération ce mois-ci.", "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        dlgExporter.FileName = $"budget_{MoisAffiche:yyyy-MM}.csv"
        If dlgExporter.ShowDialog(Me) <> DialogResult.OK Then Return
        Try
            ExportCsv.Exporter(dlgExporter.FileName, "Date;Sens;Catégorie;Libellé;Montant (FCFA)",
                               operations.OrderBy(Function(o) o.DateOp).Cast(Of IExportableCsv)())
            Notification.Afficher(Me, $"{operations.Count} opération(s) exportée(s) vers {IO.Path.GetFileName(dlgExporter.FileName)}.")
        Catch ex As IO.IOException
            Journal.Signaler(ex, "Le fichier n'a pas pu être écrit. Est-il ouvert dans Excel ? Fermez-le puis réessayez.")
        Catch ex As Exception
            Journal.Signaler(ex, "L'export a échoué.")
        End Try
    End Sub

    Private Sub btnFermer_Click(sender As Object, e As EventArgs) Handles btnFermer.Click
        Close()
    End Sub

End Class
